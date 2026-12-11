namespace Cine_Centro_Comercial
{
    partial class frmBoletos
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
            lblBoletos = new Label();
            btnVolver = new Button();
            pnlFiltros = new Panel();
            btnCancelar = new Button();
            btnExportar = new Button();
            pbExportar = new ProgressBar();
            cboFiltro = new ComboBox();
            lblFiltros = new Label();
            pnlLista = new Panel();
            btnAnular = new Button();
            dgvBoletos = new DataGridView();
            pnlFiltros.SuspendLayout();
            pnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBoletos).BeginInit();
            SuspendLayout();
            // 
            // lblBoletos
            // 
            lblBoletos.AutoSize = true;
            lblBoletos.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBoletos.Location = new Point(24, 20);
            lblBoletos.Name = "lblBoletos";
            lblBoletos.Size = new Size(294, 46);
            lblBoletos.TabIndex = 0;
            lblBoletos.Text = "Boletos vendidos";
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Location = new Point(818, 28);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(140, 36);
            btnVolver.TabIndex = 1;
            btnVolver.Text = "Volver al inicio";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // pnlFiltros
            // 
            pnlFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFiltros.BackColor = Color.White;
            pnlFiltros.Controls.Add(btnCancelar);
            pnlFiltros.Controls.Add(btnExportar);
            pnlFiltros.Controls.Add(pbExportar);
            pnlFiltros.Controls.Add(cboFiltro);
            pnlFiltros.Controls.Add(lblFiltros);
            pnlFiltros.Location = new Point(24, 80);
            pnlFiltros.Name = "pnlFiltros";
            pnlFiltros.Size = new Size(934, 80);
            pnlFiltros.TabIndex = 2;
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelar.BackColor = Color.FromArgb(27, 31, 59);
            btnCancelar.Enabled = false;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(735, 30);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(175, 38);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnExportar
            // 
            btnExportar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportar.BackColor = Color.FromArgb(181, 40, 30);
            btnExportar.FlatAppearance.BorderSize = 0;
            btnExportar.FlatStyle = FlatStyle.Flat;
            btnExportar.ForeColor = Color.White;
            btnExportar.Location = new Point(555, 30);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(170, 38);
            btnExportar.TabIndex = 3;
            btnExportar.Text = "Exportar reporte";
            btnExportar.UseVisualStyleBackColor = false;
            btnExportar.Click += btnExportar_Click;
            // 
            // pbExportar
            // 
            pbExportar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pbExportar.Location = new Point(250, 40);
            pbExportar.Name = "pbExportar";
            pbExportar.Size = new Size(280, 22);
            pbExportar.TabIndex = 2;
            // 
            // cboFiltro
            // 
            cboFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltro.FormattingEnabled = true;
            cboFiltro.Items.AddRange(new object[] { "Todos", "Menores", "Adulto", "Tercera edad" });
            cboFiltro.Location = new Point(20, 36);
            cboFiltro.Name = "cboFiltro";
            cboFiltro.Size = new Size(200, 28);
            cboFiltro.TabIndex = 1;
            cboFiltro.SelectedIndexChanged += cboFiltro_SelectedIndexChanged;
            // 
            // lblFiltros
            // 
            lblFiltros.AutoSize = true;
            lblFiltros.Location = new Point(20, 12);
            lblFiltros.Name = "lblFiltros";
            lblFiltros.Size = new Size(117, 20);
            lblFiltros.TabIndex = 0;
            lblFiltros.Text = "Tipo de clientes:";
            // 
            // pnlLista
            // 
            pnlLista.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLista.BackColor = Color.White;
            pnlLista.Controls.Add(btnAnular);
            pnlLista.Controls.Add(dgvBoletos);
            pnlLista.Location = new Point(24, 174);
            pnlLista.Name = "pnlLista";
            pnlLista.Size = new Size(934, 366);
            pnlLista.TabIndex = 3;
            // 
            // btnAnular
            // 
            btnAnular.FlatStyle = FlatStyle.Flat;
            btnAnular.Location = new Point(16, 316);
            btnAnular.Name = "btnAnular";
            btnAnular.Size = new Size(902, 36);
            btnAnular.TabIndex = 1;
            btnAnular.Text = "Anular boleto seleccionado";
            btnAnular.UseVisualStyleBackColor = true;
            btnAnular.Click += btnAnular_Click;
            // 
            // dgvBoletos
            // 
            dgvBoletos.AllowUserToAddRows = false;
            dgvBoletos.AllowUserToDeleteRows = false;
            dgvBoletos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvBoletos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBoletos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBoletos.Location = new Point(16, 16);
            dgvBoletos.MultiSelect = false;
            dgvBoletos.Name = "dgvBoletos";
            dgvBoletos.ReadOnly = true;
            dgvBoletos.RowHeadersVisible = false;
            dgvBoletos.RowHeadersWidth = 51;
            dgvBoletos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBoletos.Size = new Size(902, 290);
            dgvBoletos.TabIndex = 0;
            // 
            // frmBoletos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 241, 245);
            ClientSize = new Size(964, 556);
            Controls.Add(pnlLista);
            Controls.Add(pnlFiltros);
            Controls.Add(btnVolver);
            Controls.Add(lblBoletos);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmBoletos";
            Text = "frmBoletos";
            Load += frmBoletos_Load;
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            pnlLista.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBoletos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBoletos;
        private Button btnVolver;
        private Panel pnlFiltros;
        private Label lblFiltros;
        private Button btnExportar;
        private ProgressBar pbExportar;
        private ComboBox cboFiltro;
        private Button btnCancelar;
        private Panel pnlLista;
        private Button btnAnular;
        private DataGridView dgvBoletos;
    }
}