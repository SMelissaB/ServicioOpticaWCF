using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace ServicioOpticaWCF
{
    [DataContract]
    public class VentaDTO
    {
        [DataMember]
        public int IdVenta { get; set; }

        [DataMember]
        public DateTime Fecha { get; set; }

        [DataMember]
        public int IdCliente { get; set; }

        [DataMember]
        public string NombreCliente { get; set; }

        [DataMember]
        public int IdVendedor { get; set; }

        [DataMember]
        public string NombreVendedor { get; set; }

        [DataMember]
        public decimal Total { get; set; }

        [DataMember]
        public List<DetalleVentaDTO> Detalle { get; set; }
    }
}
