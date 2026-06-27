using System;
using System.Windows.Forms;
using ControlObrasConstruccion.Datos;

namespace ControlObras
{
    public partial class frmMateriales : Form
    {
        public frmMateriales()
        {
            InitializeComponent();
        }

        // ======================
        // LOAD
        // ======================
        private void frmMateriales_Load(object sender, EventArgs e)
        {
            Cargar();
        }

        // ======================
        // GUARDAR
        // ======================
        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            try
            {
                decimal precio;
                int stock;

                if (!decimal.TryParse(txtPrecio.Text, out precio))
                {
                    MessageBox.Show("Precio inválido");
                    return;
                }

                if (!int.TryParse(txtStock.Text, out stock))
                {
                    MessageBox.Show("Stock inválido");
                    return;
                }

                MaterialDAL dal = new MaterialDAL();
                dal.Insertar(
                    txtCodigo.Text,
                    txtNombre.Text,
                    txtUnidad.Text,
                    precio,
                    stock
                );

                MessageBox.Show("Material guardado correctamente");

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
        private void btnConsultar_Click_1(object sender, EventArgs e)
        {
            Cargar();
        }

        // ======================
        // MODIFICAR
        // ======================
        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            try
            {
                decimal precio;
                int stock;

                if (!decimal.TryParse(txtPrecio.Text, out precio) ||
                    !int.TryParse(txtStock.Text, out stock))
                {
                    MessageBox.Show("Datos inválidos");
                    return;
                }

                MaterialDAL dal = new MaterialDAL();
                dal.Modificar(
                    txtCodigo.Text,
                    txtNombre.Text,
                    txtUnidad.Text,
                    precio,
                    stock
                );

                MessageBox.Show("Material modificado correctamente");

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
        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Seleccione un material");
                return;
            }

            if (MessageBox.Show(
                "¿Desea eliminar este material?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                MaterialDAL dal = new MaterialDAL();
                dal.Eliminar(txtCodigo.Text);

                MessageBox.Show("Material eliminado correctamente");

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
        private void dgvMateriales_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCodigo.Text = dgvMateriales.Rows[e.RowIndex].Cells["Codigo"].Value.ToString();
                txtNombre.Text = dgvMateriales.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtUnidad.Text = dgvMateriales.Rows[e.RowIndex].Cells["Unidad"].Value.ToString();
                txtPrecio.Text = dgvMateriales.Rows[e.RowIndex].Cells["Precio"].Value.ToString();
                txtStock.Text = dgvMateriales.Rows[e.RowIndex].Cells["Stock"].Value.ToString();
            }
        }

        // ======================
        // MÉTODOS AUXILIARES
        // ======================
        private void Cargar()
        {
            MaterialDAL dal = new MaterialDAL();
            dgvMateriales.DataSource = dal.Listar();
        }

        private void Limpiar()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtUnidad.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
        }
    }
}