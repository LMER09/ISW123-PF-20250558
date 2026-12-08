using System.Collections;
using System.Collections.Generic;
using Cine_Centro_Comercial_Datos.Modelos;

namespace Cine_Centro_Comercial_Datos.Utilidades
{
    // Coleccion de funciones; IEnumerable permite recorrerla con foreach
    public class Cartelera : IEnumerable<Funcion>
    {
        private List<Funcion> funciones = new List<Funcion>();

        // Agrega una funcion a la cartelera
        public void Agregar(Funcion funcion) => funciones.Add(funcion);
        

        // Permite recorrer las funciones con foreach
        public IEnumerator<Funcion> GetEnumerator() => funciones.GetEnumerator();

        // Version sin tipo que exige IEnumerable; solo llama a la de arriba
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
