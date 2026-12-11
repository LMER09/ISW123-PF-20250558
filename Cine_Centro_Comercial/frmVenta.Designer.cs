namespace Cine_Centro_Comercial
{
    partial class frmVenta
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
            lblVenta = new Label();
            btnVolver = new Button();
            pnlFuncion = new Panel();
            flpCartelera = new FlowLayoutPanel();
            lblFuncion = new Label();
            pnlClientes = new Panel();
            numTercera = new NumericUpDown();
            lblTercera = new Label();
            numMenores = new NumericUpDown();
            lblMenores = new Label();
            numAdultos = new NumericUpDown();
            lblAdultos = new Label();
            lblCantidad = new Label();
            pnlAsientos = new Panel();
            lblcuadroOcupado = new Label();
            lblcuadroSeleccionado = new Label();
            lblcuadroLibre = new Label();
            lblOcupado = new Label();
            lblSeleccionado = new Label();
            lblLibre = new Label();
            pnlMapa = new Panel();
            lblPantalla = new Label();
            lblAsientos = new Label();
            pnlResumen = new Panel();
            btnVender = new Button();
            lblTotal = new Label();
            lblTotalTexto = new Label();
            lblResDescuento = new Label();
            lblResAsientos = new Label();
            lblResFuncion = new Label();
            pnlFuncion.SuspendLayout();
            pnlClientes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTercera).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMenores).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos).BeginInit();
            pnlAsientos.SuspendLayout();
            pnlResumen.SuspendLayout();
            SuspendLayout();
            // 
            // lblVenta
            // 
            lblVenta.AutoSize = true;
            lblVenta.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVenta.Location = new Point(24, 20);
            lblVenta.Name = "lblVenta";
            lblVenta.Size = new Size(287, 46);
            lblVenta.TabIndex = 0;
            lblVenta.Text = "Venta de boletos";
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Location = new Point(836, 28);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(140, 36);
            btnVolver.TabIndex = 1;
            btnVolver.Text = "Volver al inicio";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // pnlFuncion
            // 
            pnlFuncion.BackColor = Color.White;
            pnlFuncion.Controls.Add(flpCartelera);
            pnlFuncion.Controls.Add(lblFuncion);
            pnlFuncion.Location = new Point(24, 80);
            pnlFuncion.Name = "pnlFuncion";
            pnlFuncion.Size = new Size(300, 170);
            pnlFuncion.TabIndex = 2;
            // 
            // flpCartelera
            // 
            flpCartelera.AutoScroll = true;
            flpCartelera.FlowDirection = FlowDirection.TopDown;
            flpCartelera.Location = new Point(12, 44);
            flpCartelera.Name = "flpCartelera";
            flpCartelera.Size = new Size(276, 116);
            flpCartelera.TabIndex = 1;
            flpCartelera.WrapContents = false;
            // 
            // lblFuncion
            // 
            lblFuncion.AutoSize = true;
            lblFuncion.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFuncion.Location = new Point(20, 12);
            lblFuncion.Name = "lblFuncion";
            lblFuncion.Size = new Size(95, 25);
            lblFuncion.TabIndex = 0;
            lblFuncion.Text = "Cartelera:";
            // 
            // pnlClientes
            // 
            pnlClientes.BackColor = Color.White;
            pnlClientes.Controls.Add(numTercera);
            pnlClientes.Controls.Add(lblTercera);
            pnlClientes.Controls.Add(numMenores);
            pnlClientes.Controls.Add(lblMenores);
            pnlClientes.Controls.Add(numAdultos);
            pnlClientes.Controls.Add(lblAdultos);
            pnlClientes.Controls.Add(lblCantidad);
            pnlClientes.Location = new Point(24, 264);
            pnlClientes.Name = "pnlClientes";
            pnlClientes.Size = new Size(300, 186);
            pnlClientes.TabIndex = 3;
            // 
            // numTercera
            // 
            numTercera.Location = new Point(200, 150);
            numTercera.Name = "numTercera";
            numTercera.Size = new Size(80, 27);
            numTercera.TabIndex = 6;
            numTercera.ValueChanged += numTercera_ValueChanged;
            // 
            // lblTercera
            // 
            lblTercera.AutoSize = true;
            lblTercera.Location = new Point(20, 153);
            lblTercera.Name = "lblTercera";
            lblTercera.Size = new Size(172, 20);
            lblTercera.TabIndex = 5;
            lblTercera.Text = "Tercera edad (60 o mas):";
            // 
            // numMenores
            // 
            numMenores.Location = new Point(200, 60);
            numMenores.Name = "numMenores";
            numMenores.Size = new Size(80, 27);
            numMenores.TabIndex = 4;
            numMenores.ValueChanged += numMenores_ValueChanged;
            // 
            // lblMenores
            // 
            lblMenores.AutoSize = true;
            lblMenores.Location = new Point(20, 63);
            lblMenores.Name = "lblMenores";
            lblMenores.Size = new Size(154, 20);
            lblMenores.TabIndex = 3;
            lblMenores.Text = "Menor (menos de 18):";
            // 
            // numAdultos
            // 
            numAdultos.Location = new Point(200, 105);
            numAdultos.Name = "numAdultos";
            numAdultos.Size = new Size(80, 27);
            numAdultos.TabIndex = 2;
            numAdultos.ValueChanged += numAdultos_ValueChanged;
            // 
            // lblAdultos
            // 
            lblAdultos.AutoSize = true;
            lblAdultos.Location = new Point(20, 108);
            lblAdultos.Name = "lblAdultos";
            lblAdultos.Size = new Size(119, 20);
            lblAdultos.TabIndex = 1;
            lblAdultos.Text = "Adulto (18 a 59):";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(20, 16);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(117, 20);
            lblCantidad.TabIndex = 0;
            lblCantidad.Text = "Tipo de clientes:";
            // 
            // pnlAsientos
            // 
            pnlAsientos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlAsientos.BackColor = Color.White;
            pnlAsientos.Controls.Add(lblcuadroOcupado);
            pnlAsientos.Controls.Add(lblcuadroSeleccionado);
            pnlAsientos.Controls.Add(lblcuadroLibre);
            pnlAsientos.Controls.Add(lblOcupado);
            pnlAsientos.Controls.Add(lblSeleccionado);
            pnlAsientos.Controls.Add(lblLibre);
            pnlAsientos.Controls.Add(pnlMapa);
            pnlAsientos.Controls.Add(lblPantalla);
            pnlAsientos.Controls.Add(lblAsientos);
            pnlAsientos.Location = new Point(344, 80);
            pnlAsientos.Name = "pnlAsientos";
            pnlAsientos.Size = new Size(614, 370);
            pnlAsientos.TabIndex = 4;
            // 
            // lblcuadroOcupado
            // 
            lblcuadroOcupado.BackColor = Color.FromArgb(200, 201, 212);
            lblcuadroOcupado.BorderStyle = BorderStyle.FixedSingle;
            lblcuadroOcupado.Location = new Point(250, 334);
            lblcuadroOcupado.Name = "lblcuadroOcupado";
            lblcuadroOcupado.Size = new Size(16, 16);
            lblcuadroOcupado.TabIndex = 8;
            // 
            // lblcuadroSeleccionado
            // 
            lblcuadroSeleccionado.BackColor = Color.FromArgb(181, 40, 30);
            lblcuadroSeleccionado.BorderStyle = BorderStyle.FixedSingle;
            lblcuadroSeleccionado.Location = new Point(110, 334);
            lblcuadroSeleccionado.Name = "lblcuadroSeleccionado";
            lblcuadroSeleccionado.Size = new Size(16, 16);
            lblcuadroSeleccionado.TabIndex = 7;
            // 
            // lblcuadroLibre
            // 
            lblcuadroLibre.BackColor = Color.FromArgb(230, 242, 234);
            lblcuadroLibre.BorderStyle = BorderStyle.FixedSingle;
            lblcuadroLibre.Location = new Point(20, 334);
            lblcuadroLibre.Name = "lblcuadroLibre";
            lblcuadroLibre.Size = new Size(16, 16);
            lblcuadroLibre.TabIndex = 6;
            // 
            // lblOcupado
            // 
            lblOcupado.AutoSize = true;
            lblOcupado.ForeColor = Color.FromArgb(60, 60, 60);
            lblOcupado.Location = new Point(272, 331);
            lblOcupado.Name = "lblOcupado";
            lblOcupado.Size = new Size(70, 20);
            lblOcupado.TabIndex = 5;
            lblOcupado.Text = "Ocupado";
            // 
            // lblSeleccionado
            // 
            lblSeleccionado.AutoSize = true;
            lblSeleccionado.BackColor = Color.White;
            lblSeleccionado.ForeColor = Color.FromArgb(60, 60, 60);
            lblSeleccionado.Location = new Point(132, 332);
            lblSeleccionado.Name = "lblSeleccionado";
            lblSeleccionado.Size = new Size(98, 20);
            lblSeleccionado.TabIndex = 4;
            lblSeleccionado.Text = "Seleccionado";
            lblSeleccionado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLibre
            // 
            lblLibre.AutoSize = true;
            lblLibre.BackColor = Color.White;
            lblLibre.ForeColor = Color.FromArgb(60, 60, 60);
            lblLibre.Location = new Point(42, 331);
            lblLibre.Name = "lblLibre";
            lblLibre.Size = new Size(42, 20);
            lblLibre.TabIndex = 3;
            lblLibre.Text = "Libre";
            lblLibre.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlMapa
            // 
            pnlMapa.AutoScroll = true;
            pnlMapa.Location = new Point(20, 82);
            pnlMapa.Name = "pnlMapa";
            pnlMapa.Size = new Size(574, 238);
            pnlMapa.TabIndex = 2;
            // 
            // lblPantalla
            // 
            lblPantalla.BackColor = Color.FromArgb(222, 226, 236);
            lblPantalla.ForeColor = Color.FromArgb(100, 105, 130);
            lblPantalla.Location = new Point(20, 48);
            lblPantalla.Name = "lblPantalla";
            lblPantalla.Size = new Size(574, 24);
            lblPantalla.TabIndex = 1;
            lblPantalla.Text = "PANTALLA";
            lblPantalla.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAsientos
            // 
            lblAsientos.AutoSize = true;
            lblAsientos.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAsientos.Location = new Point(20, 16);
            lblAsientos.Name = "lblAsientos";
            lblAsientos.Size = new Size(90, 25);
            lblAsientos.TabIndex = 0;
            lblAsientos.Text = "Asientos:";
            // 
            // pnlResumen
            // 
            pnlResumen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlResumen.BackColor = Color.White;
            pnlResumen.Controls.Add(btnVender);
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblTotalTexto);
            pnlResumen.Controls.Add(lblResDescuento);
            pnlResumen.Controls.Add(lblResAsientos);
            pnlResumen.Controls.Add(lblResFuncion);
            pnlResumen.Location = new Point(24, 462);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(952, 80);
            pnlResumen.TabIndex = 5;
            // 
            // btnVender
            // 
            btnVender.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnVender.BackColor = Color.FromArgb(181, 40, 30);
            btnVender.FlatAppearance.BorderSize = 0;
            btnVender.FlatStyle = FlatStyle.Flat;
            btnVender.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVender.ForeColor = Color.White;
            btnVender.Location = new Point(760, 18);
            btnVender.Name = "btnVender";
            btnVender.Size = new Size(150, 44);
            btnVender.TabIndex = 5;
            btnVender.Text = "Vender boletos";
            btnVender.UseVisualStyleBackColor = false;
            btnVender.Click += btnVender_Click;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotal.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ImageAlign = ContentAlignment.MiddleRight;
            lblTotal.Location = new Point(540, 28);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(200, 40);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "RD$0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalTexto
            // 
            lblTotalTexto.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotalTexto.Location = new Point(540, 8);
            lblTotalTexto.Name = "lblTotalTexto";
            lblTotalTexto.Size = new Size(200, 20);
            lblTotalTexto.TabIndex = 3;
            lblTotalTexto.Text = "Total";
            lblTotalTexto.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblResDescuento
            // 
            lblResDescuento.AutoSize = true;
            lblResDescuento.Location = new Point(20, 50);
            lblResDescuento.Name = "lblResDescuento";
            lblResDescuento.Size = new Size(140, 20);
            lblResDescuento.TabIndex = 2;
            lblResDescuento.Text = "Descuento: ninguno";
            // 
            // lblResAsientos
            // 
            lblResAsientos.AutoSize = true;
            lblResAsientos.Location = new Point(20, 30);
            lblResAsientos.Name = "lblResAsientos";
            lblResAsientos.Size = new Size(68, 20);
            lblResAsientos.TabIndex = 1;
            lblResAsientos.Text = "Asientos:";
            // 
            // lblResFuncion
            // 
            lblResFuncion.AutoSize = true;
            lblResFuncion.Location = new Point(20, 10);
            lblResFuncion.Name = "lblResFuncion";
            lblResFuncion.Size = new Size(63, 20);
            lblResFuncion.TabIndex = 0;
            lblResFuncion.Text = "Funcion:";
            // 
            // frmVenta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 241, 245);
            ClientSize = new Size(982, 603);
            Controls.Add(pnlResumen);
            Controls.Add(pnlAsientos);
            Controls.Add(pnlClientes);
            Controls.Add(pnlFuncion);
            Controls.Add(btnVolver);
            Controls.Add(lblVenta);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmVenta";
            Text = "frmVenta";
            Load += frmVenta_Load;
            pnlFuncion.ResumeLayout(false);
            pnlFuncion.PerformLayout();
            pnlClientes.ResumeLayout(false);
            pnlClientes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTercera).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMenores).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos).EndInit();
            pnlAsientos.ResumeLayout(false);
            pnlAsientos.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblVenta;
        private Button btnVolver;
        private Panel pnlFuncion;
        private Label lblFuncion;
        private FlowLayoutPanel flpCartelera;
        private Panel pnlClientes;
        private Label lblAdultos;
        private Label lblCantidad;
        private NumericUpDown numAdultos;
        private NumericUpDown numTercera;
        private Label lblTercera;
        private NumericUpDown numMenores;
        private Label lblMenores;
        private Panel pnlAsientos;
        private Label lblPantalla;
        private Label lblAsientos;
        private Label lblSeleccionado;
        private Label lblLibre;
        private Panel pnlMapa;
        private Label lblOcupado;
        private Label lblcuadroOcupado;
        private Label lblcuadroSeleccionado;
        private Label lblcuadroLibre;
        private Panel pnlResumen;
        private Label lblTotalTexto;
        private Label lblResDescuento;
        private Label lblResAsientos;
        private Label lblResFuncion;
        private Label lblTotal;
        private Button btnVender;
    }
}