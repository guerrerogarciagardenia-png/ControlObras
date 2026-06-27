namespace ControlObras
{
    partial class frmMateriales
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.txtUnidad = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblUnidad = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.dgvMateriales = new System.Windows.Forms.DataGridView();
            this.btnGuardarMateriales = new System.Windows.Forms.Button();
            this.btnEliminarMateriales = new System.Windows.Forms.Button();
            this.btnModificarMateriales = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMateriales)).BeginInit();
            this.SuspendLayout();
            // 
            // txtCodigo
            // 
            this.txtCodigo.Location = new System.Drawing.Point(78, 26);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(100, 20);
            this.txtCodigo.TabIndex = 0;
            // 
            // txtStock
            // 
            this.txtStock.Location = new System.Drawing.Point(274, 70);
            this.txtStock.Name = "txtStock";
            this.txtStock.Size = new System.Drawing.Size(100, 20);
            this.txtStock.TabIndex = 1;
            // 
            // txtPrecio
            // 
            this.txtPrecio.Location = new System.Drawing.Point(78, 67);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(100, 20);
            this.txtPrecio.TabIndex = 2;
            // 
            // txtUnidad
            // 
            this.txtUnidad.Location = new System.Drawing.Point(489, 32);
            this.txtUnidad.Name = "txtUnidad";
            this.txtUnidad.Size = new System.Drawing.Size(100, 20);
            this.txtUnidad.TabIndex = 3;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(274, 29);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(100, 20);
            this.txtNombre.TabIndex = 4;
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Location = new System.Drawing.Point(32, 29);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(40, 13);
            this.lblCodigo.TabIndex = 5;
            this.lblCodigo.Text = "Codigo";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(198, 32);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(44, 13);
            this.lblNombre.TabIndex = 6;
            this.lblNombre.Text = "Nombre";
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(30, 70);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(37, 13);
            this.lblPrecio.TabIndex = 7;
            this.lblPrecio.Text = "Precio";
            // 
            // lblUnidad
            // 
            this.lblUnidad.AutoSize = true;
            this.lblUnidad.Location = new System.Drawing.Point(413, 32);
            this.lblUnidad.Name = "lblUnidad";
            this.lblUnidad.Size = new System.Drawing.Size(41, 13);
            this.lblUnidad.TabIndex = 8;
            this.lblUnidad.Text = "Unidad";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Location = new System.Drawing.Point(198, 77);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(35, 13);
            this.lblStock.TabIndex = 9;
            this.lblStock.Text = "Stock";
            // 
            // dgvMateriales
            // 
            this.dgvMateriales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMateriales.Location = new System.Drawing.Point(12, 213);
            this.dgvMateriales.Name = "dgvMateriales";
            this.dgvMateriales.ReadOnly = true;
            this.dgvMateriales.Size = new System.Drawing.Size(739, 201);
            this.dgvMateriales.TabIndex = 10;
            this.dgvMateriales.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMateriales_CellClick);
            // 
            // btnGuardarMateriales
            // 
            this.btnGuardarMateriales.Location = new System.Drawing.Point(33, 145);
            this.btnGuardarMateriales.Name = "btnGuardarMateriales";
            this.btnGuardarMateriales.Size = new System.Drawing.Size(75, 23);
            this.btnGuardarMateriales.TabIndex = 11;
            this.btnGuardarMateriales.Text = "Guardar";
            this.btnGuardarMateriales.UseVisualStyleBackColor = true;
            this.btnGuardarMateriales.Click += new System.EventHandler(this.btnGuardar_Click_1);
            // 
            // btnEliminarMateriales
            // 
            this.btnEliminarMateriales.Location = new System.Drawing.Point(554, 145);
            this.btnEliminarMateriales.Name = "btnEliminarMateriales";
            this.btnEliminarMateriales.Size = new System.Drawing.Size(75, 23);
            this.btnEliminarMateriales.TabIndex = 13;
            this.btnEliminarMateriales.Text = "Eliminar";
            this.btnEliminarMateriales.UseVisualStyleBackColor = true;
            this.btnEliminarMateriales.Click += new System.EventHandler(this.btnEliminar_Click_1);
            // 
            // btnModificarMateriales
            // 
            this.btnModificarMateriales.Location = new System.Drawing.Point(322, 145);
            this.btnModificarMateriales.Name = "btnModificarMateriales";
            this.btnModificarMateriales.Size = new System.Drawing.Size(75, 23);
            this.btnModificarMateriales.TabIndex = 14;
            this.btnModificarMateriales.Text = "Modificar";
            this.btnModificarMateriales.UseVisualStyleBackColor = true;
            this.btnModificarMateriales.Click += new System.EventHandler(this.btnModificar_Click_1);
            // 
            // frmMateriales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnModificarMateriales);
            this.Controls.Add(this.btnEliminarMateriales);
            this.Controls.Add(this.btnGuardarMateriales);
            this.Controls.Add(this.dgvMateriales);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.lblUnidad);
            this.Controls.Add(this.lblPrecio);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblCodigo);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.txtUnidad);
            this.Controls.Add(this.txtPrecio);
            this.Controls.Add(this.txtStock);
            this.Controls.Add(this.txtCodigo);
            this.Name = "frmMateriales";
            this.Text = "frmMateriales";
            this.Load += new System.EventHandler(this.frmMateriales_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMateriales)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.TextBox txtUnidad;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblUnidad;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.DataGridView dgvMateriales;
        private System.Windows.Forms.Button btnGuardarMateriales;
        private System.Windows.Forms.Button btnEliminarMateriales;
        private System.Windows.Forms.Button btnModificarMateriales;
    }
}