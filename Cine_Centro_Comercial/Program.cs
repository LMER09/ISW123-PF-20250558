namespace Cine_Centro_Comercial
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            frmLogin login = new frmLogin();
            if (login.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Entraste correctamente");
            }
        }
    }
}