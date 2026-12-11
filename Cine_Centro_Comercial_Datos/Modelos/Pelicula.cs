using System;

namespace Cine_Centro_Comercial_Datos.Modelos
{
    // Record: guarda datos que no cambian despues de creados
    public record Pelicula(int Id, string Titulo, int DuracionMin, string Clasificacion);
}
