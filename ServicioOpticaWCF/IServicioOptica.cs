using System.Collections.Generic;
using System.ServiceModel;

namespace ServicioOpticaWCF
{

    [ServiceContract]
    public interface IServicioOptica
    {
        // ---------- PRODUCTOS ----------
        [OperationContract]
        List<ProductoDTO> ListarProductos();

        // ---------- VENTAS ----------
        [OperationContract]
        VentaDTO ConsultarVentaPorId(int idVenta);

        [OperationContract]
        ResultadoVentaDTO RegistrarVenta(int idCliente, int idVendedor, List<ItemVentaDTO> items);
    }
}
