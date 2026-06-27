using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControlObras
{
    public partial class frmMenuPrincipal : Form
    {
        public frmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnProyectos_Click(object sender, EventArgs e)
        {
            frmProyectos frm = new frmProyectos();
            frm.Show();
        }

        private void frmMenuPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void btnMateriales_Click(object sender, EventArgs e)
        {
            frmMateriales frm = new frmMateriales();
            frm.Show();
        }

        private void btnObreros_Click(object sender, EventArgs e)
        {
            frmObreros frm = new frmObreros();
            frm.Show();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            frmReportes frm = new frmReportes();
            frm.Show();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            // Mostrar formulario de login
            frmLogin login = new frmLogin();
            login.Show();

            // Cerrar el menú principal
            this.Hide();
        }
    }
}
