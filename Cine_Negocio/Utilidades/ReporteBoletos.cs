using System.Collections.Generic;
using System.Reflection;
using Cine_Centro_Comercial_Datos.Modelos;

namespace Cine_Centro_Comercial_Negocio.Utilidades
{
    // Arma el reporte de boletos leyendo los atributos con reflection
    public class ReporteBoletos
    {
        // Busca las propiedades de Boleto que tienen [ColumnaAtributo]
        public List<PropertyInfo> ObtenerColumnas()
        {
            // Lista donde se guardan las propiedades que van al reporte
            List<PropertyInfo> columnas = new List<PropertyInfo>();

            // Pide todas las propiedades de la clase Boleto
            PropertyInfo[] propiedades = typeof(Boleto).GetProperties();

            // Revisa las propiedades una por una
            foreach (PropertyInfo propiedad in propiedades)
            {
                // Busca el atributo en la propiedad; si no lo tiene, queda null
                ColumnaAtributo? atributo = propiedad.GetCustomAttribute<ColumnaAtributo>();

                // Solo se agregan las que tienen el atributo
                if (atributo != null)
                {
                    columnas.Add(propiedad);
                }
            }

            return columnas;
        }

        // Devuelve el titulo que se escribio en el atributo
        public string ObtenerTitulo(PropertyInfo propiedad)
        {
            // Lee el atributo de la propiedad
            ColumnaAtributo? atributo = propiedad.GetCustomAttribute<ColumnaAtributo>();

            // Si no tiene atributo, se usa el nombre de la propiedad
            if (atributo == null)
            {
                return propiedad.Name;
            }

            return atributo.Titulo;
        }
    }
}