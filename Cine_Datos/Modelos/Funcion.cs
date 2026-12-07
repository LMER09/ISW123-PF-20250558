using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cine_Centro_Comercial_Datos.Modelos
{
    // Una película proyectada en una sala a cierta hora
    public class Funcion
    {
        public int Id { get; set; }
        public int PeliculaId { get; set; }
        public int SalaId { get; set; }
        public DateTime FechaHora { get; set; }

        public Funcion() { }

        public Funcion(int peliculaId, int salaId, DateTime fechaHora)
        {
            this.PeliculaId = peliculaId;
            this.SalaId = salaId;
            this.FechaHora = fechaHora;
        }

    }
}
