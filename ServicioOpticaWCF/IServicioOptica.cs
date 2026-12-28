using System.Collections.Generic;
using System.ServiceModel;

namespace ServicioOpticaWCF
{
    [ServiceContract]
    public interface IServicioOptica
    {
        // ---------- PRODUCTOS ----------
        [OperationContract]
        [FaultContract(typeof(ErrorVentaDTO))]
        List<ProductoDTO> ListarProductos();

        // ---------- VENTAS ----------
        [OperationContract]
        [FaultContract(typeof(ErrorVentaDTO))]
        VentaDTO ConsultarVentaPorId(int idVenta);

        [OperationContract]
        [TransactionFlow(TransactionFlowOption.Allowed)]
        [FaultContract(typeof(ErrorVentaDTO))]
        ResultadoVentaDTO RegistrarVenta(int idCliente, int idVendedor, List<ItemVentaDTO> items, bool simularErrorRed);
    }
}
