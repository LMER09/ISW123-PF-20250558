using System;
using System.Globalization;
using System.Reflection;
using System.Text;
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
        // Arma el texto del reporte
        public string GenerarTexto(List<Boleto> boletos)
        {
            StringBuilder sb = new StringBuilder();
            List<PropertyInfo> columnas = ObtenerColumnas();

            sb.AppendLine("REPORTE DE BOLETOS");

            // Fila de titulos
            foreach (PropertyInfo columna in columnas)
            {
                sb.Append(ObtenerTitulo(columna) + "\t");
            }
            sb.AppendLine();

            // Una fila por cada boleto
            foreach (Boleto boleto in boletos)
            {
                foreach (PropertyInfo columna in columnas)
                {
                    object? valor = columna.GetValue(boleto);
                    string texto = valor + "";

                    // El precio sale como moneda dominicana
                    if (valor is decimal precio)
                    {
                        texto = precio.MonedaDO();
                    }
                    // La fecha sale con formato dominicano
                    else if (valor is DateTime fecha)
                    {
                        texto = fecha.ToString("g", new CultureInfo("es-DO"));
                    }

                    sb.Append(texto + "\t");
                }
                sb.AppendLine();
            }
            // Total vendido por tipo de cliente
            Dictionary<TipoCliente, decimal> totales = new Dictionary<TipoCliente, decimal>();

            foreach (Boleto boleto in boletos)
            {
                if (!totales.ContainsKey(boleto.TipoCliente))
                {
                    totales[boleto.TipoCliente] = 0;
                }

                totales[boleto.TipoCliente] += boleto.Precio;
            }

            sb.AppendLine();
            sb.AppendLine("TOTAL POR TIPO DE CLIENTE");

            foreach (KeyValuePair<TipoCliente, decimal> par in totales)
            {
                sb.AppendLine(par.Key + ": " + par.Value.MonedaDO());
            }

            return sb.ToString();
        }
    }
}