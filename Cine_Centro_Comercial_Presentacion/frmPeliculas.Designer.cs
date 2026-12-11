namespace Cine_Centro_Comercial
{
    partial class frmPeliculas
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
            lblTitulo = new Label();
            pnlFormulario = new Panel();
            btnActualizar = new Button();
            numDuracion = new NumericUpDown();
            btnLimpiar = new Button();
            btnGuardar = new Button();
            cboClasificacion = new ComboBox();
            lblClasificacion = new Label();
            label1 = new Label();
            txtTitulo = new TextBox();
            lblTituloPelicula = new Label();
            pnlLista = new Panel();
            btnEliminar = new Button();
            dgvPeliculas = new DataGridView();
            txtBuscar = new TextBox();
            lblBuscar = new Label();
            btnVolver = new Button();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDuracion).BeginInit();
            pnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPeliculas).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(24, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(158, 46);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Peliculas";
            // 
            // pnlFormulario
            // 
            pnlFormulario.BackColor = Color.White;
            pnlFormulario.Controls.Add(btnActualizar);
            pnlFormulario.Controls.Add(numDuracion);
            pnlFormulario.Controls.Add(btnLimpiar);
            pnlFormulario.Controls.Add(btnGuardar);
            pnlFormulario.Controls.Add(cboClasificacion);
            pnlFormulario.Controls.Add(lblClasificacion);
            pnlFormulario.Controls.Add(label1);
            pnlFormulario.Controls.Add(txtTitulo);
            pnlFormulario.Controls.Add(lblTituloPelicula);
            pnlFormulario.Location = new Point(24, 80);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Size = new Size(300, 460);
            pnlFormulario.TabIndex = 1;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(27, 31, 59);
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(20, 280);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(260, 40);
            btnActualizar.TabIndex = 9;
            btnActualizar.Text = "Actualizar pelicula";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // numDuracion
            // 
            numDuracion.Location = new Point(20, 107);
            numDuracion.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            numDuracion.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDuracion.Name = "numDuracion";
            numDuracion.Size = new Size(260, 27);
            numDuracion.TabIndex = 8;
            numDuracion.Value = new decimal(new int[] { 90, 0, 0, 0 });
            // 
            // btnLimpiar
            // 
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Location = new Point(20, 330);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(260, 36);
            btnLimpiar.TabIndex = 7;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(181, 40, 30);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(20, 230);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(260, 40);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "Guardar pelicula";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // cboClasificacion
            // 
            cboClasificacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboClasificacion.FormattingEnabled = true;
            cboClasificacion.Items.AddRange(new object[] { "Todos", "12+", "15+", "18+" });
            cboClasificacion.Location = new Point(20, 172);
            cboClasificacion.Name = "cboClasificacion";
            cboClasificacion.Size = new Size(260, 28);
            cboClasificacion.TabIndex = 5;
            // 
            // lblClasificacion
            // 
            lblClasificacion.AutoSize = true;
            lblClasificacion.Location = new Point(20, 150);
            lblClasificacion.Name = "lblClasificacion";
            lblClasificacion.Size = new Size(95, 20);
            lblClasificacion.TabIndex = 4;
            lblClasificacion.Text = "Clasificacion:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 85);
            label1.Name = "label1";
            label1.Size = new Size(139, 20);
            label1.TabIndex = 2;
            label1.Text = "Duracion (minutos):";
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(20, 42);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(260, 27);
            txtTitulo.TabIndex = 1;
            // 
            // lblTituloPelicula
            // 
            lblTituloPelicula.AutoSize = true;
            lblTituloPelicula.Location = new Point(20, 20);
            lblTituloPelicula.Name = "lblTituloPelicula";
            lblTituloPelicula.Size = new Size(50, 20);
            lblTituloPelicula.TabIndex = 0;
            lblTituloPelicula.Text = "Titulo:";
            // 
            // pnlLista
            // 
            pnlLista.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLista.BackColor = Color.White;
            pnlLista.Controls.Add(btnEliminar);
            pnlLista.Controls.Add(dgvPeliculas);
            pnlLista.Controls.Add(txtBuscar);
            pnlLista.Controls.Add(lblBuscar);
            pnlLista.Location = new Point(344, 80);
            pnlLista.Name = "pnlLista";
            pnlLista.Size = new Size(614, 460);
            pnlLista.TabIndex = 2;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Location = new Point(16, 405);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(580, 36);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar seleccionada";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvPeliculas
            // 
            dgvPeliculas.AllowUserToAddRows = false;
            dgvPeliculas.AllowUserToDeleteRows = false;
            dgvPeliculas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvPeliculas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPeliculas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPeliculas.Location = new Point(16, 80);
            dgvPeliculas.MultiSelect = false;
            dgvPeliculas.Name = "dgvPeliculas";
            dgvPeliculas.ReadOnly = true;
            dgvPeliculas.RowHeadersVisible = false;
            dgvPeliculas.RowHeadersWidth = 51;
            dgvPeliculas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPeliculas.Size = new Size(580, 310);
            dgvPeliculas.TabIndex = 2;
            dgvPeliculas.CellClick += dgvPeliculas_CellClick;
            // 
            // txtBuscar
            // 
            txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBuscar.Location = new Point(16, 38);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(580, 27);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(16, 16);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(121, 20);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar por titulo:";
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Location = new Point(818, 28);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(140, 36);
            btnVolver.TabIndex = 3;
            btnVolver.Text = "Volver al inicio";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // frmPeliculas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 241, 245);
            ClientSize = new Size(982, 603);
            Controls.Add(btnVolver);
            Controls.Add(pnlLista);
            Controls.Add(pnlFormulario);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmPeliculas";
            Text = "frmPeliculas";
            Load += frmPeliculas_Load;
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDuracion).EndInit();
            pnlLista.ResumeLayout(false);
            pnlLista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPeliculas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Panel pnlFormulario;
        private Label lblTituloPelicula;
        private Panel pnlLista;
        private ComboBox cboClasificacion;
        private Label lblClasificacion;
        private Label label1;
        private TextBox txtTitulo;
        private Button btnLimpiar;
        private Button btnGuardar;
        private Label lblBuscar;
        private Button btnEliminar;
        private DataGridView dgvPeliculas;
        private TextBox txtBuscar;
        private Button btnVolver;
        private NumericUpDown numDuracion;
        private Button btnActualizar;
    }
}