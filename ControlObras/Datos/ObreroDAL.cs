using System.Data;
using System.Data.SqlClient;

namespace ControlObrasConstruccion.Datos
{
    public class ObreroDAL
    {
        Conexion conexion = new Conexion();

        
        // INSERTAR
        
        public void Insertar(string codigo, string nombre, string cargo, decimal salario)
        {
            using (SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Obreros (Codigo, Nombre, Cargo, Salario)
                  VALUES (@codigo, @nombre, @cargo, @salario)",
                conexion.AbrirConexion()))
            {
                cmd.Parameters.Add("@codigo", SqlDbType.VarChar).Value = codigo;
                cmd.Parameters.Add("@nombre", SqlDbType.VarChar).Value = nombre;
                cmd.Parameters.Add("@cargo", SqlDbType.VarChar).Value = cargo;
                cmd.Parameters.Add("@salario", SqlDbType.Decimal).Value = salario;

                cmd.ExecuteNonQuery();
            }

            conexion.CerrarConexion();
        }

       
        // LISTAR
       
        public DataTable Listar()
        {
            DataTable dt = new DataTable();

            using (SqlCommand cmd = new SqlCommand(
                @"SELECT Codigo, Nombre, Cargo, Salario FROM Obreros ORDER BY Nombre",
                conexion.AbrirConexion()))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            conexion.CerrarConexion();
            return dt;
        }

        // ======================
        // MODIFICAR
        // ======================
        public void Modificar(string codigo, string nombre, string cargo, decimal salario)
        {
            using (SqlCommand cmd = new SqlCommand(
                @"UPDATE Obreros SET
                    Nombre = @nombre,
                    Cargo = @cargo,
                    Salario = @salario
                  WHERE Codigo = @codigo",
                conexion.AbrirConexion()))
            {
                cmd.Parameters.Add("@codigo", SqlDbType.VarChar).Value = codigo;
                cmd.Parameters.Add("@nombre", SqlDbType.VarChar).Value = nombre;
                cmd.Parameters.Add("@cargo", SqlDbType.VarChar).Value = cargo;
                cmd.Parameters.Add("@salario", SqlDbType.Decimal).Value = salario;

                cmd.ExecuteNonQuery();
            }

            conexion.CerrarConexion();
        }

        
        // ELIMINAR
        
        public void Eliminar(string codigo)
        {
            using (SqlCommand cmd = new SqlCommand(
                @"DELETE FROM Obreros WHERE Codigo = @codigo",
                conexion.AbrirConexion()))
            {
                cmd.Parameters.Add("@codigo", SqlDbType.VarChar).Value = codigo;
                cmd.ExecuteNonQuery();
            }

            conexion.CerrarConexion();
        }
    }
}