using System;
using System.Data;
using System.Data.SqlClient;
using System.Transactions;

namespace ServicioOpticaWCF.Datos
{
    public static class AuditoriaDatos
    {
        // Se guarda en una transacción propia: sobrevive al Rollback de la venta
        public static void RegistrarIndependiente(int idCliente, int idVendedor, string detalle,
                                                  string estado, string codigoError, string mensaje)
        {
            var opciones = new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted };
            using (var scope = new TransactionScope(TransactionScopeOption.RequiresNew, opciones))
            {
                using (var cn = Conexion.Abrir())
                {
                    Insertar(cn, null, idCliente, idVendedor, detalle, estado, codigoError, mensaje);
                }
                scope.Complete();
            }
        }

        // Se enlista en la transacción activa: solo queda si la venta se confirma
        public static void Insertar(SqlConnection cn, int? idVenta, int idCliente, int idVendedor,
                                    string detalle, string estado, string codigoError, string mensaje)
        {
            const string sql = @"INSERT INTO AuditoriaTransacciones
                (Operacion, IdVenta, IdCliente, IdVendedor, Detalle, EstadoResultado, CodigoError, Mensaje)
                VALUES (@ope, @venta, @cli, @ven, @det, @est, @cod, @msg)";

            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@ope", SqlDbType.VarChar, 50).Value = "RegistrarVenta";
                cmd.Parameters.Add("@venta", SqlDbType.Int).Value = (object)idVenta ?? DBNull.Value;
                cmd.Parameters.Add("@cli", SqlDbType.Int).Value = idCliente;
                cmd.Parameters.Add("@ven", SqlDbType.Int).Value = idVendedor;
                cmd.Parameters.Add("@det", SqlDbType.NVarChar, -1).Value = (object)detalle ?? DBNull.Value;
                cmd.Parameters.Add("@est", SqlDbType.VarChar, 20).Value = estado;
                cmd.Parameters.Add("@cod", SqlDbType.VarChar, 30).Value = (object)codigoError ?? DBNull.Value;
                cmd.Parameters.Add("@msg", SqlDbType.NVarChar, 400).Value = (object)mensaje ?? DBNull.Value;
                cmd.ExecuteNonQuery();
            }
        }
    }
}
