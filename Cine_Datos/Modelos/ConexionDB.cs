using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Cine_Centro_Comercial_Datos.Modelos
{
    public class ConexionDB
    {
        // Cadena de conexión a la base de datos
        private static string cadena = "Server=.;Database=Cine_Centro_Comercial;" +
            "Trusted_Connection=True;TrustServerCertificate=True;";

        // Abre la conexión de forma asíncrona
        public static async Task<SqlConnection> ObtenerConexionAsync()
        {
            var con = new SqlConnection(cadena);
            await con.OpenAsync();
            return con;
        }
    }
}
