using Cine_Centro_Comercial_Datos.Modelos;

namespace Cine_Centro_Comercial_Negocio.Utilidades
{
    // Una funcion con los nombres, para mostrar en la tabla
    public class FuncionLista
    {
        public int Id { get; set; }
        public int PeliculaId { get; set; }
        public int SalaId { get; set; }
        public string Pelicula { get; set; } = string.Empty;
        public string Sala { get; set; } = string.Empty;
        public TipoSala TipoSala { get; set; }
        public DateTime FechaHora { get; set; }
    }
}
