using System.Configuration;
using System.Data.SqlClient;

namespace ServicioOpticaWCF.Datos
{
    public static class Conexion
    {
        // Devuelve una conexión abierta; si hay un TransactionScope activo, se enlista en él
        public static SqlConnection Abrir()
        {
            var cadena = ConfigurationManager.ConnectionStrings["OpticaBD"].ConnectionString;
            var cn = new SqlConnection(cadena);
            cn.Open();
            return cn;
        }
    }
}
