namespace Cine_Centro_Comercial
{
    partial class frmFunciones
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
            btnVolver = new Button();
            lblFunciones = new Label();
            pnlFormulario = new Panel();
            btnLimpiar = new Button();
            btnActualizar = new Button();
            btnGuardar = new Button();
            dtpHora = new DateTimePicker();
            lblHora = new Label();
            dtpFecha = new DateTimePicker();
            lblFecha = new Label();
            cboSala = new ComboBox();
            lblSala = new Label();
            cboPelicula = new ComboBox();
            lblPelicula = new Label();
            pnlLista = new Panel();
            txtBuscar = new TextBox();
            lblBuscar = new Label();
            btnEliminar = new Button();
            dgvFunciones = new DataGridView();
            pnlFormulario.SuspendLayout();
            pnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFunciones).BeginInit();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Location = new Point(818, 28);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(140, 36);
            btnVolver.TabIndex = 6;
            btnVolver.Text = "Volver al inicio";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblFunciones
            // 
            lblFunciones.AutoSize = true;
            lblFunciones.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFunciones.Location = new Point(24, 20);
            lblFunciones.Name = "lblFunciones";
            lblFunciones.Size = new Size(181, 46);
            lblFunciones.TabIndex = 5;
            lblFunciones.Text = "Funciones";
            // 
            // pnlFormulario
            // 
            pnlFormulario.BackColor = Color.White;
            pnlFormulario.Controls.Add(btnLimpiar);
            pnlFormulario.Controls.Add(btnActualizar);
            pnlFormulario.Controls.Add(btnGuardar);
            pnlFormulario.Controls.Add(dtpHora);
            pnlFormulario.Controls.Add(lblHora);
            pnlFormulario.Controls.Add(dtpFecha);
            pnlFormulario.Controls.Add(lblFecha);
            pnlFormulario.Controls.Add(cboSala);
            pnlFormulario.Controls.Add(lblSala);
            pnlFormulario.Controls.Add(cboPelicula);
            pnlFormulario.Controls.Add(lblPelicula);
            pnlFormulario.Location = new Point(24, 80);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Size = new Size(300, 460);
            pnlFormulario.TabIndex = 7;
            // 
            // btnLimpiar
            // 
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Location = new Point(20, 395);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(260, 36);
            btnLimpiar.TabIndex = 10;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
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
            btnActualizar.TabIndex = 9;
            btnActualizar.Text = "Actualizar funcion";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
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
            btnGuardar.Text = "Guardar funcion";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // dtpHora
            // 
            dtpHora.Format = DateTimePickerFormat.Time;
            dtpHora.Location = new Point(20, 237);
            dtpHora.Name = "dtpHora";
            dtpHora.ShowUpDown = true;
            dtpHora.Size = new Size(260, 27);
            dtpHora.TabIndex = 7;
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Location = new Point(20, 215);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(45, 20);
            lblHora.TabIndex = 6;
            lblHora.Text = "Hora:";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(20, 172);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(260, 27);
            dtpFecha.TabIndex = 5;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(20, 150);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "Fecha:";
            // 
            // cboSala
            // 
            cboSala.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSala.FormattingEnabled = true;
            cboSala.Location = new Point(20, 107);
            cboSala.Name = "cboSala";
            cboSala.Size = new Size(260, 28);
            cboSala.TabIndex = 3;
            // 
            // lblSala
            // 
            lblSala.AutoSize = true;
            lblSala.Location = new Point(20, 85);
            lblSala.Name = "lblSala";
            lblSala.Size = new Size(40, 20);
            lblSala.TabIndex = 2;
            lblSala.Text = "Sala:";
            // 
            // cboPelicula
            // 
            cboPelicula.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPelicula.FormattingEnabled = true;
            cboPelicula.Location = new Point(20, 42);
            cboPelicula.Name = "cboPelicula";
            cboPelicula.Size = new Size(260, 28);
            cboPelicula.TabIndex = 1;
            // 
            // lblPelicula
            // 
            lblPelicula.AutoSize = true;
            lblPelicula.Location = new Point(20, 20);
            lblPelicula.Name = "lblPelicula";
            lblPelicula.Size = new Size(62, 20);
            lblPelicula.TabIndex = 0;
            lblPelicula.Text = "Pelicula:";
            // 
            // pnlLista
            // 
            pnlLista.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLista.BackColor = Color.White;
            pnlLista.Controls.Add(txtBuscar);
            pnlLista.Controls.Add(lblBuscar);
            pnlLista.Controls.Add(btnEliminar);
            pnlLista.Controls.Add(dgvFunciones);
            pnlLista.Location = new Point(344, 80);
            pnlLista.Name = "pnlLista";
            pnlLista.Size = new Size(614, 460);
            pnlLista.TabIndex = 8;
            // 
            // txtBuscar
            // 
            txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBuscar.Location = new Point(16, 38);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(580, 27);
            txtBuscar.TabIndex = 3;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(16, 16);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(138, 20);
            lblBuscar.TabIndex = 2;
            lblBuscar.Text = "Buscar por pelicula:";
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
            // dgvFunciones
            // 
            dgvFunciones.AllowUserToAddRows = false;
            dgvFunciones.AllowUserToDeleteRows = false;
            dgvFunciones.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvFunciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFunciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFunciones.Location = new Point(16, 80);
            dgvFunciones.MultiSelect = false;
            dgvFunciones.Name = "dgvFunciones";
            dgvFunciones.ReadOnly = true;
            dgvFunciones.RowHeadersVisible = false;
            dgvFunciones.RowHeadersWidth = 51;
            dgvFunciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFunciones.Size = new Size(580, 310);
            dgvFunciones.TabIndex = 0;
            dgvFunciones.CellClick += dgvFunciones_CellClick;
            // 
            // frmFunciones
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 241, 245);
            ClientSize = new Size(964, 556);
            Controls.Add(pnlLista);
            Controls.Add(pnlFormulario);
            Controls.Add(btnVolver);
            Controls.Add(lblFunciones);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmFunciones";
            Text = "frmFunciones";
            Load += frmFunciones_Load;
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            pnlLista.ResumeLayout(false);
            pnlLista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFunciones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVolver;
        private Label lblFunciones;
        private Panel pnlFormulario;
        private Panel pnlLista;
        private DateTimePicker dtpFecha;
        private Label lblFecha;
        private ComboBox cboSala;
        private Label lblSala;
        private ComboBox cboPelicula;
        private Label lblPelicula;
        private Button btnGuardar;
        private DateTimePicker dtpHora;
        private Label lblHora;
        private Button btnLimpiar;
        private Button btnActualizar;
        private DataGridView dgvFunciones;
        private Button btnEliminar;
        private TextBox txtBuscar;
        private Label lblBuscar;
    }
}