using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.ServiceModel;
using System.Transactions;
using ServicioOpticaWCF.Datos;

namespace ServicioOpticaWCF
{
    [ServiceBehavior(TransactionIsolationLevel = IsolationLevel.ReadCommitted)]
    public class ServicioOptica : IServicioOptica
    {
        public List<ProductoDTO> ListarProductos()
        {
            try
            {
                return ProductoDatos.Listar();
            }
            catch (Exception ex)
            {
                Trace.TraceError(ex.ToString());
                throw Fallos.Crear("ERR-BD-500", "No se pudo consultar la base de datos.");
            }
        }

        public VentaDTO ConsultarVentaPorId(int idVenta)
        {
            if (idVenta <= 0) return null;

            try
            {
                return VentaDatos.ObtenerPorId(idVenta);
            }
            catch (Exception ex)
            {
                Trace.TraceError(ex.ToString());
                throw Fallos.Crear("ERR-BD-500", "No se pudo consultar la base de datos.");
            }
        }

        // TransactionScopeRequired permite además unirse a la transacción del cliente
        [OperationBehavior(TransactionScopeRequired = true)]
        public ResultadoVentaDTO RegistrarVenta(int idCliente, int idVendedor,
                                                List<ItemVentaDTO> items, bool simularErrorRed)
        {
            string resumen = items == null
                ? null
                : string.Join(", ", items.Where(i => i != null)
                                         .Select(i => "Producto " + i.IdProducto + " x " + i.Cantidad));
            try
            {
                // 1. Auditoría previa (RequiresNew)
                AuditoriaDatos.RegistrarIndependiente(idCliente, idVendedor, resumen, "INTENTO", null, null);

                // 2. Validación de datos de entrada
                Validar(idCliente, idVendedor, items);

                // 3. Operación atómica
                var opciones = new TransactionOptions
                {
                    IsolationLevel = IsolationLevel.ReadCommitted,
                    Timeout = TimeSpan.FromSeconds(30)
                };

                using (var scope = new TransactionScope(TransactionScopeOption.Required, opciones))
                {
                    var resultado = VentaDatos.Registrar(idCliente, idVendedor, items, simularErrorRed, resumen);
                    scope.Complete();
                    return resultado;
                }
            }
            catch (FaultException<ErrorVentaDTO> fallo)
            {
                AuditarFallo(idCliente, idVendedor, resumen, "RECHAZADA", fallo.Detail);
                throw;
            }
            catch (Exception ex)
            {
                Trace.TraceError(ex.ToString());
                var fallo = simularErrorRed && ex is TimeoutException
                    ? Fallos.Crear("ERR-RED-500", "Error de red simulado. La venta fue revertida (Rollback).")
                    : Fallos.Crear("ERR-BD-500", "No se pudo registrar la venta. No se guardaron cambios.");

                AuditarFallo(idCliente, idVendedor, resumen, "ERROR", fallo.Detail);
                throw fallo;
            }
        }

        private static void Validar(int idCliente, int idVendedor, List<ItemVentaDTO> items)
        {
            if (idCliente <= 0)
                throw Fallos.Crear("ERR-DATOS-422", "Debe seleccionar un cliente.");

            if (idVendedor <= 0)
                throw Fallos.Crear("ERR-DATOS-422", "Debe asociar un vendedor.");

            if (items == null || items.Count == 0 || items.Any(i => i == null))
                throw Fallos.Crear("ERR-DATOS-422", "Debe agregar al menos un producto a la venta.");

            if (items.Any(i => i.IdProducto <= 0 || i.Cantidad <= 0))
                throw Fallos.Crear("ERR-CANTIDAD-422", "Hay un producto con id o cantidad inválida.");
        }

        // Si la auditoría falla, no debe ocultar el error original
        private static void AuditarFallo(int idCliente, int idVendedor, string resumen,
                                         string estado, ErrorVentaDTO error)
        {
            try
            {
                AuditoriaDatos.RegistrarIndependiente(idCliente, idVendedor, resumen, estado,
                                                      error.CodigoError, error.MensajeNegocio);
            }
            catch (Exception ex)
            {
                Trace.TraceError(ex.ToString());
            }
        }
    }
}
