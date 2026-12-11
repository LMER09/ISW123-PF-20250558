using System;
using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Negocio.Servicios;
using Cine_Centro_Comercial_Negocio.Utilidades;

namespace Cine_Centro_Comercial
{
    public partial class frmVenta : Form
    {
        private FuncionBLL funcionbll = new FuncionBLL();
        private FuncionLista? funcionElegida = null;
        private AsientoBLL asientobll = new AsientoBLL();
        private List<Asiento> asientosElegidos = new List<Asiento>();
        private BoletoServicio boletoservicio = new BoletoServicio();
        private PeliculaBLL peliculabll = new PeliculaBLL();
        private HistorialAgotadas historial = new HistorialAgotadas();
        private AvisoAgotadas aviso = new AvisoAgotadas();

        public frmVenta()
        {
            InitializeComponent();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            ((frmPrincipal)ParentForm!).MostrarInicio();
        }

        private void frmVenta_Load(object sender, EventArgs e)
        {
            historial.Suscribir(boletoservicio);
            aviso.Suscribir(boletoservicio);
            CargarCartelera();
        }

        // ---------- Cartelera ----------
        // Crea una tarjeta por cada funcion disponible
        private void CargarCartelera()
        {
            flpCartelera.Controls.Clear();

            foreach (FuncionLista f in funcionbll.ObtenerDisponibles())
            {
                Button tarjeta = new Button();
                tarjeta.Width = 250;
                tarjeta.Height = 52;
                tarjeta.Text = f.Pelicula + "\n" + f.FechaHora.ToString("dd/MM hh:mm tt") + " - " + f.Sala;
                tarjeta.TextAlign = ContentAlignment.MiddleLeft;
                tarjeta.FlatStyle = FlatStyle.Flat;
                tarjeta.FlatAppearance.BorderColor = Color.FromArgb(220, 222, 230);
                tarjeta.BackColor = Color.White;
                tarjeta.Tag = f;
                tarjeta.Click += Tarjeta_Click;
                flpCartelera.Controls.Add(tarjeta);
            }
        }

        // Al tocar una tarjeta se elige esa funcion
        private void Tarjeta_Click(object? sender, EventArgs e)
        {
            Button tarjeta = (Button)sender!;
            funcionElegida = (FuncionLista)tarjeta.Tag!;

            foreach (Button b in flpCartelera.Controls)
            {
                b.BackColor = Color.White;
            }
            tarjeta.BackColor = Color.FromArgb(253, 236, 234);

            asientosElegidos.Clear();
            lblAsientos.Text = "Asientos - " + funcionElegida.Sala;
            CargarAsientos();
            ActualizarResumen();
        }

        // ---------- Asientos ----------
        // Dibuja un boton por cada asiento de la sala
        private void CargarAsientos()
        {
            if (funcionElegida == null)
            {
                return;
            }

            pnlMapa.Controls.Clear();

            List<Asiento> asientos = asientobll.ObtenerMapa(funcionElegida.Id, funcionElegida.SalaId);

            foreach (Asiento a in asientos)
            {
                Button boton = new Button();
                boton.Width = 56;
                boton.Height = 32;
                boton.Left = (a.Numero - 1) * 62;
                boton.Top = (a.Fila - 'A') * 38;
                boton.Text = a.ToString();
                boton.FlatStyle = FlatStyle.Flat;
                boton.Tag = a;

                if (a.Estado == EstadoAsiento.Vendido)
                {
                    boton.BackColor = Color.FromArgb(200, 201, 212);
                    boton.Enabled = false;
                }
                else
                {
                    boton.BackColor = Color.FromArgb(230, 242, 234);
                    boton.Click += Asiento_Click;
                }

                pnlMapa.Controls.Add(boton);
            }
        }

        // Al tocar un asiento libre se elige o se quita
        private void Asiento_Click(object? sender, EventArgs e)
        {
            Button boton = (Button)sender!;
            Asiento a = (Asiento)boton.Tag!;

            if (asientosElegidos.Contains(a))
            {
                asientosElegidos.Remove(a);
                boton.BackColor = Color.FromArgb(230, 242, 234);
                boton.ForeColor = Color.Black;
            }
            else
            {
                asientosElegidos.Add(a);
                boton.BackColor = Color.FromArgb(181, 40, 30);
                boton.ForeColor = Color.White;
            }
            ActualizarResumen();
        }

