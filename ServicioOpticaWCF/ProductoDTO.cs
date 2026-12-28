using System.Runtime.Serialization;

namespace ServicioOpticaWCF
{
    [DataContract]
    public class ProductoDTO
    {
        [DataMember]
        public int IdProducto { get; set; }

        [DataMember]
        public int IdCategoria { get; set; }

        [DataMember]
        public string NombreCategoria { get; set; }

        [DataMember]
        public string Nombre { get; set; }

        [DataMember]
        public string Descripcion { get; set; }

        [DataMember]
        public decimal Precio { get; set; }

        [DataMember]
        public int Stock { get; set; }

        [DataMember]
        public string Estado { get; set; }
    }
}
