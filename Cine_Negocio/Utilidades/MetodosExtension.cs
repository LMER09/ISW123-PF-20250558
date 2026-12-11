using System;
using System.Globalization;

namespace Cine_Centro_Comercial_Negocio.Utilidades
{
    public static class MetodosExtension
    {
        // Requisito: metodo de extension 1
        // Muestra un precio con formato de peso dominicano
        public static string MonedaDO(this decimal precio)
            => precio.ToString("C", new CultureInfo("es-DO"));

        // Requisito: metodo de extension 2
        // Revisa si el texto contiene lo buscado, sin importar mayusculas
        public static bool NoImportanMayusculas(this string texto, string buscado)
            => texto.Contains(buscado, StringComparison.OrdinalIgnoreCase);
    }
}
