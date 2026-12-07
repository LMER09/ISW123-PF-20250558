using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cine_Centro_Comercial_Datos.Modelos
{
    public class Asiento
    {
        public int Id { get; set; }
        public int SalaId {  get; set; }
        public char Fila {  get; set; }
        public EstadoAsiento Estado { get; set; }
        private int _numero;

        public int Numero
        {
            get { return _numero; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException("Numero", "El numero debe ser mayor que cero");
                }
                _numero = value;
            }
        }
        //Constructor vacio: el asiento empieza libre
        public Asiento()
        {
            Estado = EstadoAsiento.Libre;
        }
        public Asiento(int id, int salaId, char fila, int numero, EstadoAsiento estadoAsiento)
        {
            this.Id = id;
            this.SalaId = salaId;
            this.Fila = fila;
            this.Numero = numero;
            this.Estado = estadoAsiento;
        }

        // Muestra el asiento como texto, por ejemplo A1
        public override string ToString()
        {
            return Fila.ToString() + Numero.ToString();
        }
    }
}
