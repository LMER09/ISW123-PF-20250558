using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Negocio.Servicios;
using Cine_Centro_Comercial_Negocio.Utilidades;

namespace Cine_Centro_Comercial
{
    public partial class frmLogin : Form
    {
        private EmpleadoBLL bll = new EmpleadoBLL();

        public Empleado? EmpleadoActual;

        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            Resultado<Empleado> resultado = bll.IniciarSesion(txtUsuario.Text, txtClave.Text);

            if (resultado.EsExitoso)
            {
                EmpleadoActual = resultado.Dato;
                DialogResult = DialogResult.OK;
            }
            else
            {
                lblMensaje.Text = resultado.Mensaje;
            }
        }
    }
}