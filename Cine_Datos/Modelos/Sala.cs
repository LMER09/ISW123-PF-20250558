using System;

namespace Cine_Centro_Comercial_Datos.Modelos
{
    // Clase base abstracta: no existe una sala generica
    public abstract class Sala
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public TipoSala Tipo { get; set; }
        public int AsientosPorFila {  get; set; }
        private int _filas;

        public int Filas
        {
            get {  return _filas; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException("Filas", "Las filas deben ser mayor que cero.");
                }
                _filas = value;
            }
        }
        // Los constructores son protected: solo las hijas pueden usarlos
        protected Sala() { }

        protected Sala (int id, string nombre, TipoSala tipo, int filas, int asientosPorfilas)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.Tipo = tipo;
            this.Filas = filas;
            this.AsientosPorFila = asientosPorfilas;
        }

        // Cada sala hija lo escribe a su manera
        public abstract string Descripcion();

    }
}
