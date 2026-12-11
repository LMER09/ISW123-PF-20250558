using System;
using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Negocio.Servicios;

namespace Cine_Centro_Comercial
{
    public partial class frmEmpleados : Form
    {
        private EmpleadoBLL empleadobll = new EmpleadoBLL();

        public frmEmpleados()
        {
            InitializeComponent();
        }
        private void frmEmpleados_Load(object sender, EventArgs e)
        {
            CargarEmpleados();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            ((frmPrincipal)ParentForm!).MostrarInicio();
        }

        // Llena la tabla con los empleados (oculta Id y Clave)
        private void CargarEmpleados()
        {
            dgvEmpleados.DataSource = empleadobll.ObtenerTodos();
            dgvEmpleados.Columns["Id"].Visible = false;
            dgvEmpleados.Columns["Clave"].Visible = false;
        }

        // ---------- Guardar ----------
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cboRol.Text == "")
            {
                MessageBox.Show("Elija el rol");
                return;
            }

            // Convierte el texto del combo al rol
            RolEmpleado rol = RolEmpleado.Cajero;
            if (cboRol.Text == "Administrador")
            {
                rol = RolEmpleado.Administrador;
            }

            Empleado empleado = new Empleado(0, txtNombre.Text, txtUsuario.Text, txtClave.Text, rol);
            string resultado = empleadobll.Registrar(empleado);
            MessageBox.Show(resultado);

            // Solo limpia si se guardo bien
            if (resultado.StartsWith("OK"))
            {
                txtNombre.Clear();
                txtUsuario.Clear();
                txtClave.Clear();
                cboRol.SelectedIndex = -1;
                CargarEmpleados();
            }
        }

        // ---------- Limpiar ----------
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtUsuario.Clear();
            txtClave.Clear();
            cboRol.SelectedIndex = -1;
            btnGuardar.Enabled = true;
        }

        // Pasa los datos de la fila tocada al formulario
        private void dgvEmpleados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtNombre.Text = dgvEmpleados.CurrentRow.Cells["Nombre"].Value + "";
                txtUsuario.Text = dgvEmpleados.CurrentRow.Cells["Usuario"].Value + "";
                txtClave.Text = dgvEmpleados.CurrentRow.Cells["Clave"].Value + "";
                cboRol.Text = dgvEmpleados.CurrentRow.Cells["Rol"].Value + "";

                // Al editar no se puede guardar como nuevo
                btnGuardar.Enabled = false;
            }
        }

        // ---------- Actualizar ----------
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un empleado para editar.");
                return;
            }

            if (cboRol.Text == "")
            {
                MessageBox.Show("Elija el rol");
                return;
            }

            DialogResult respuesta = MessageBox.Show("Esta seguro de editar este empleado?", "Confirmar", MessageBoxButtons.YesNo);
            if (respuesta == DialogResult.Yes)
            {
                int id = int.Parse(dgvEmpleados.CurrentRow.Cells["Id"].Value + "");

                RolEmpleado rol = RolEmpleado.Cajero;
                if (cboRol.Text == "Administrador")
                {
                    rol = RolEmpleado.Administrador;
                }

                Empleado empleado = new Empleado(id, txtNombre.Text, txtUsuario.Text, txtClave.Text, rol);
                string resultado = empleadobll.Actualizar(empleado);
                MessageBox.Show(resultado);

                if (resultado.StartsWith("OK"))
                {
                    txtNombre.Clear();
                    txtUsuario.Clear();
                    txtClave.Clear();
                    cboRol.SelectedIndex = -1;
                    btnGuardar.Enabled = true;
                    CargarEmpleados();
                }
            }
        }

        // ---------- Eliminar ----------
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un empleado.");
                return;
            }
            int id = int.Parse(dgvEmpleados.CurrentRow.Cells["Id"].Value + "");

            DialogResult respuesta = MessageBox.Show("Esta seguro de eliminar este empleado?", "Confirmar", MessageBoxButtons.YesNo);
            if (respuesta == DialogResult.Yes)
            {
                MessageBox.Show(empleadobll.Eliminar(id));
                btnGuardar.Enabled = true;
                txtNombre.Clear();
                txtUsuario.Clear();
                txtClave.Clear();
                cboRol.SelectedIndex = -1;
                CargarEmpleados();
            }
        }
    }
}