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
        // Llena la tabla con las salas de la base de datos
        private void CargarSalas()
        {
            dgvSalas.DataSource = salabll.ObtenerTodos();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            ((frmPrincipal)ParentForm).MostrarInicio();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (cboTipo.Text == "")
                {
                    MessageBox.Show("Elija el tipo de sala");
                    return;
                }

                int filas = (int)numFilas.Value;
                int asientos = (int)numAsientos.Value;
                Sala sala;

                if (cboTipo.Text == "VIP")
                {
                    sala = new SalaVIP(0, txtNombre.Text, filas, asientos);
                }
                else if (cboTipo.Text == "3D")
                {
                    sala = new SalaNormal(0, txtNombre.Text, TipoSala.TresD, filas, asientos);
                }
                else
                {
                    sala = new SalaNormal(0, txtNombre.Text, TipoSala.Normal, filas, asientos);
                }

                string resultado = salabll.Registrar(sala);
                MessageBox.Show(resultado);

                if (resultado.StartsWith("OK"))
                {
                    txtNombre.Clear();
                    cboTipo.SelectedIndex = -1;
                    numFilas.Value = 1;
                    numAsientos.Value = 1;
                    CargarSalas();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            cboTipo.SelectedIndex = -1;
            numFilas.Value = 1;
            numAsientos.Value = 1;
            btnGuardar.Enabled = true;
            numFilas.Enabled = true;
            numAsientos.Enabled = true;
        }

        private void dgvSalas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtNombre.Text = dgvSalas.CurrentRow.Cells["Nombre"].Value.ToString();
                numFilas.Value = int.Parse(dgvSalas.CurrentRow.Cells["Filas"].Value.ToString());
                numAsientos.Value = int.Parse(dgvSalas.CurrentRow.Cells["AsientosPorFila"].Value.ToString());

                string tipo = dgvSalas.CurrentRow.Cells["Tipo"].Value.ToString();
                if (tipo == "TresD")
                {
                    cboTipo.Text = "3D";
                }
                else
                {
                    cboTipo.Text = tipo;
                }

                btnGuardar.Enabled = false;
                numFilas.Enabled = false;
                numAsientos.Enabled = false;
            }

        }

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
                int id = int.Parse(dgvSalas.CurrentRow.Cells["Id"].Value.ToString());
                int filas = (int)numFilas.Value;
                int asientos = (int)numAsientos.Value;
                Sala sala;

                if (cboTipo.Text == "VIP")
                {
                    sala = new SalaVIP(id, txtNombre.Text, filas, asientos);
                }
                else if (cboTipo.Text == "3D")
                {
                    sala = new SalaNormal(id, txtNombre.Text, TipoSala.TresD, filas, asientos);
                }
                else
                {
                    sala = new SalaNormal(id, txtNombre.Text, TipoSala.Normal, filas, asientos);
                }

                string resultado = salabll.Actualizar(sala);
                MessageBox.Show(resultado);

                if (resultado.StartsWith("OK"))
                {
                    txtNombre.Clear();
                    cboTipo.SelectedIndex = -1;
                    numFilas.Value = 1;
                    numAsientos.Value = 1;
                    btnGuardar.Enabled = true;
                    numFilas.Enabled = true;
                    numAsientos.Enabled = true;
                    CargarSalas();
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvSalas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una sala.");
                return;
            }
            int id = int.Parse(dgvSalas.CurrentRow.Cells["Id"].Value.ToString());

            DialogResult respuesta = MessageBox.Show("Esta seguro de eliminar esta sala?", "Confirmar", MessageBoxButtons.YesNo);
            if (respuesta == DialogResult.Yes)
            {
                MessageBox.Show(salabll.Eliminar(id));
                btnGuardar.Enabled = true;
                numFilas.Enabled = true;
                numAsientos.Enabled = true;
                txtNombre.Clear();
                cboTipo.SelectedIndex = -1;
                numFilas.Value = 1;
                numAsientos.Value = 1;
                CargarSalas();
            }
        }
    }
}
