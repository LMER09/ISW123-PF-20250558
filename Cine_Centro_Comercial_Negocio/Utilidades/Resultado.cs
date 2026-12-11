namespace Cine_Centro_Comercial_Negocio.Utilidades
{
    // Requisito: clase generica, T es el tipo del dato que se devuelve
    public class Resultado<T>
    {
        public bool EsExitoso { get; set; }
        public string Mensaje { get; set; }
        public T? Dato { get; set; }

        public Resultado(bool esExitoso, string mensaje, T? dato)
        {
            this.EsExitoso = esExitoso;
            this.Mensaje = mensaje;
            this.Dato = dato;
        }
    }
}