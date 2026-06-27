using System.Data;
using System.Data.SqlClient;

namespace ControlObrasConstruccion.Datos
{
    public class MaterialDAL
    {
        Conexion conexion = new Conexion();

        // ======================
        // INSERTAR
        // ======================
        public void Insertar(string codigo, string nombre, string unidad, decimal precio, int stock)
        {
            SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Materiales
                  (Codigo, Nombre, Unidad, Precio, Stock)
                  VALUES
                  (@codigo, @nombre, @unidad, @precio, @stock)",
                conexion.AbrirConexion());

            cmd.Parameters.AddWithValue("@codigo", codigo);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@unidad", unidad);
            cmd.Parameters.AddWithValue("@precio", precio);
            cmd.Parameters.AddWithValue("@stock", stock);

            cmd.ExecuteNonQuery();
            conexion.CerrarConexion();
        }

        // ======================
        // LISTAR
        // ======================
        public DataTable Listar()
        {
            DataTable dt = new DataTable();

            SqlCommand cmd = new SqlCommand(
                @"SELECT Codigo, Nombre, Unidad, Precio, Stock FROM Materiales",
                conexion.AbrirConexion());

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            conexion.CerrarConexion();
            return dt;
        }

        // ======================
        // MODIFICAR
        // ======================
        public void Modificar(string codigo, string nombre, string unidad, decimal precio, int stock)
        {
            SqlCommand cmd = new SqlCommand(
                @"UPDATE Materiales SET
                    Nombre = @nombre,
                    Unidad = @unidad,
                    Precio = @precio,
                    Stock = @stock
                  WHERE Codigo = @codigo",
                conexion.AbrirConexion());

            cmd.Parameters.AddWithValue("@codigo", codigo);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@unidad", unidad);
            cmd.Parameters.AddWithValue("@precio", precio);
            cmd.Parameters.AddWithValue("@stock", stock);

            cmd.ExecuteNonQuery();
            conexion.CerrarConexion();
        }

        // ======================
        // ELIMINAR
        // ======================
        public void Eliminar(string codigo)
        {
            SqlCommand cmd = new SqlCommand(
                @"DELETE FROM Materiales WHERE Codigo = @codigo",
                conexion.AbrirConexion());

            cmd.Parameters.AddWithValue("@codigo", codigo);

            cmd.ExecuteNonQuery();
            conexion.CerrarConexion();
        }
    }
}