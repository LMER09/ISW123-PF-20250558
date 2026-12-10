using System;
using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Negocio.Servicios;
using Cine_Centro_Comercial_Negocio.Utilidades;

namespace Cine_Centro_Comercial
{
    public partial class frmPeliculas : Form
    {
        private PeliculaBLL peliculabll = new PeliculaBLL();
        public frmPeliculas()
        {
            InitializeComponent();
        }

        private void frmPeliculas_Load(object sender, EventArgs e)
        {
            CargarPeliculas();
        }
        // Llena la tabla con las peliculas de la base de datos
        private void CargarPeliculas()
        {
            dgvPeliculas.DataSource = peliculabll.ObtenerTodos();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            ((frmPrincipal)ParentForm).MostrarInicio();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                int duracion = int.Parse(txtDuracion.Text);
                Pelicula pelicula = new Pelicula(0, txtTitulo.Text, duracion, cboClasificacion.Text);
                string resultado = peliculabll.Registrar(pelicula);
                MessageBox.Show(resultado);
                CargarPeliculas();
            }

            catch (FormatException)
            {
                MessageBox.Show("La duracion debe ser un numero");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtTitulo.Clear();
            txtDuracion.Clear();
            cboClasificacion.SelectedIndex = -1;
            txtBuscar.Clear();

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPeliculas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una pelicula.");
                return;
            }
            int id = int.Parse(dgvPeliculas.CurrentRow.Cells["Id"].Value.ToString());

            DialogResult respuesta = MessageBox.Show("Esta seguro de eliminar esta pelicula?", "Confirmar", MessageBoxButtons.YesNo);
            if (respuesta == DialogResult.Yes)
            {
                MessageBox.Show(peliculabll.Eliminar(id));
                CargarPeliculas();
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            List<Pelicula> filtradas = new List<Pelicula>();

            foreach (Pelicula p in peliculabll.ObtenerTodos())
            {
                if (p.Titulo.NoImportanMayusculas(txtBuscar.Text))
                {
                    filtradas.Add(p);
                }
            }

            dgvPeliculas.DataSource = filtradas;
        }
    }
}
