namespace Cine_Centro_Comercial_Negocio.Utilidades
{
    // Un boleto con los nombres, para mostrar en la tabla
    public class BoletoLista
    {
        public int Id { get; set; }
        public string Pelicula { get; set; } = string.Empty;
        public string Sala { get; set; } = string.Empty;
        public string Asiento { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public DateTime Fecha { get; set; }
    }
}