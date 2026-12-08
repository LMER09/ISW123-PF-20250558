using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cine_Centro_Comercial_Datos.Utilidades
{
    // Atributo propio: marca una propiedad para que salga en el reporte
    public class ColumnaAtributo : Attribute
    {
        public string Titulo {  get; set; }

        public ColumnaAtributo(string titulo)
        {
            this.Titulo = titulo;
        }
    }
}
