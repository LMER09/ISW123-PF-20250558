using System;
using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Negocio.Servicios;
using Cine_Centro_Comercial_Negocio.Utilidades;

namespace Cine_Centro_Comercial
{
    public partial class frmBoletos : Form
    {
        private BoletoBLL boletobll = new BoletoBLL();
        private ReporteBoletos reporte = new ReporteBoletos();
        private List<Boleto> boletosMostrados = new List<Boleto>();
        private CancellationTokenSource? cancelar = null;

        public frmBoletos()
        {
            InitializeComponent();
        }
        private void frmBoletos_Load(object sender, EventArgs e)
        {
            cboFiltro.SelectedIndex = 0;
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            ((frmPrincipal)ParentForm!).MostrarInicio();
        }

        // ---------- Filtro y tabla ----------
        private void cboFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarBoletos();
        }

        // Muestra los boletos segun el filtro elegido
        private void CargarBoletos()
        {
            List<Boleto> todos = boletobll.ObtenerTodos();
            List<Boleto> filtrados = todos;

            if (cboFiltro.Text != "Todos")
            {
                // Convierte el texto del combo al tipo de cliente
                TipoCliente tipo = TipoCliente.Adulto;
                if (cboFiltro.Text == "Menores")
                {
                    tipo = TipoCliente.Menores;
                }
                else if (cboFiltro.Text == "Tercera edad")
                {
                    tipo = TipoCliente.TerceraEdad;
                }

                // Requisito: lambda para filtrar
                filtrados = reporte.Filtrar(todos, b => b.TipoCliente == tipo);
            }

            // Ordena por fecha usando IComparable de Boleto
            filtrados.Sort();
            boletosMostrados = filtrados;

            dgvBoletos.DataSource = boletobll.ObtenerLista(filtrados);
            dgvBoletos.Columns["Id"].Visible = false;
            dgvBoletos.Columns["Precio"].DefaultCellStyle.Format = "N2";
            dgvBoletos.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy hh:mm tt";
        }

        // ---------- Anular ----------
        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (dgvBoletos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un boleto.");
                return;
            }
            int id = int.Parse(dgvBoletos.CurrentRow.Cells["Id"].Value + "");

            DialogResult respuesta = MessageBox.Show("Esta seguro de anular este boleto?", "Confirmar", MessageBoxButtons.YesNo);
            if (respuesta == DialogResult.Yes)
            {
                MessageBox.Show(boletobll.Eliminar(id));
                CargarBoletos();
            }
        }

        // ---------- Exportar reporte ----------
        // Requisito: async/await con progreso y cancelacion
        private async void btnExportar_Click(object sender, EventArgs e)
        {
            if (boletosMostrados.Count == 0)
            {
                MessageBox.Show("No hay boletos para exportar.");
                return;
            }

            // Pide donde guardar el archivo
            SaveFileDialog guardar = new SaveFileDialog();
            guardar.Filter = "Archivo de texto (*.txt)|*.txt";
            guardar.FileName = "ReporteBoletos.txt";
            if (guardar.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            cancelar = new CancellationTokenSource();
            Progress<int> progreso = new Progress<int>(valor => pbExportar.Value = valor);

            btnExportar.Enabled = false;
            btnCancelar.Enabled = true;
            pbExportar.Value = 0;

            try
            {
                await reporte.ExportarAsync(boletosMostrados, guardar.FileName, progreso, cancelar.Token);
                MessageBox.Show("Reporte guardado.");
            }
            catch (OperationCanceledException)
            {
                // Si cancela, borra el archivo a medias
                MessageBox.Show("Exportacion cancelada.");
                if (File.Exists(guardar.FileName))
                {
                    File.Delete(guardar.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            btnExportar.Enabled = true;
            btnCancelar.Enabled = false;
        }
        // Cancela la exportacion en curso
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (cancelar != null)
            {
                cancelar.Cancel();
            }
        }
    }
}