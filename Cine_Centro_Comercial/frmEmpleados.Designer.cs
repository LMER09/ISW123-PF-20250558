namespace Cine_Centro_Comercial
{
    partial class frmEmpleados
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
            lblEmpleados = new Label();
            pnlLista = new Panel();
            btnEliminar = new Button();
            dgvEmpleados = new DataGridView();
            pnlFormulario = new Panel();
            btnActualizar = new Button();
            btnLimpiar = new Button();
            btnGuardar = new Button();
            cboRol = new ComboBox();
            lblRol = new Label();
            txtClave = new TextBox();
            lblClave = new Label();
            txtUsuario = new TextBox();
            lblUsuario = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            btnVolver = new Button();
            pnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).BeginInit();
            pnlFormulario.SuspendLayout();
            SuspendLayout();
            // 
            // lblEmpleados
            // 
            lblEmpleados.AutoSize = true;
            lblEmpleados.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmpleados.Location = new Point(24, 20);
            lblEmpleados.Name = "lblEmpleados";
            lblEmpleados.Size = new Size(176, 46);
            lblEmpleados.TabIndex = 0;
            lblEmpleados.Text = "Empleados";
            // 
            // pnlLista
            // 
            pnlLista.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLista.BackColor = Color.White;
            pnlLista.Controls.Add(btnEliminar);
            pnlLista.Controls.Add(dgvEmpleados);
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
            btnEliminar.Text = "Eliminar seleccionado";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvEmpleados
            // 
            dgvEmpleados.AllowUserToAddRows = false;
            dgvEmpleados.AllowUserToDeleteRows = false;
            dgvEmpleados.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvEmpleados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmpleados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmpleados.Location = new Point(16, 16);
            dgvEmpleados.MultiSelect = false;
            dgvEmpleados.Name = "dgvEmpleados";
            dgvEmpleados.ReadOnly = true;
            dgvEmpleados.RowHeadersVisible = false;
            dgvEmpleados.RowHeadersWidth = 51;
            dgvEmpleados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmpleados.Size = new Size(580, 374);
            dgvEmpleados.TabIndex = 0;
            dgvEmpleados.CellClick += dgvEmpleados_CellClick;
            // 
            // pnlFormulario
            // 
            pnlFormulario.BackColor = Color.White;
            pnlFormulario.Controls.Add(btnActualizar);
            pnlFormulario.Controls.Add(btnLimpiar);
            pnlFormulario.Controls.Add(btnGuardar);
            pnlFormulario.Controls.Add(cboRol);
            pnlFormulario.Controls.Add(lblRol);
            pnlFormulario.Controls.Add(txtClave);
            pnlFormulario.Controls.Add(lblClave);
            pnlFormulario.Controls.Add(txtUsuario);
            pnlFormulario.Controls.Add(lblUsuario);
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
            btnActualizar.TabIndex = 10;
            btnActualizar.Text = "Actualizar empleado";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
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
            btnGuardar.Text = "Guardar empleado";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // cboRol
            // 
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRol.FormattingEnabled = true;
            cboRol.Items.AddRange(new object[] { "Cajero", "Administrador" });
            cboRol.Location = new Point(20, 237);
            cboRol.Name = "cboRol";
            cboRol.Size = new Size(260, 28);
            cboRol.TabIndex = 7;
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Location = new Point(20, 215);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(34, 20);
            lblRol.TabIndex = 6;
            lblRol.Text = "Rol:";
            // 
            // txtClave
            // 
            txtClave.Location = new Point(20, 172);
            txtClave.Name = "txtClave";
            txtClave.PasswordChar = '*';
            txtClave.Size = new Size(260, 27);
            txtClave.TabIndex = 5;
            // 
            // lblClave
            // 
            lblClave.AutoSize = true;
            lblClave.Location = new Point(20, 150);
            lblClave.Name = "lblClave";
            lblClave.Size = new Size(50, 20);
            lblClave.TabIndex = 4;
            lblClave.Text = "Clave:";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(20, 107);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(260, 27);
            txtUsuario.TabIndex = 3;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(20, 85);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(64, 20);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Usuario:";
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
            // frmEmpleados
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 241, 245);
            ClientSize = new Size(964, 556);
            Controls.Add(btnVolver);
            Controls.Add(pnlFormulario);
            Controls.Add(pnlLista);
            Controls.Add(lblEmpleados);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmEmpleados";
            Text = "frmEmpleados";
            Load += frmEmpleados_Load;
            pnlLista.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).EndInit();
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmpleados;
        private Panel pnlLista;
        private Panel pnlFormulario;
        private TextBox txtNombre;
        private Label lblNombre;
        private TextBox txtUsuario;
        private Label lblUsuario;
        private TextBox txtClave;
        private Label lblClave;
        private ComboBox cboRol;
        private Label lblRol;
        private Button btnLimpiar;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private DataGridView dgvEmpleados;
        private Button btnVolver;
    }
}