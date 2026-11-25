using System;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace ContabilidadGeneral.Datos
{
    public class ConexionBD
    {
        private string connectionString;

        public ConexionBD()
        {
            // Configura aquí tus datos de conexión
            connectionString = "Server=localhost;Database=contabilidad_general;Uid=root;Pwd=admin;";
        }

        // Método para obtener la conexión
        public MySqlConnection ObtenerConexion()
        {
            try
            {
                MySqlConnection conexion = new MySqlConnection(connectionString);
                return conexion;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos: " + ex.Message,
                    "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Método para probar la conexión
        public bool ProbarConexion()
        {
            try
            {
                using (MySqlConnection conexion = ObtenerConexion())
                {
                    conexion.Open();
                    conexion.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar a la base de datos: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}