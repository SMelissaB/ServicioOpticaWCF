using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace ServicioOpticaWCF.Datos
{
    public static class VentaDatos
    {
        public static VentaDTO ObtenerPorId(int idVenta)
        {
            const string sql = @"SELECT v.IdVenta, v.Fecha, v.IdCliente, c.Nombre AS NombreCliente,
                       v.IdVendedor, e.Nombre AS NombreVendedor, v.Total
                FROM Venta v
                INNER JOIN Cliente c ON c.IdCliente = v.IdCliente
                INNER JOIN Vendedor e ON e.IdVendedor = v.IdVendedor
                WHERE v.IdVenta = @id;

                SELECT d.IdDetalle, d.IdProducto, p.Nombre AS NombreProducto, d.Cantidad, d.Subtotal
                FROM Detalle_Venta d
                INNER JOIN Producto p ON p.IdProducto = d.IdProducto
                WHERE d.IdVenta = @id
                ORDER BY d.IdDetalle;";

            using (var cn = Conexion.Abrir())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idVenta;
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;

                    var venta = new VentaDTO
                    {
                        IdVenta = Convert.ToInt32(rd["IdVenta"]),
                        Fecha = Convert.ToDateTime(rd["Fecha"]),
                        IdCliente = Convert.ToInt32(rd["IdCliente"]),
                        NombreCliente = Convert.ToString(rd["NombreCliente"]),
                        IdVendedor = Convert.ToInt32(rd["IdVendedor"]),
                        NombreVendedor = Convert.ToString(rd["NombreVendedor"]),
                        Total = Convert.ToDecimal(rd["Total"]),
                        Detalle = new List<DetalleVentaDTO>()
                    };

                    rd.NextResult();
                    while (rd.Read())
                    {
                        venta.Detalle.Add(new DetalleVentaDTO
                        {
                            IdDetalle = Convert.ToInt32(rd["IdDetalle"]),
                            IdProducto = Convert.ToInt32(rd["IdProducto"]),
                            NombreProducto = Convert.ToString(rd["NombreProducto"]),
                            Cantidad = Convert.ToInt32(rd["Cantidad"]),
                            Subtotal = Convert.ToDecimal(rd["Subtotal"])
                        });
                    }
                    return venta;
                }
            }
        }

        // Debe llamarse dentro de un TransactionScope
        public static ResultadoVentaDTO Registrar(int idCliente, int idVendedor,
                                                  List<ItemVentaDTO> items, bool simularErrorRed, string resumen)
        {
            using (var cn = Conexion.Abrir())
            {
                if (!Existe(cn, "SELECT COUNT(1) FROM Cliente WHERE IdCliente = @id", idCliente))
                    throw Fallos.Crear("ERR-CLIENTE-404", "No existe el cliente con id " + idCliente + ".");
                
                ValidarVendedor(cn, idVendedor);

                // Agrupa productos repetidos; el orden fijo reduce el riesgo de interbloqueos
                var solicitado = items
                    .GroupBy(i => i.IdProducto)
                    .Select(g => new { IdProducto = g.Key, Cantidad = g.Sum(x => x.Cantidad) })
                    .OrderBy(x => x.IdProducto)
                    .ToList();

                var lineas = new List<DetalleVentaDTO>();
                foreach (var s in solicitado)
                {
                    const string sql = @"SELECT Nombre, Precio, Stock, Estado FROM Producto WITH (UPDLOCK)
                     WHERE IdProducto = @id";
                    using (var cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = s.IdProducto;
                        using (var rd = cmd.ExecuteReader())
                        {
                            if (!rd.Read())
                                throw Fallos.Crear("ERR-PRODUCTO-404", "El producto con ID " + s.IdProducto + " no existe.");

                            if (!EsActivo(rd["Estado"]))
                                throw Fallos.Crear("ERR-PRODUCTO-INACTIVO-422",
                                    "El producto '" + rd["Nombre"] + "' está inactivo y no se puede vender.");

                            int stock = Convert.ToInt32(rd["Stock"]);
                            if (stock < s.Cantidad)
                                throw Fallos.Crear("ERR-STOCK-422",
                                    "Stock insuficiente para '" + rd["Nombre"] + "'. Disponible: " + stock);

                            lineas.Add(new DetalleVentaDTO
                            {
                                IdProducto = s.IdProducto,
                                Cantidad = s.Cantidad,
                                Subtotal = Math.Round(Convert.ToDecimal(rd["Precio"]) * s.Cantidad, 2)
                            });
                        }
                    }
                }

                decimal total = lineas.Sum(l => l.Subtotal);
                int idVenta;

                using (var cmd = new SqlCommand(@"INSERT INTO Venta (Fecha, IdCliente, IdVendedor, Total)
                    VALUES (GETDATE(), @cli, @ven, @total);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);", cn))
                {
                    cmd.Parameters.Add("@cli", SqlDbType.Int).Value = idCliente;
                    cmd.Parameters.Add("@ven", SqlDbType.Int).Value = idVendedor;
                    cmd.Parameters.Add("@total", SqlDbType.Decimal).Value = total;
                    cmd.Parameters["@total"].Precision = 10;
                    cmd.Parameters["@total"].Scale = 2;
                    idVenta = (int)cmd.ExecuteScalar();
                }

                foreach (var l in lineas)
                {
                    using (var cmd = new SqlCommand(@"INSERT INTO Detalle_Venta (IdVenta, IdProducto, Cantidad, Subtotal)
                        VALUES (@venta, @prod, @cant, @sub);
                        UPDATE Producto SET Stock = Stock - @cant WHERE IdProducto = @prod;", cn))
                    {
                        cmd.Parameters.Add("@venta", SqlDbType.Int).Value = idVenta;
                        cmd.Parameters.Add("@prod", SqlDbType.Int).Value = l.IdProducto;
                        cmd.Parameters.Add("@cant", SqlDbType.Int).Value = l.Cantidad;
                        cmd.Parameters.Add("@sub", SqlDbType.Decimal).Value = l.Subtotal;
                        cmd.Parameters["@sub"].Precision = 10;
                        cmd.Parameters["@sub"].Scale = 2;
                        cmd.ExecuteNonQuery();
                    }
                }

                // Ya se insertó y descontó stock: este fallo demuestra el Rollback total
                if (simularErrorRed)
                    throw new TimeoutException("Error de red simulado.");

                string mensaje = "Venta #" + idVenta + " registrada. Total: S/ " + total.ToString("0.00") + ".";
                AuditoriaDatos.Insertar(cn, idVenta, idCliente, idVendedor, resumen, "CONFIRMADA", null, mensaje);

                return new ResultadoVentaDTO
                {
                    IdVenta = idVenta,
                    TotalVenta = total,
                    Estado = "REGISTRADA",
                    Mensaje = mensaje
                };
            }
        }

        private static void ValidarVendedor(SqlConnection cn, int idVendedor)
        {
            using (var cmd = new SqlCommand("SELECT Estado FROM Vendedor WHERE IdVendedor = @id", cn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idVendedor;
                object estado = cmd.ExecuteScalar();

                if (estado == null)
                    throw Fallos.Crear("ERR-VENDEDOR-404", "No existe el vendedor con id " + idVendedor + ".");

                if (!EsActivo(estado))
                    throw Fallos.Crear("ERR-VENDEDOR-INACTIVO-422",
                        "El vendedor con id " + idVendedor + " está inactivo y no puede registrar ventas.");
            }
        }

        // Admite Estado como BIT (1/0) o como texto ("Activo")
        private static bool EsActivo(object estado)
        {
            if (estado is bool) return (bool)estado;
            string texto = Convert.ToString(estado).Trim();
            return texto == "1" || texto.Equals("Activo", StringComparison.OrdinalIgnoreCase);
        }


        private static bool Existe(SqlConnection cn, string sql, int id)
        {
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                return (int)cmd.ExecuteScalar() > 0;
            }
        }
    }
}
