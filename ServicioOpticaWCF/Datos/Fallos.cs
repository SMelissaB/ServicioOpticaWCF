using System;
using System.ServiceModel;

namespace ServicioOpticaWCF.Datos
{
    public static class Fallos
    {
        public static FaultException<ErrorVentaDTO> Crear(string codigo, string mensaje)
        {
            var error = new ErrorVentaDTO
            {
                CodigoError = codigo,
                MensajeNegocio = mensaje,
                FechaError = DateTime.Now
            };
            return new FaultException<ErrorVentaDTO>(error, new FaultReason(mensaje));
        }
    }
}
