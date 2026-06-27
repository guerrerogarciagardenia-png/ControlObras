using System;
using System.Data;
using System.Data.SqlClient;

namespace ControlObrasConstruccion.Datos
{
    public class ProyectoDAL
    {
        Conexion conexion = new Conexion();

        // ======================
        // INSERTAR
        // ======================
        public void Insertar(
            string codigo,
            string nombre,
            string tipo,
            DateTime fechaInicio,
            DateTime fechaFin,
            decimal presupuesto)
        {
            SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Proyectos
                  (Codigo, Nombre, TipoProyecto, FechaInicio, FechaFin, Presupuesto)
                  VALUES
                  (@codigo, @nombre, @tipo, @inicio, @fin, @presupuesto)",
                conexion.AbrirConexion());

            cmd.Parameters.AddWithValue("@codigo", codigo);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@tipo", tipo);
            cmd.Parameters.AddWithValue("@inicio", fechaInicio);
            cmd.Parameters.AddWithValue("@fin", fechaFin);
            cmd.Parameters.AddWithValue("@presupuesto", presupuesto);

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
                @"SELECT Codigo, Nombre, TipoProyecto, FechaInicio, FechaFin, Presupuesto 
                  FROM Proyectos",
                conexion.AbrirConexion());

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            conexion.CerrarConexion();
            return dt;
        }

        // ======================
        // MODIFICAR
        // ======================
        public void Modificar(
            string codigo,
            string nombre,
            string tipo,
            DateTime fechaInicio,
            DateTime fechaFin,
            decimal presupuesto)
        {
            SqlCommand cmd = new SqlCommand(
                @"UPDATE Proyectos SET
                    Nombre = @nombre,
                    TipoProyecto = @tipo,
                    FechaInicio = @inicio,
                    FechaFin = @fin,
                    Presupuesto = @presupuesto
                  WHERE Codigo = @codigo",
                conexion.AbrirConexion());

            cmd.Parameters.AddWithValue("@codigo", codigo);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@tipo", tipo);
            cmd.Parameters.AddWithValue("@inicio", fechaInicio);
            cmd.Parameters.AddWithValue("@fin", fechaFin);
            cmd.Parameters.AddWithValue("@presupuesto", presupuesto);

            cmd.ExecuteNonQuery();
            conexion.CerrarConexion();
        }

        // ======================
        // ELIMINAR
        // ======================
        public void Eliminar(string codigo)
        {
            SqlCommand cmd = new SqlCommand(
                @"DELETE FROM Proyectos WHERE Codigo = @codigo",
                conexion.AbrirConexion());

            cmd.Parameters.AddWithValue("@codigo", codigo);

            cmd.ExecuteNonQuery();
            conexion.CerrarConexion();
        }
    }
}