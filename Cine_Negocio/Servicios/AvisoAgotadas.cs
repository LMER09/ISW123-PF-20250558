using Cine_Centro_Comercial_Datos.Modelos;

namespace Cine_Centro_Comercial_Negocio.Servicios
{
    // Requisito: suscriptor 2 del evento. Guarda el ultimo aviso para mostrarlo en pantalla
    public class AvisoAgotadas
    {
        public string UltimoAviso { get; set; } = "";

        // Se suscribe al evento del servicio
        public void Suscribir(BoletoServicio servicio)
        {
            servicio.FuncionAgotada += Avisar;
        }

        // Se ejecuta cuando una funcion se agota
        private void Avisar(object? sender, Funcion funcion)
        {
            UltimoAviso = "Funcion agotada: la funcion " + funcion.Id + " ya no tiene asientos disponibles.";
        }
    }
}