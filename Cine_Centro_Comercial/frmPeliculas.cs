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

        private void btnVolver_Click(object sender, EventArgs e)
        {
            ((frmPrincipal)ParentForm!).MostrarInicio();
        }

        // Llena la tabla con las peliculas de la base de datos
        private void CargarPeliculas()
        {
            dgvPeliculas.DataSource = peliculabll.ObtenerTodos();
        }

        // ---------- Guardar ----------
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            int duracion = (int)numDuracion.Value;
            Pelicula pelicula = new Pelicula(0, txtTitulo.Text, duracion, cboClasificacion.Text);
            string resultado = peliculabll.Registrar(pelicula);
            MessageBox.Show(resultado);

            // Solo limpia si se guardo bien
            if (resultado.StartsWith("OK"))
            {
                txtTitulo.Clear();
                numDuracion.Value = 90;
                cboClasificacion.SelectedIndex = -1;
                CargarPeliculas();
            }
        }

        // ---------- Limpiar ----------
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtTitulo.Clear();
            numDuracion.Value = 90;
            cboClasificacion.SelectedIndex = -1;
            btnGuardar.Enabled = true;
            txtBuscar.Clear();
        }

        // ---------- Buscar ----------
        // Requisito: busqueda sin importar mayusculas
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
        // ---------- Seleccionar fila ----------
        // Pasa los datos de la fila tocada al formulario
        private void dgvPeliculas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtTitulo.Text = dgvPeliculas.CurrentRow.Cells["Titulo"].Value + "";
                numDuracion.Value = int.Parse(dgvPeliculas.CurrentRow.Cells["DuracionMin"].Value + "");
                cboClasificacion.Text = dgvPeliculas.CurrentRow.Cells["Clasificacion"].Value + "";
                btnGuardar.Enabled = false;
            }
        }

        // ---------- Actualizar ----------
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvPeliculas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una pelicula para editar.");
                return;
            }

            DialogResult respuesta = MessageBox.Show("Esta seguro de editar esta pelicula?", "Confirmar", MessageBoxButtons.YesNo);
            if (respuesta == DialogResult.Yes)
            {
                int id = int.Parse(dgvPeliculas.CurrentRow.Cells["Id"].Value + "");
                int duracion = (int)numDuracion.Value;
                Pelicula pelicula = new Pelicula(id, txtTitulo.Text, duracion, cboClasificacion.Text);
                string resultado = peliculabll.Actualizar(pelicula);
                MessageBox.Show(resultado);

                if (resultado.StartsWith("OK"))
                {
                    txtTitulo.Clear();
                    numDuracion.Value = 90;
                    cboClasificacion.SelectedIndex = -1;
                    btnGuardar.Enabled = true;
                    CargarPeliculas();
                }
            }
        }

        // ---------- Eliminar ----------
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPeliculas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una pelicula.");
                return;
            }
            int id = int.Parse(dgvPeliculas.CurrentRow.Cells["Id"].Value + "");

            DialogResult respuesta = MessageBox.Show("Esta seguro de eliminar esta pelicula?", "Confirmar", MessageBoxButtons.YesNo);
            if (respuesta == DialogResult.Yes)
            {
                MessageBox.Show(peliculabll.Eliminar(id));
                btnGuardar.Enabled = true;
                txtTitulo.Clear();
                numDuracion.Value = 90;
                cboClasificacion.SelectedIndex = -1;
                CargarPeliculas();
            }
        }
    }
}