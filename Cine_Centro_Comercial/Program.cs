using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Presentacion;

namespace Cine_Centro_Comercial
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            frmLogin login = new frmLogin();
            Empleado? empleado = null;

            if (login.ShowDialog() == DialogResult.OK)
            {
                empleado = login.EmpleadoActual;
            }

            if (empleado != null)
            {
                Application.Run(new frmPrincipal(empleado));
            }
        }
    }
}