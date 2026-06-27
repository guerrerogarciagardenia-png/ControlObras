using System;
using System.Data;
using System.Windows.Forms;
using ControlObrasConstruccion.Datos;

namespace ControlObras
{
    public partial class frmReportes : Form
    {
        public frmReportes()
        {
            InitializeComponent();
        }

        
        // LOAD
       
        private void frmReportes_Load(object sender, EventArgs e)
        {
            cboTipoReporte.Items.Clear();
            cboTipoReporte.Items.Add("Obreros");
            cboTipoReporte.Items.Add("Materiales");
            cboTipoReporte.Items.Add("Proyectos");
            cboTipoReporte.SelectedIndex = 0;
        }

       
        // EVENTO COMBO
        private void cboTipoReporte_SelectedIndexChanged(object sender, EventArgs e)
        {
            // El reporte se genera con el botón
        }

        // ======================
        // GENERAR REPORTE
        // ======================
        private void btnGenerar_Click_1(object sender, EventArgs e)
        {
            if (cboTipoReporte.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un tipo de reporte");
                return;
            }

            string tipo = cboTipoReporte.SelectedItem.ToString();

            switch (tipo)
            {
                case "Obreros":
                    CargarObreros();
                    break;

                case "Materiales":
                    CargarMateriales();
                    break;

                case "Proyectos":
                    CargarProyectos();
                    break;
            }
        }

        // ======================
        // REPORTES
        // ======================
        private void CargarObreros()
        {
            ObreroDAL dal = new ObreroDAL();
            dgvReportes.DataSource = dal.Listar();
        }

        private void CargarMateriales()
        {
            MaterialDAL dal = new MaterialDAL();
            dgvReportes.DataSource = dal.Listar();
        }

        private void CargarProyectos()
        {
            ProyectoDAL dal = new ProyectoDAL();
            dgvReportes.DataSource = dal.Listar();
        }

        // ======================
        // CERRAR
        // ======================
        private void btnCerrar_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}