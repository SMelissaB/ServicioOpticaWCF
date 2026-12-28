using System.Runtime.Serialization;

namespace ServicioOpticaWCF
{
    [DataContract]
    public class ItemVentaDTO
    {
        [DataMember]
        public int IdProducto { get; set; }

        [DataMember]
        public int Cantidad { get; set; }
    }
}
