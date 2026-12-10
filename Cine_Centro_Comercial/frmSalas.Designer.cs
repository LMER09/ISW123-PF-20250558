namespace Cine_Centro_Comercial
{
    partial class frmSalas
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
            lblSalas = new Label();
            pnlLista = new Panel();
            btnEliminar = new Button();
            dgvSalas = new DataGridView();
            pnlFormulario = new Panel();
            btnActualizar = new Button();
            numAsientos = new NumericUpDown();
            numFilas = new NumericUpDown();
            btnLimpiar = new Button();
            btnGuardar = new Button();
            lblAsientos = new Label();
            lblFilas = new Label();
            cboTipo = new ComboBox();
            lblTipo = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            btnVolver = new Button();
            pnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSalas).BeginInit();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAsientos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numFilas).BeginInit();
            SuspendLayout();
            // 
            // lblSalas
            // 
            lblSalas.AutoSize = true;
            lblSalas.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSalas.Location = new Point(24, 20);
            lblSalas.Name = "lblSalas";
            lblSalas.Size = new Size(100, 46);
            lblSalas.TabIndex = 0;
            lblSalas.Text = "Salas";
            // 
            // pnlLista
            // 
            pnlLista.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLista.BackColor = Color.White;
            pnlLista.Controls.Add(btnEliminar);
            pnlLista.Controls.Add(dgvSalas);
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
            btnEliminar.TabIndex = 1;
            btnEliminar.Text = "Eliminar seleccionada";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvSalas
            // 
            dgvSalas.AllowUserToAddRows = false;
            dgvSalas.AllowUserToDeleteRows = false;
            dgvSalas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvSalas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSalas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSalas.Location = new Point(16, 16);
            dgvSalas.MultiSelect = false;
            dgvSalas.Name = "dgvSalas";
            dgvSalas.ReadOnly = true;
            dgvSalas.RowHeadersVisible = false;
            dgvSalas.RowHeadersWidth = 51;
            dgvSalas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSalas.Size = new Size(580, 374);
            dgvSalas.TabIndex = 0;
            dgvSalas.CellClick += dgvSalas_CellClick;
            // 
            // pnlFormulario
            // 
            pnlFormulario.BackColor = Color.White;
            pnlFormulario.Controls.Add(btnActualizar);
            pnlFormulario.Controls.Add(numAsientos);
            pnlFormulario.Controls.Add(numFilas);
            pnlFormulario.Controls.Add(btnLimpiar);
            pnlFormulario.Controls.Add(btnGuardar);
            pnlFormulario.Controls.Add(lblAsientos);
            pnlFormulario.Controls.Add(lblFilas);
            pnlFormulario.Controls.Add(cboTipo);
            pnlFormulario.Controls.Add(lblTipo);
            pnlFormulario.Controls.Add(txtNombre);
            pnlFormulario.Controls.Add(lblNombre);
            pnlFormulario.Location = new Point(24, 80);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Size = new Size(300, 460);
            pnlFormulario.TabIndex = 3;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(27, 31, 59);
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(20, 345);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(260, 40);
            btnActualizar.TabIndex = 12;
            btnActualizar.Text = "Actualizar sala";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // numAsientos
            // 
            numAsientos.Location = new Point(20, 237);
            numAsientos.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            numAsientos.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numAsientos.Name = "numAsientos";
            numAsientos.Size = new Size(260, 27);
            numAsientos.TabIndex = 11;
            numAsientos.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numFilas
            // 
            numFilas.Location = new Point(20, 172);
            numFilas.Maximum = new decimal(new int[] { 26, 0, 0, 0 });
            numFilas.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numFilas.Name = "numFilas";
            numFilas.Size = new Size(260, 27);
            numFilas.TabIndex = 10;
            numFilas.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnLimpiar
            // 
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Location = new Point(20, 395);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(260, 36);
            btnLimpiar.TabIndex = 9;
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
            btnGuardar.Location = new Point(20, 295);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(260, 40);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar sala";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // lblAsientos
            // 
            lblAsientos.AutoSize = true;
            lblAsientos.Location = new Point(20, 215);
            lblAsientos.Name = "lblAsientos";
            lblAsientos.Size = new Size(126, 20);
            lblAsientos.TabIndex = 6;
            lblAsientos.Text = "Asientos por filas:";
            // 
            // lblFilas
            // 
            lblFilas.AutoSize = true;
            lblFilas.Location = new Point(20, 150);
            lblFilas.Name = "lblFilas";
            lblFilas.Size = new Size(41, 20);
            lblFilas.TabIndex = 4;
            lblFilas.Text = "Filas:\r\n";
            // 
            // cboTipo
            // 
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.FormattingEnabled = true;
            cboTipo.Items.AddRange(new object[] { "Normal", "3D", "VIP" });
            cboTipo.Location = new Point(20, 107);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(260, 28);
            cboTipo.TabIndex = 3;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(20, 85);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(93, 20);
            lblTipo.TabIndex = 2;
            lblTipo.Text = "Tipo de sala:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(20, 42);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(260, 27);
            txtNombre.TabIndex = 1;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(20, 20);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre:";
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Location = new Point(818, 28);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(140, 36);
            btnVolver.TabIndex = 4;
            btnVolver.Text = "Volver al inicio";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // frmSalas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 241, 245);
            ClientSize = new Size(964, 556);
            Controls.Add(btnVolver);
            Controls.Add(pnlFormulario);
            Controls.Add(pnlLista);
            Controls.Add(lblSalas);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmSalas";
            Text = "frmSalas";
            Load += frmSalas_Load;
            pnlLista.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSalas).EndInit();
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAsientos).EndInit();
            ((System.ComponentModel.ISupportInitialize)numFilas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSalas;
        private Panel pnlLista;
        private Panel pnlFormulario;
        private TextBox txtNombre;
        private Label lblNombre;
        private Label lblFilas;
        private ComboBox cboTipo;
        private Label lblTipo;
        private Button btnLimpiar;
        private Button btnGuardar;
        private Label lblAsientos;
        private Button btnEliminar;
        private DataGridView dgvSalas;
        private Button btnVolver;
        private NumericUpDown numAsientos;
        private NumericUpDown numFilas;
        private Button btnActualizar;
    }
}