using System.Runtime.Serialization;

namespace ServicioOpticaWCF
{
    [DataContract]
    public class ResultadoVentaDTO
    {
        [DataMember]
        public int IdVenta { get; set; }

        [DataMember]
        public decimal TotalVenta { get; set; }

        [DataMember]
        public string Estado { get; set; }

        [DataMember]
        public string Mensaje { get; set; }
    }
}
