using System;
using System.Collections.Generic;
using System.Linq;

namespace ServicioOpticaWCF
{
    public class ServicioOptica : IServicioOptica
    {
        private static readonly object _candado = new object();

        private static int _secuenciaVenta = 2;    
        private static int _secuenciaDetalle = 3;  

        private static readonly Dictionary<int, string> _clientes = new Dictionary<int, string>
        {
            { 1, "Juan Perez" },
            { 2, "Maria Lopez" }
        };

        private static readonly List<ProductoDTO> _productos = new List<ProductoDTO>
        {
            new ProductoDTO
            {
                IdProducto = 1, IdCategoria = 1, NombreCategoria = "Monturas",
                Nombre = "Montura RayBan", Descripcion = "Montura de pasta color negro",
                Precio = 250.00m, Stock = 10, Estado = "Activo"
            },
            new ProductoDTO
            {
                IdProducto = 2, IdCategoria = 2, NombreCategoria = "Lunas",
                Nombre = "Lunas Antirreflekt", Descripcion = "Lunas con tratamiento UV",
                Precio = 120.00m, Stock = 25, Estado = "Activo"
            }
        };

        private static readonly Dictionary<int, string> _vendedores = new Dictionary<int, string>
        {
            { 1, "Ana Torres" }
        };

        private static readonly List<VentaDTO> _ventas = new List<VentaDTO>
        {
            new VentaDTO
            {
                IdVenta = 1, Fecha = new DateTime(2026, 10, 05, 11, 30, 0),
                IdCliente = 1, NombreCliente = "Juan Perez",
                IdVendedor = 1, NombreVendedor = "Ana Torres",
                Total = 370.00m,
                Detalle = new List<DetalleVentaDTO>
                {
                    new DetalleVentaDTO { IdDetalle = 1, IdProducto = 1, NombreProducto = "Montura RayBan",     Cantidad = 1, Subtotal = 250.00m },
                    new DetalleVentaDTO { IdDetalle = 2, IdProducto = 2, NombreProducto = "Lunas Antirreflekt", Cantidad = 1, Subtotal = 120.00m }
                }
            }
        };

        public List<ProductoDTO> ListarProductos()
        {
            lock (_candado)
            {
                return _productos.Select(Clonar).ToList();
            }
        }

        public VentaDTO ConsultarVentaPorId(int idVenta)
        {
            if (idVenta <= 0) return null;

            lock (_candado)
            {
                return _ventas.FirstOrDefault(v => v.IdVenta == idVenta);
            }
        }

        public ResultadoVentaDTO RegistrarVenta(int idCliente, int idVendedor, List<ItemVentaDTO> items)
        {
            if (idCliente <= 0)
                return VentaObservada("Debe seleccionar un cliente.");

            if (idVendedor <= 0)
                return VentaObservada("Debe asociar un vendedor.");

            if (items == null || items.Count == 0 || items.Any(i => i == null))
                return VentaObservada("Debe agregar al menos un producto a la venta.");

            var invalido = items.FirstOrDefault(i => i.IdProducto <= 0 || i.Cantidad <= 0);
            if (invalido != null)
                return VentaObservada($"El producto {invalido.IdProducto} tiene un id o una cantidad inválida; la cantidad debe ser mayor a cero.");

            lock (_candado)
            {
                string nombreCliente;
                if (!_clientes.TryGetValue(idCliente, out nombreCliente))
                    return VentaObservada($"No existe el cliente con id {idCliente}.");

                string nombreVendedor;
                if (!_vendedores.TryGetValue(idVendedor, out nombreVendedor))
                    return VentaObservada($"No existe el vendedor con id {idVendedor}.");

                var solicitado = items
                    .GroupBy(i => i.IdProducto)
                    .Select(g => new { IdProducto = g.Key, Cantidad = g.Sum(x => x.Cantidad) })
                    .ToList();

                var lineas = new List<DetalleVentaDTO>();
                foreach (var s in solicitado)
                {
                    var p = _productos.FirstOrDefault(x => x.IdProducto == s.IdProducto);
                    if (p == null)
                        return VentaObservada($"El producto con ID {s.IdProducto} no existe.");

                    if (p.Stock < s.Cantidad)
                        return VentaObservada($"Stock insuficiente para '{p.Nombre}'. Disponible: {p.Stock}");

                    lineas.Add(new DetalleVentaDTO
                    {
                        IdProducto = p.IdProducto,
                        NombreProducto = p.Nombre,
                        Cantidad = s.Cantidad,
                        Subtotal = Math.Round(p.Precio * s.Cantidad, 2)   
                    });
                }

                 foreach (var l in lineas)
                {
                    _productos.First(x => x.IdProducto == l.IdProducto).Stock -= l.Cantidad;
                    l.IdDetalle = _secuenciaDetalle++;
                }

                var venta = new VentaDTO
                {
                    IdVenta = _secuenciaVenta++,
                    Fecha = DateTime.Now,
                    IdCliente = idCliente,
                    NombreCliente = nombreCliente,
                    IdVendedor = idVendedor,
                    NombreVendedor = nombreVendedor,
                    Detalle = lineas,
                    Total = lineas.Sum(l => l.Subtotal)
                };
                _ventas.Add(venta);

                return new ResultadoVentaDTO
                {
                    IdVenta = venta.IdVenta,
                    TotalVenta = venta.Total,
                    Estado = "REGISTRADA",
                    Mensaje = $"Venta #{venta.IdVenta} registrada para {nombreCliente} atendida por {nombreVendedor}. Total: S/ {venta.Total:0.00}."
                };
            }
        }

        private static ResultadoVentaDTO VentaObservada(string mensaje)
        {
            return new ResultadoVentaDTO { IdVenta = 0, TotalVenta = 0m, Estado = "OBSERVADA", Mensaje = mensaje };
        }

        private static ProductoDTO Clonar(ProductoDTO p)
        {
            return new ProductoDTO
            {
                IdProducto = p.IdProducto,
                IdCategoria = p.IdCategoria,
                NombreCategoria = p.NombreCategoria,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Stock = p.Stock,
                Estado = p.Estado
            };
        }
    }
}
