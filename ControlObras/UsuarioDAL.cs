using System.Data.SqlClient;

namespace ControlObrasConstruccion.Datos
{
    public class UsuarioDAL
    {
        Conexion conexion = new Conexion();

        public bool ValidarUsuario(string usuario, string clave)
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Usuarios WHERE Usuario=@usuario AND Clave=@clave",
                conexion.AbrirConexion());

            cmd.Parameters.AddWithValue("@usuario", usuario);
            cmd.Parameters.AddWithValue("@clave", clave);

            int cantidad = (int)cmd.ExecuteScalar();

            conexion.CerrarConexion();

            return cantidad > 0;
        }
    }
}