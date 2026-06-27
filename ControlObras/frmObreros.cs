using System;
using System.Windows.Forms;
using ControlObrasConstruccion.Datos;

namespace ControlObras
{
    public partial class frmObreros : Form
    {
        public frmObreros()
        {
            InitializeComponent();
        }

        // ======================
        // LOAD
        // ======================
        private void frmObreros_Load(object sender, EventArgs e)
        {
            Cargar();
        }

        // ======================
        // GUARDAR
        // ======================
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                decimal salario;

                if (!decimal.TryParse(txtSalario.Text, out salario))
                {
                    MessageBox.Show("Salario inválido");
                    return;
                }

                ObreroDAL dal = new ObreroDAL();
                dal.Insertar(
                    txtCodigo.Text,
                    txtNombre.Text,
                    txtCargo.Text,
                    salario
                );

                MessageBox.Show("Obrero guardado correctamente");

                Limpiar();
                Cargar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        // ======================
        // CONSULTAR
        // ======================
        private void btnConsultar_Click(object sender, EventArgs e)
        {
            Cargar();
        }

        // ======================
        // MODIFICAR
        // ======================
        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                decimal salario;

                if (!decimal.TryParse(txtSalario.Text, out salario))
                {
                    MessageBox.Show("Salario inválido");
                    return;
                }

                ObreroDAL dal = new ObreroDAL();
                dal.Modificar(
                    txtCodigo.Text,
                    txtNombre.Text,
                    txtCargo.Text,
                    salario
                );

                MessageBox.Show("Obrero modificado correctamente");

                Limpiar();
                Cargar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message);
            }
        }

        // ======================
        // ELIMINAR
        // ======================
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Seleccione un obrero");
                return;
            }

            if (MessageBox.Show(
                "¿Desea eliminar este obrero?",
                "Confirmar",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                ObreroDAL dal = new ObreroDAL();
                dal.Eliminar(txtCodigo.Text);

                MessageBox.Show("Obrero eliminado correctamente");

                Limpiar();
                Cargar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        // ======================
        // GRID CLICK
        // ======================
        private void dgvObreros_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCodigo.Text = dgvObreros.Rows[e.RowIndex].Cells["Codigo"].Value.ToString();
                txtNombre.Text = dgvObreros.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtCargo.Text = dgvObreros.Rows[e.RowIndex].Cells["Cargo"].Value.ToString();
                txtSalario.Text = dgvObreros.Rows[e.RowIndex].Cells["Salario"].Value.ToString();
            }
        }

        // ======================
        // MÉTODOS AUXILIARES
        // ======================
        private void Cargar()
        {
            ObreroDAL dal = new ObreroDAL();
            dgvObreros.DataSource = dal.Listar();
        }

        private void Limpiar()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtCargo.Clear();
            txtSalario.Clear();
        }

        private void dgvObreros_CellContentClick(object sender, EventArgs e)
        {

        }
    }
}