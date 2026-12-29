using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Transactions;
using ServicioOpticaWCF;

namespace ClienteConsola
{
    internal static class Program
    {
        private const string Url = "http://localhost:54871/ServicioOptica.svc/seguro";
        private static ChannelFactory<IServicioOptica> _fabrica;
        private static IServicioOptica _canal;

        private static void Main()
        {
            var binding = new WSHttpBinding { TransactionFlow = true, MaxReceivedMessageSize = 1048576 };
            _fabrica = new ChannelFactory<IServicioOptica>(binding, new EndpointAddress(Url));
            _canal = _fabrica.CreateChannel();

            try
            {
                string opcion;
                do
                {
                    Console.WriteLine();
                    Console.WriteLine("1. Listar productos");
                    Console.WriteLine("2. Consultar venta");
                    Console.WriteLine("3. Venta correcta (Commit)");
                    Console.WriteLine("4. Venta con error de red simulado (Rollback)");
                    Console.WriteLine("5. Venta sin stock (FaultContract)");
                    Console.WriteLine("0. Salir");
                    Console.Write("Opción: ");
                    opcion = Console.ReadLine();
                    Ejecutar(opcion);
                } while (opcion != "0" && opcion != null);

                ((ICommunicationObject)_canal).Close();
                _fabrica.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error de comunicación: " + ex.Message);
                ((ICommunicationObject)_canal).Abort();
                _fabrica.Abort();
                Console.ReadLine();
            }
        }

        private static void Ejecutar(string opcion)
        {
            try
            {
                switch (opcion)
                {
                    case "1":
                        foreach (var p in _canal.ListarProductos())
                            Console.WriteLine($"{p.IdProducto} | {p.Nombre} | S/ {p.Precio:0.00} | Stock: {p.Stock}");
                        break;
                    case "2":
                        Console.Write("Id de venta: ");
                        int id;
                        int.TryParse(Console.ReadLine(), out id);
                        var v = _canal.ConsultarVentaPorId(id);
                        if (v == null) { Console.WriteLine("No se encontró la venta."); break; }
                        Console.WriteLine($"Venta #{v.IdVenta} | {v.NombreCliente} | {v.NombreVendedor} | S/ {v.Total:0.00}");
                        foreach (var d in v.Detalle)
                            Console.WriteLine($"   {d.NombreProducto} x {d.Cantidad} = S/ {d.Subtotal:0.00}");
                        break;
                    case "3":
                        Console.WriteLine(Vender(1, false).Mensaje);
                        break;
                    case "4":
                        Vender(1, true);
                        break;
                    case "5":
                        Vender(100000, false);
                        break;
                    case "6":
                        var opciones = new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted };
                        using (var scope = new TransactionScope(TransactionScopeOption.Required, opciones))
                        {
                            Console.WriteLine("Primera: " + Vender(1, false).Mensaje);
                            Vender(100000, false); // falla: la primera venta también se revierte
                            scope.Complete();
                        }
                        break;
                }
            }
            catch (FaultException<ErrorVentaDTO> ex)
            {
                Console.WriteLine($"[{ex.Detail.CodigoError}] {ex.Detail.MensajeNegocio} ({ex.Detail.FechaError})");
                Console.WriteLine("Estado del canal: " + ((ICommunicationObject)_canal).State);
            }
        }

        private static ResultadoVentaDTO Vender(int cantidad, bool simularError)
        {
            var items = new List<ItemVentaDTO> { new ItemVentaDTO { IdProducto = 1, Cantidad = cantidad } };
            return _canal.RegistrarVenta(1, 1, items, simularError);
        }
    }
}
