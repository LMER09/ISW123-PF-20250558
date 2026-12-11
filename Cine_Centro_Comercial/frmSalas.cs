using System;
using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Negocio.Servicios;

namespace Cine_Centro_Comercial
{
    public partial class frmSalas : Form
    {
        private SalaBLL salabll = new SalaBLL();

        public frmSalas()
        {
            InitializeComponent();
        }

        private void frmSalas_Load(object sender, EventArgs e)
        {
            CargarSalas();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            ((frmPrincipal)ParentForm!).MostrarInicio();
        }

        // Llena la tabla con las salas de la base de datos
        private void CargarSalas()
        {
            dgvSalas.DataSource = salabll.ObtenerTodos();
        }

        // Crea una sala segun el tipo elegido en el combo
        private Sala CrearSala(int id)
        {
            int filas = (int)numFilas.Value;
            int asientos = (int)numAsientos.Value;

            if (cboTipo.Text == "VIP")
            {
                return new SalaVIP(id, txtNombre.Text, filas, asientos);
            }
            else if (cboTipo.Text == "3D")
            {
                return new SalaNormal(id, txtNombre.Text, TipoSala.TresD, filas, asientos);
            }
            else
            {
                return new SalaNormal(id, txtNombre.Text, TipoSala.Normal, filas, asientos);
            }
        }

        // Deja el formulario como al inicio
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            cboTipo.SelectedIndex = -1;
            numFilas.Value = 1;
            numAsientos.Value = 1;
            btnGuardar.Enabled = true;
            numFilas.Enabled = true;
            numAsientos.Enabled = true;
        }

        // ---------- Guardar ----------
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboTipo.Text == "")
                {
                    MessageBox.Show("Elija el tipo de sala");
                    return;
                }

                Sala sala = CrearSala(0);

                string resultado = salabll.Registrar(sala);
                MessageBox.Show(resultado);

                // Solo limpia si se guardo bien
                if (resultado.StartsWith("OK"))
                {
                    LimpiarCampos();
                    CargarSalas();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ---------- Limpiar ----------
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // Pasa los datos de la fila tocada al formulario
        private void dgvSalas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvSalas.Rows[e.RowIndex];

                txtNombre.Text = fila.Cells["Nombre"].Value + "";
                numFilas.Value = int.Parse(fila.Cells["Filas"].Value + "");
                numAsientos.Value = int.Parse(fila.Cells["AsientosPorFila"].Value + "");

                // El enum se llama TresD pero en pantalla se muestra 3D
                string tipo = fila.Cells["Tipo"].Value + "";
                if (tipo == "TresD")
                {
                    cboTipo.Text = "3D";
                }
                else
                {
                    cboTipo.Text = tipo;
                }

                // Al editar no se puede guardar ni cambiar filas y asientos
                btnGuardar.Enabled = false;
                numFilas.Enabled = false;
                numAsientos.Enabled = false;
            }
        }

        // ---------- Actualizar ----------
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (cboTipo.Text == "")
            {
                MessageBox.Show("Elija el tipo de sala");
                return;
            }
            if (dgvSalas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una sala para editar.");
                return;
            }

            DialogResult respuesta = MessageBox.Show("Esta seguro de editar esta sala?", "Confirmar", MessageBoxButtons.YesNo);
            if (respuesta == DialogResult.Yes)
            {
                int id = int.Parse(dgvSalas.CurrentRow.Cells["Id"].Value + "");
                Sala sala = CrearSala(id);

                string resultado = salabll.Actualizar(sala);
                MessageBox.Show(resultado);

                if (resultado.StartsWith("OK"))
                {
                    LimpiarCampos();
                    CargarSalas();
                }
            }
        }

        // ---------- Eliminar ----------
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvSalas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una sala.");
                return;
            }
            int id = int.Parse(dgvSalas.CurrentRow.Cells["Id"].Value + "");

            DialogResult respuesta = MessageBox.Show("Esta seguro de eliminar esta sala?", "Confirmar", MessageBoxButtons.YesNo);
            if (respuesta == DialogResult.Yes)
            {
                MessageBox.Show(salabll.Eliminar(id));
                LimpiarCampos();
                CargarSalas();
            }
        }
    }
}