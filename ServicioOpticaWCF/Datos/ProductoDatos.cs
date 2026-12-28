using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace ServicioOpticaWCF.Datos
{
    public static class ProductoDatos
    {
        public static List<ProductoDTO> Listar()
        {
            const string sql = @"SELECT p.IdProducto, p.IdCategoria, c.Nombre AS NombreCategoria,
                       p.Nombre, p.Descripcion, p.Precio, p.Stock, p.Estado
                FROM Producto p
                INNER JOIN Categoria c ON c.IdCategoria = p.IdCategoria
                ORDER BY p.IdProducto";

            var lista = new List<ProductoDTO>();
            using (var cn = Conexion.Abrir())
            using (var cmd = new SqlCommand(sql, cn))
            using (var rd = cmd.ExecuteReader())
            {
                while (rd.Read())
                {
                    lista.Add(new ProductoDTO
                    {
                        IdProducto = Convert.ToInt32(rd["IdProducto"]),
                        IdCategoria = Convert.ToInt32(rd["IdCategoria"]),
                        NombreCategoria = Convert.ToString(rd["NombreCategoria"]),
                        Nombre = Convert.ToString(rd["Nombre"]),
                        Descripcion = Convert.ToString(rd["Descripcion"]),
                        Precio = Convert.ToDecimal(rd["Precio"]),
                        Stock = Convert.ToInt32(rd["Stock"]),
                        Estado = TextoEstado(rd["Estado"])
                    });
                }
            }
            return lista;
        }

        // Admite Estado como BIT o como texto
        private static string TextoEstado(object valor)
        {
            if (valor is bool) return (bool)valor ? "Activo" : "Inactivo";
            return Convert.ToString(valor);
        }
    }
}
