using System.Runtime.Serialization;

namespace ServicioOpticaWCF
{
    [DataContract]
    public class DetalleVentaDTO
    {
        [DataMember]
        public int IdDetalle { get; set; }

        [DataMember]
        public int IdProducto { get; set; }

        [DataMember]
        public string NombreProducto { get; set; }

        [DataMember]
        public int Cantidad { get; set; }

        [DataMember]
        public decimal Subtotal { get; set; }
    }
}
