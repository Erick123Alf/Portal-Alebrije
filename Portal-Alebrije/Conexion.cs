using System.Data.SqlClient;
using System.Windows.Forms;

namespace Portal_Alebrije
{
    public static class Conexion
    {
        private const string Cadena = @"Server=(localdb)\MSSQLLocalDB;Database=PortalDB;Integrated Security=true";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(Cadena);
        }

        public static void ProbarConexion()
        {
            using (SqlConnection conexion = ObtenerConexion())
            {
                try
                {
                    conexion.Open();
                    MessageBox.Show("Conexión exitosa a la base de datos.");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"Error al conectar a la base de datos: {ex.Message}");
                }
            }
        }
    }
}