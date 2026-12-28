using System;
using System.Runtime.Serialization;

namespace ServicioOpticaWCF
{
    // Contrato de fallo tipificado (equivale a ErrorPagoDTO de la rúbrica)
    [DataContract]
    public class ErrorVentaDTO
    {
        [DataMember]
        public string CodigoError { get; set; }

        [DataMember]
        public string MensajeNegocio { get; set; }

        [DataMember]
        public DateTime FechaError { get; set; }
    }
}
