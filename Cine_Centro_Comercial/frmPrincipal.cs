using Cine_Centro_Comercial_Datos.Modelos;

namespace Cine_Centro_Comercial
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal(Empleado empleado)
        {
            InitializeComponent();

            lblBienvenido.Text = "Usuario: " + empleado.Usuario;
            lblRol.Text = "Rol: " + empleado.Rol;
            MarcarBoton(btnInicio);

            // El cajero solo puede vender y ver boletos
            if (empleado.Rol == RolEmpleado.Cajero)
            {
                btnPeliculas.Enabled = false;
                btnSalas.Enabled = false;
                btnFunciones.Enabled = false;
                btnEmpleados.Enabled = false;
            }
        }

        // Pinta de rojo el boton de la pantalla abierta
        private void MarcarBoton(Button activo)
        {
            foreach (Control c in pnlMenu.Controls)
            {
                if (c is Button boton)
                {
                    boton.BackColor = Color.FromArgb(27, 31, 59);
                }
            }
            activo.BackColor = Color.FromArgb(181, 40, 30);
        }

        // Muestra una pantalla dentro del panel de contenido
        private void AbrirPantalla(Form pantalla, Button boton)
        {
            MarcarBoton(boton);
            pnlContenido.Controls.Clear();
            pantalla.TopLevel = false;
            pantalla.FormBorderStyle = FormBorderStyle.None;
            pantalla.Dock = DockStyle.Fill;
            pnlContenido.Controls.Add(pantalla);
            pantalla.Show();
        }

        // Vuelve a mostrar el logo
        public void MostrarInicio()
        {
            MarcarBoton(btnInicio);
            pnlContenido.Controls.Clear();
            pnlContenido.Controls.Add(picInicio);
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            MostrarInicio();
        }

        private void btnPeliculas_Click(object sender, EventArgs e)
        {
            AbrirPantalla(new frmPeliculas(), btnPeliculas);
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSalas_Click(object sender, EventArgs e)
        {
            AbrirPantalla(new frmSalas(), btnSalas);
        }

        private void btnFunciones_Click(object sender, EventArgs e)
        {
            AbrirPantalla(new frmFunciones(), btnFunciones);
        }

        private void btnVenta_Click(object sender, EventArgs e)
        {
            AbrirPantalla(new frmVenta(), btnVenta);
        }

        private void btnBoletos_Click(object sender, EventArgs e)
        {
            AbrirPantalla(new frmBoletos(), btnBoletos);
        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            AbrirPantalla(new frmEmpleados(), btnEmpleados);
        }
    }
}