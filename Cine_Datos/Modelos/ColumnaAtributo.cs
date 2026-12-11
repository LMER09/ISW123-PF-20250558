using System;

namespace Cine_Centro_Comercial_Datos.Modelos
{
    // Requisito: atributo propio.
    // Marca una propiedad para que salga en el reporte
    public class ColumnaAtributo : Attribute
    {
        public string Titulo {  get; set; }

        public ColumnaAtributo(string titulo)
        {
            this.Titulo = titulo;
        }
    }
}
