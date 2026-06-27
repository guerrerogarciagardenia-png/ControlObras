using System.Data.SqlClient;

namespace ControlObrasConstruccion.Datos
{
	public class Conexion
	{
		SqlConnection cn = new SqlConnection(
		@"Data Source=DESKTOP-VHLDFCP;
Initial Catalog=ControlObrasDB;
User Id=sa;
Password=123456;
TrustServerCertificate=True";

		public SqlConnection AbrirConexion()
		{
			if (cn.State == System.Data.ConnectionState.Closed)
				cn.Open();

			return cn;
		}

		public void CerrarConexion()
		{
			if (cn.State == System.Data.ConnectionState.Open)
				cn.Close();
		}
	}
}