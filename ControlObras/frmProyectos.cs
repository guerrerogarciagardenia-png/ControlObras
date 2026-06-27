using System;
using System.Windows.Forms;
using ControlObrasConstruccion.Datos;

namespace ControlObras
{
    public partial class frmProyectos : Form
    {
        public frmProyectos()
        {
            InitializeComponent();
        }

        // ======================
        // GUARDAR
        // ======================
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                ProyectoDAL dal = new ProyectoDAL();

                string codigo = txtCodigo.Text;
                string nombre = txtNombre.Text;
                string tipo = cboTipo.Text;

                DateTime fechaInicio = dtInicio.Value;
                DateTime fechaFin = dtFin.Value;

                decimal presupuesto;
                if (!decimal.TryParse(txtPresupuesto.Text, out presupuesto))
                {
                    MessageBox.Show(
                        "Ingrese un presupuesto válido (solo números)",
                        "Advertencia",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                dal.Insertar(codigo, nombre, tipo, fechaInicio, fechaFin, presupuesto);

                MessageBox.Show(
                    "Proyecto guardado correctamente",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ======================
        // LIMPIAR CAMPOS
        // ======================
        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPresupuesto.Clear();
            cboTipo.SelectedIndex = -1;
            dtInicio.Value = DateTime.Now;
            dtFin.Value = DateTime.Now;
        }

        // ======================
        // CONSULTAR
        // ======================
        private void btnConsultar_Click(object sender, EventArgs e)
        {
            try
            {
                ProyectoDAL dal = new ProyectoDAL();
                dgvProyectos.DataSource = dal.Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al consultar: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ======================
        // EVENTO DATAGRIDVIEW
        // ======================
        private void dgvProyectos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evento requerido por el diseñador
            // Puedes dejarlo vacío si no lo necesitas
        }

        private void dgvProyectos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCodigo.Text = dgvProyectos.Rows[e.RowIndex].Cells["Codigo"].Value.ToString();
                txtNombre.Text = dgvProyectos.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                cboTipo.Text = dgvProyectos.Rows[e.RowIndex].Cells["TipoProyecto"].Value.ToString();
                dtInicio.Value = Convert.ToDateTime(dgvProyectos.Rows[e.RowIndex].Cells["FechaInicio"].Value);
                dtFin.Value = Convert.ToDateTime(dgvProyectos.Rows[e.RowIndex].Cells["FechaFin"].Value);
                txtPresupuesto.Text = dgvProyectos.Rows[e.RowIndex].Cells["Presupuesto"].Value.ToString();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCodigo.Text))
                {
                    MessageBox.Show(
                        "Seleccione un proyecto para eliminar",
                        "Advertencia",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                DialogResult resp = MessageBox.Show(
                    "¿Está seguro de eliminar este proyecto?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resp == DialogResult.Yes)
                {
                    ProyectoDAL dal = new ProyectoDAL();
                    dal.Eliminar(txtCodigo.Text);

                    MessageBox.Show(
                        "Proyecto eliminado correctamente",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LimpiarCampos();
                    dgvProyectos.DataSource = dal.Listar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al eliminar: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCodigo.Text))
                {
                    MessageBox.Show(
                        "Seleccione un proyecto para modificar",
                        "Advertencia",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                string codigo = txtCodigo.Text;
                string nombre = txtNombre.Text;
                string tipo = cboTipo.Text;

                DateTime fechaInicio = dtInicio.Value;
                DateTime fechaFin = dtFin.Value;

                decimal presupuesto;
                if (!decimal.TryParse(txtPresupuesto.Text, out presupuesto))
                {
                    MessageBox.Show(
                        "Ingrese un presupuesto válido",
                        "Advertencia",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                ProyectoDAL dal = new ProyectoDAL();
                dal.Modificar(
                    codigo,
                    nombre,
                    tipo,
                    fechaInicio,
                    fechaFin,
                    presupuesto
                );

                MessageBox.Show(
                    "Proyecto modificado correctamente",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LimpiarCampos();
                dgvProyectos.DataSource = dal.Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al modificar: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}