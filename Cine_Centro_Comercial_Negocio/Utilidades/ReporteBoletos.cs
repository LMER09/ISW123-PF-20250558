using System;
using System.Globalization;
using System.Reflection;
using System.Text;
using Cine_Centro_Comercial_Datos.Modelos;

namespace Cine_Centro_Comercial_Negocio.Utilidades
{
    // Requisito: lectura del atributo con reflection
    public class ReporteBoletos
    {
        // Busca las propiedades de Boleto que tienen [ColumnaAtributo]
        public List<PropertyInfo> ObtenerColumnas()
        {
            // Se guardan las propiedades que van al reporte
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

        // Requisito: reporte con StringBuilder y formato es-DO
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

            // Requisito: Dictionary recorrido con foreach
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

        // Requisito: delegado Func para filtrar
        // Devuelve solo los boletos que cumplen la condicion que se le pase
        public List<Boleto> Filtrar(List<Boleto> boletos, Func<Boleto, bool> condicion)
        {
            List<Boleto> filtrados = new List<Boleto>();
            foreach (Boleto boleto in boletos)
            {
                if (condicion(boleto))
                {
                    filtrados.Add(boleto);
                }
            }
            return filtrados;
        }

        // Requisito: async/await con progreso y cancelacion
        public async Task ExportarAsync(List<Boleto> boletos, string ruta, IProgress<int> progreso, CancellationToken cancelacion)
        {
            // Se arma el reporte y se separa en lineas
            string[] lineas = GenerarTexto(boletos).Split(Environment.NewLine);

            using (StreamWriter archivo = new StreamWriter(ruta))
            {
                for (int i = 0; i < lineas.Length; i++)
                {
                    // Si el usuario cancelo, se detiene aqui
                    cancelacion.ThrowIfCancellationRequested();

                    await archivo.WriteLineAsync(lineas[i]);

                    // Pausa corta para que se pueda ver el progreso y cancelar
                    await Task.Delay(500, cancelacion);

                    // Avisa el porcentaje que lleva
                    progreso.Report((i + 1) * 100 / lineas.Length);
                }
            }
        }
    }
}