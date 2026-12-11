using System;
using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Negocio.Servicios;

namespace Cine_Centro_Comercial
{
    public partial class frmFunciones : Form
    {
        private FuncionBLL funcionbll = new FuncionBLL();
        private PeliculaBLL peliculabll = new PeliculaBLL();
        private SalaBLL salabll = new SalaBLL();

        public frmFunciones()
        {
            InitializeComponent();
        }
        private void frmFunciones_Load(object sender, EventArgs e)
        {
            CargarCombos();
            CargarFunciones();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            ((frmPrincipal)ParentForm!).MostrarInicio();
        }

        // Llena las listas de peliculas y salas
        private void CargarCombos()
        {
            cboPelicula.DataSource = peliculabll.ObtenerTodos();
            cboPelicula.DisplayMember = "Titulo";
            cboPelicula.ValueMember = "Id";
            cboPelicula.SelectedIndex = -1;

            cboSala.DataSource = salabll.ObtenerTodos();
            cboSala.DisplayMember = "Nombre";
            cboSala.ValueMember = "Id";
            cboSala.SelectedIndex = -1;
        }

        // Llena la tabla con las funciones (filtra por lo escrito en el buscador)
        private void CargarFunciones()
        {
            dgvFunciones.DataSource = funcionbll.ObtenerLista(txtBuscar.Text);
            dgvFunciones.Columns["Id"].Visible = false;
            dgvFunciones.Columns["PeliculaId"].Visible = false;
            dgvFunciones.Columns["SalaId"].Visible = false;
        }

        // ---------- Guardar ----------
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cboPelicula.SelectedIndex == -1 || cboSala.SelectedIndex == -1)
            {
                MessageBox.Show("Elija la pelicula y la sala");
                return;
            }

            int peliculaId = int.Parse(cboPelicula.SelectedValue + "");
            int salaId = int.Parse(cboSala.SelectedValue + "");

            // Junta la fecha del calendario con la hora elegida
            DateTime fechaHora = dtpFecha.Value.Date + dtpHora.Value.TimeOfDay;

            Funcion funcion = new Funcion(peliculaId, salaId, fechaHora);
            string resultado = funcionbll.Registrar(funcion);
            MessageBox.Show(resultado);

            // Solo limpia si se guardo bien
            if (resultado.StartsWith("OK"))
            {
                cboPelicula.SelectedIndex = -1;
                cboSala.SelectedIndex = -1;
                dtpFecha.Value = DateTime.Now;
                dtpHora.Value = DateTime.Now;
                CargarFunciones();
            }
        }

        // ---------- Limpiar ----------
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cboPelicula.SelectedIndex = -1;
            cboSala.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Now;
            dtpHora.Value = DateTime.Now;
            btnGuardar.Enabled = true;
            txtBuscar.Clear();
        }

        // ---------- Buscar ----------
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarFunciones();
        }

        // Pasa los datos de la fila tocada al formulario
        private void dgvFunciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                cboPelicula.SelectedValue = int.Parse(dgvFunciones.CurrentRow.Cells["PeliculaId"].Value + "");
                cboSala.SelectedValue = int.Parse(dgvFunciones.CurrentRow.Cells["SalaId"].Value + "");

                DateTime fecha = DateTime.Parse(dgvFunciones.CurrentRow.Cells["FechaHora"].Value + "");
                dtpFecha.Value = fecha;
                dtpHora.Value = fecha;

                // Al editar no se puede guardar como nueva
                btnGuardar.Enabled = false;
            }
        }

        // ---------- Actualizar ----------
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvFunciones.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una funcion para editar.");
                return;
            }

            if (cboPelicula.SelectedIndex == -1 || cboSala.SelectedIndex == -1)
            {
                MessageBox.Show("Elija la pelicula y la sala");
                return;
            }

            DialogResult respuesta = MessageBox.Show("Esta seguro de editar esta funcion?", "Confirmar", MessageBoxButtons.YesNo);
            if (respuesta == DialogResult.Yes)
            {
                int id = int.Parse(dgvFunciones.CurrentRow.Cells["Id"].Value + "");
                int peliculaId = int.Parse(cboPelicula.SelectedValue + "");
                int salaId = int.Parse(cboSala.SelectedValue + "");
                DateTime fechaHora = dtpFecha.Value.Date + dtpHora.Value.TimeOfDay;

                Funcion funcion = new Funcion(peliculaId, salaId, fechaHora);
                funcion.Id = id;
                string resultado = funcionbll.Actualizar(funcion);
                MessageBox.Show(resultado);

                if (resultado.StartsWith("OK"))
                {
                    cboPelicula.SelectedIndex = -1;
                    cboSala.SelectedIndex = -1;
                    dtpFecha.Value = DateTime.Now;
                    dtpHora.Value = DateTime.Now;
                    btnGuardar.Enabled = true;
                    CargarFunciones();
                }
            }
        }

        // ---------- Eliminar ----------
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvFunciones.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una funcion.");
                return;
            }
            int id = int.Parse(dgvFunciones.CurrentRow.Cells["Id"].Value + "");

            DialogResult respuesta = MessageBox.Show("Esta seguro de eliminar esta funcion?", "Confirmar", MessageBoxButtons.YesNo);
            if (respuesta == DialogResult.Yes)
            {
                MessageBox.Show(funcionbll.Eliminar(id));
                btnGuardar.Enabled = true;
                cboPelicula.SelectedIndex = -1;
                cboSala.SelectedIndex = -1;
                dtpFecha.Value = DateTime.Now;
                dtpHora.Value = DateTime.Now;
                CargarFunciones();
            }
        }
    }
}