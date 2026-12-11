namespace Cine_Centro_Comercial
{
    partial class frmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            pnlMenu = new Panel();
            btnInicio = new Button();
            pnlLinea = new Panel();
            lblBienvenido = new Label();
            lblRol = new Label();
            lblCine = new Label();
            btnVenta = new Button();
            btnBoletos = new Button();
            btnPeliculas = new Button();
            btnSalas = new Button();
            btnFunciones = new Button();
            btnEmpleados = new Button();
            btnCerrarSesion = new Button();
            pnlContenido = new Panel();
            picInicio = new PictureBox();
            pnlMenu.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picInicio).BeginInit();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(27, 31, 59);
            pnlMenu.Controls.Add(btnInicio);
            pnlMenu.Controls.Add(pnlLinea);
            pnlMenu.Controls.Add(lblBienvenido);
            pnlMenu.Controls.Add(lblRol);
            pnlMenu.Controls.Add(lblCine);
            pnlMenu.Controls.Add(btnVenta);
            pnlMenu.Controls.Add(btnBoletos);
            pnlMenu.Controls.Add(btnPeliculas);
            pnlMenu.Controls.Add(btnSalas);
            pnlMenu.Controls.Add(btnFunciones);
            pnlMenu.Controls.Add(btnEmpleados);
            pnlMenu.Controls.Add(btnCerrarSesion);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(200, 556);
            pnlMenu.TabIndex = 0;
            // 
            // btnInicio
            // 
            btnInicio.FlatAppearance.BorderSize = 0;
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.ForeColor = Color.White;
            btnInicio.Location = new Point(0, 120);
            btnInicio.Name = "btnInicio";
            btnInicio.Padding = new Padding(20, 0, 0, 0);
            btnInicio.Size = new Size(200, 45);
            btnInicio.TabIndex = 9;
            btnInicio.Text = "Inicio";
            btnInicio.TextAlign = ContentAlignment.MiddleLeft;
            btnInicio.UseVisualStyleBackColor = true;
            btnInicio.Click += btnInicio_Click;
            // 
            // pnlLinea
            // 
            pnlLinea.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            pnlLinea.BackColor = Color.FromArgb(70, 78, 110);
            pnlLinea.Location = new Point(20, 433);
            pnlLinea.Name = "pnlLinea";
            pnlLinea.Size = new Size(160, 1);
            pnlLinea.TabIndex = 8;
            // 
            // lblBienvenido
            // 
            lblBienvenido.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblBienvenido.AutoSize = true;
            lblBienvenido.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBienvenido.ForeColor = Color.White;
            lblBienvenido.Location = new Point(20, 448);
            lblBienvenido.Name = "lblBienvenido";
            lblBienvenido.Size = new Size(83, 20);
            lblBienvenido.TabIndex = 0;
            lblBienvenido.Text = "Bienvenido";
            // 
            // lblRol
            // 
            lblRol.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblRol.AutoSize = true;
            lblRol.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRol.ForeColor = Color.Silver;
            lblRol.Location = new Point(20, 473);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(18, 20);
            lblRol.TabIndex = 1;
            lblRol.Text = "...";
            // 
            // lblCine
            // 
            lblCine.AutoSize = true;
            lblCine.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCine.ForeColor = Color.White;
            lblCine.Location = new Point(20, 40);
            lblCine.Name = "lblCine";
            lblCine.Size = new Size(150, 31);
            lblCine.TabIndex = 1;
            lblCine.Text = "CINE CARIBE";
            // 
            // btnVenta
            // 
            btnVenta.FlatAppearance.BorderSize = 0;
            btnVenta.FlatStyle = FlatStyle.Flat;
            btnVenta.ForeColor = Color.White;
            btnVenta.Location = new Point(0, 165);
            btnVenta.Name = "btnVenta";
            btnVenta.Padding = new Padding(20, 0, 0, 0);
            btnVenta.Size = new Size(200, 45);
            btnVenta.TabIndex = 1;
            btnVenta.Text = "Venta de boletos";
            btnVenta.TextAlign = ContentAlignment.MiddleLeft;
            btnVenta.UseVisualStyleBackColor = true;
            btnVenta.Click += btnVenta_Click;
            // 
            // btnBoletos
            // 
            btnBoletos.FlatAppearance.BorderSize = 0;
            btnBoletos.FlatStyle = FlatStyle.Flat;
            btnBoletos.ForeColor = Color.White;
            btnBoletos.Location = new Point(0, 345);
            btnBoletos.Name = "btnBoletos";
            btnBoletos.Padding = new Padding(20, 0, 0, 0);
            btnBoletos.Size = new Size(200, 45);
            btnBoletos.TabIndex = 2;
            btnBoletos.Text = "Boletos vendidos";
            btnBoletos.TextAlign = ContentAlignment.MiddleLeft;
            btnBoletos.UseVisualStyleBackColor = true;
            btnBoletos.Click += btnBoletos_Click;
            // 
            // btnPeliculas
            // 
            btnPeliculas.FlatAppearance.BorderSize = 0;
            btnPeliculas.FlatStyle = FlatStyle.Flat;
            btnPeliculas.ForeColor = Color.White;
            btnPeliculas.Location = new Point(0, 210);
            btnPeliculas.Name = "btnPeliculas";
            btnPeliculas.Padding = new Padding(20, 0, 0, 0);
            btnPeliculas.Size = new Size(200, 45);
            btnPeliculas.TabIndex = 3;
            btnPeliculas.Text = "Peliculas";
            btnPeliculas.TextAlign = ContentAlignment.MiddleLeft;
            btnPeliculas.UseVisualStyleBackColor = true;
            btnPeliculas.Click += btnPeliculas_Click;
            // 
            // btnSalas
            // 
            btnSalas.FlatAppearance.BorderSize = 0;
            btnSalas.FlatStyle = FlatStyle.Flat;
            btnSalas.ForeColor = Color.White;
            btnSalas.Location = new Point(0, 255);
            btnSalas.Name = "btnSalas";
            btnSalas.Padding = new Padding(20, 0, 0, 0);
            btnSalas.Size = new Size(200, 45);
            btnSalas.TabIndex = 4;
            btnSalas.Text = "Salas";
            btnSalas.TextAlign = ContentAlignment.MiddleLeft;
            btnSalas.UseVisualStyleBackColor = true;
            btnSalas.Click += btnSalas_Click;
            // 
            // btnFunciones
            // 
            btnFunciones.FlatAppearance.BorderSize = 0;
            btnFunciones.FlatStyle = FlatStyle.Flat;
            btnFunciones.ForeColor = Color.White;
            btnFunciones.Location = new Point(0, 300);
            btnFunciones.Name = "btnFunciones";
            btnFunciones.Padding = new Padding(20, 0, 0, 0);
            btnFunciones.Size = new Size(200, 45);
            btnFunciones.TabIndex = 5;
            btnFunciones.Text = "Funciones";
            btnFunciones.TextAlign = ContentAlignment.MiddleLeft;
            btnFunciones.UseVisualStyleBackColor = true;
            btnFunciones.Click += btnFunciones_Click;
            // 
            // btnEmpleados
            // 
            btnEmpleados.FlatAppearance.BorderSize = 0;
            btnEmpleados.FlatStyle = FlatStyle.Flat;
            btnEmpleados.ForeColor = Color.White;
            btnEmpleados.Location = new Point(0, 390);
            btnEmpleados.Name = "btnEmpleados";
            btnEmpleados.Padding = new Padding(20, 0, 0, 0);
            btnEmpleados.Size = new Size(200, 45);
            btnEmpleados.TabIndex = 6;
            btnEmpleados.Text = "Empleados";
            btnEmpleados.TextAlign = ContentAlignment.MiddleLeft;
            btnEmpleados.UseVisualStyleBackColor = true;
            btnEmpleados.Click += btnEmpleados_Click;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.ForeColor = Color.White;
            btnCerrarSesion.ImageAlign = ContentAlignment.MiddleLeft;
            btnCerrarSesion.Location = new Point(0, 503);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Padding = new Padding(20, 0, 0, 0);
            btnCerrarSesion.Size = new Size(200, 45);
            btnCerrarSesion.TabIndex = 7;
            btnCerrarSesion.Text = "Cerrar sesion";
            btnCerrarSesion.TextAlign = ContentAlignment.MiddleLeft;
            btnCerrarSesion.UseVisualStyleBackColor = true;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.FromArgb(240, 241, 245);
            pnlContenido.Controls.Add(picInicio);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(200, 0);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(965, 556);
            pnlContenido.TabIndex = 1;
            // 
            // picInicio
            // 
            picInicio.BackColor = Color.Transparent;
            picInicio.Dock = DockStyle.Fill;
            picInicio.Image = (Image)resources.GetObject("picInicio.Image");
            picInicio.Location = new Point(0, 0);
            picInicio.Name = "picInicio";
            picInicio.Size = new Size(965, 556);
            picInicio.SizeMode = PictureBoxSizeMode.Zoom;
            picInicio.TabIndex = 0;
            picInicio.TabStop = false;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1165, 556);
            Controls.Add(pnlContenido);
            Controls.Add(pnlMenu);
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cine Caribe";
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picInicio).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Label lblCine;
        private Button btnSalas;
        private Button btnPeliculas;
        private Button btnBoletos;
        private Button btnVenta;
        private Button btnCerrarSesion;
        private Button btnEmpleados;
        private Button btnFunciones;
        private Panel pnlContenido;
        private Label lblRol;
        private Label lblBienvenido;
        private Panel pnlLinea;
        private PictureBox picInicio;
        private Button btnInicio;
    }
}