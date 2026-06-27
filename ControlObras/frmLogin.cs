using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ControlObrasConstruccion.Datos;

namespace ControlObras
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            UsuarioDAL usuarioDAL = new UsuarioDAL();

            bool acceso = usuarioDAL.ValidarUsuario(
                txtUsuario.Text,
                txtClave.Text);

            if (acceso)
            {
                frmMenuPrincipal menu = new frmMenuPrincipal();
                menu.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }
        }

		private void txtClave_TextChanged(object sender, EventArgs e)
		{

		}
	}
}
