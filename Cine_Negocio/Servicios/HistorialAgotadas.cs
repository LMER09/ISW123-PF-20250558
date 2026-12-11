using Cine_Centro_Comercial_Datos.Modelos;

namespace Cine_Centro_Comercial_Negocio.Servicios
{
    // Requisito: suscriptor 1 del evento. Guarda un historial de las funciones agotadas
    public class HistorialAgotadas
    {
        public List<string> Registros { get; set; } = new List<string>();

        // Se suscribe al evento del servicio
        public void Suscribir(BoletoServicio servicio)
        {
            servicio.FuncionAgotada += Registrar;
        }

        // Se ejecuta cuando una funcion se agota
        private void Registrar(object? sender, Funcion funcion)
        {
            Registros.Add(DateTime.Now.ToString("g") + " - Funcion " + funcion.Id + " agotada (" + funcion.FechaHora.ToString("g") + ")");
        }
    }
}