        // ---------- Clientes y resumen ----------
        // Arma la lista de clientes segun las cantidades elegidas
        private List<TipoCliente> ObtenerClientes()
        {
            List<TipoCliente> clientes = new List<TipoCliente>();

            for (int i = 0; i < (int)numMenores.Value; i++)
            {
                clientes.Add(TipoCliente.Menores);
            }
            for (int i = 0; i < (int)numAdultos.Value; i++)
            {
                clientes.Add(TipoCliente.Adulto);
            }
            for (int i = 0; i < (int)numTercera.Value; i++)
            {
                clientes.Add(TipoCliente.TerceraEdad);
            }

            return clientes;
        }

        // Actualiza los textos del resumen y el total
        private void ActualizarResumen()
        {
            if (funcionElegida == null)
            {
                return;
            }

            lblResFuncion.Text = "Funcion: " + funcionElegida.Pelicula + " - " + funcionElegida.FechaHora.ToString("dd/MM hh:mm tt") + " - " + funcionElegida.Sala;

            string nombres = "";
            foreach (Asiento a in asientosElegidos)
            {
                nombres += a.ToString() + " ";
            }
            lblResAsientos.Text = "Asientos: " + nombres;

            List<TipoCliente> clientes = ObtenerClientes();
            decimal total = boletoservicio.CalcularTotal(funcionElegida.TipoSala, funcionElegida.FechaHora, clientes);
            decimal descuento = boletoservicio.CalcularDescuento(funcionElegida.TipoSala, funcionElegida.FechaHora, clientes);

            lblTotal.Text = "RD$" + total.ToString("N2");

            if (descuento > 0)
            {
                lblResDescuento.Text = "Descuento: RD$" + descuento.ToString("N2");
            }
            else
            {
                lblResDescuento.Text = "Descuento: ninguno";
            }
        }

        private void numMenores_ValueChanged(object sender, EventArgs e)
        {
            ActualizarResumen();
        }

        private void numAdultos_ValueChanged(object sender, EventArgs e)
        {
            ActualizarResumen();
        }

        private void numTercera_ValueChanged(object sender, EventArgs e)
        {
            ActualizarResumen();
        }

        // ---------- Venta ----------
        private void btnVender_Click(object sender, EventArgs e)
        {
            if (funcionElegida == null)
            {
                MessageBox.Show("Elija una funcion.");
                return;
            }

            if (asientosElegidos.Count == 0)
            {
                MessageBox.Show("Elija al menos un asiento.");
                return;
            }

            List<TipoCliente> clientes = ObtenerClientes();
            if (clientes.Count != asientosElegidos.Count)
            {
                MessageBox.Show("Hay " + asientosElegidos.Count + " asientos elegidos y " + clientes.Count + " boletos en los tipos de cliente. Deben ser iguales.");
                return;
            }

            Funcion funcion = new Funcion(funcionElegida.PeliculaId, funcionElegida.SalaId, funcionElegida.FechaHora);
            funcion.Id = funcionElegida.Id;

            Pelicula? pelicula = null;
            foreach (Pelicula p in peliculabll.ObtenerTodos())
            {
                if (p.Id == funcionElegida.PeliculaId)
                {
                    pelicula = p;
                }
            }
            if (pelicula == null)
            {
                MessageBox.Show("No se encontro la pelicula.");
                return;
            }

            List<int> asientosIds = new List<int>();
            foreach (Asiento a in asientosElegidos)
            {
                asientosIds.Add(a.Id);
            }

            try
            {
                List<Boleto> boletos = boletoservicio.VenderBoletos(funcion, pelicula, funcionElegida.TipoSala, asientosIds, clientes);

                decimal total = 0;
                foreach (Boleto b in boletos)
                {
                    total += b.Precio;
                }
                MessageBox.Show("Venta realizada: " + boletos.Count + " boletos. Total: RD$" + total.ToString("N2"));

                if (aviso.UltimoAviso != "")
                {
                    MessageBox.Show(aviso.UltimoAviso);
                    aviso.UltimoAviso = "";
                }

                asientosElegidos.Clear();
                numMenores.Value = 0;
                numAdultos.Value = 0;
                numTercera.Value = 0;
                CargarAsientos();
                ActualizarResumen();
            }
            // Requisito: catch especifico de la excepcion propia
            catch (AsientoOcupadoException ex)
            {
                MessageBox.Show(ex.Message);
                asientosElegidos.Clear();
                CargarAsientos();
                ActualizarResumen();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}