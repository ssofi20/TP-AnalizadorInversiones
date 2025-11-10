using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using GestorInversiones;

namespace AnalizadorInversiones
{
    public partial class AnalizadorInversion : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        //Convierte los valores de texto en una lista de decimales (tasas)
        private List<decimal> ObtenerTasas(TextBox txt1, TextBox txt2, TextBox txt3)
        {
            var culture = CultureInfo.InvariantCulture;

            return new List<decimal>
            {
                decimal.Parse(txt1.Text.Replace(",", "."), culture) / 100m, // Convertimos de 50.5 a 0.505
                decimal.Parse(txt2.Text.Replace(",", "."), culture) / 100m,
                decimal.Parse(txt3.Text.Replace(",", "."), culture) / 100m
            };
        }

        protected void btnCalcular_Click(object sender, EventArgs e)
        {
            Calculadora calculadora = new Calculadora();
            List<ResultadoInversion> resultados = new List<ResultadoInversion>();

            ///Recopilamos los datos ingresados por el usuario
            decimal montoInicial = decimal.Parse(txtCapital.Text.Replace(",", "."), CultureInfo.InvariantCulture);
            List<decimal> tasasBancoNacion = ObtenerTasas(txtNacion1, txtNacion2, txtNacion3);
            List<decimal> tasasBancoProvincia = ObtenerTasas(txtProv1, txtProv2, txtProv3);
            List<decimal> tasasBancoHipotecario = ObtenerTasas(txtHipo1, txtHipo2, txtHipo3);

            ///Calculamos la TNA promedio de cada banco
            decimal tnaNacion = calculadora.CalcularTNA(tasasBancoNacion);
            decimal tnaProvincia = calculadora.CalcularTNA(tasasBancoProvincia);
            decimal tnaHipotecario = calculadora.CalcularTNA(tasasBancoHipotecario);

            ///Calculamos los montos finales para cada banco y modalidad

            List<ResultadoInversion> resultadosInversion = calculadora.CalcularResultados(tnaNacion, tnaProvincia, tnaHipotecario, montoInicial);

            ///Buscar la opcion más rentable
            ResultadoInversion mejorOpcion = resultadosInversion.OrderByDescending(r => r.MontoFinal).First();

            ///Mostramos los resultados en la página
            MostrarResultados(resultadosInversion, mejorOpcion);
        }

        //Construye el HTML para mostrar los resultados
        private void MostrarResultados(List<ResultadoInversion> todosLosResultados, ResultadoInversion mejorOpcion)
        {
            StringBuilder sb = new StringBuilder();
            var culture = new CultureInfo("es-AR"); // Formato de moneda ($) para Argentina

            ///Agrupo los resultados por banco para construir la tabla
            var resultadosAgrupados = todosLosResultados.GroupBy(r => r.Banco);

            //Tabla de resultados
            sb.AppendLine("<h3><i class='bi bi-table'></i> Comparativa de Rendimientos</h3>");
            sb.AppendLine("<div class='table-responsive rounded-3'>");
            sb.AppendLine("<table class='table table-bordered table-hover align-middle' style='border-radius: 10px; overflow: hidden;'>");
            sb.AppendLine("<thead class='table-light'>");
            sb.AppendLine("<tr><th>Banco</th><th>TNA Promedio</th><th>Rendimiento Anual</th><th>Rendimiento Trimestral</th><th>Rendimiento Mensual</th></tr>");
            sb.AppendLine("</thead><tbody>");

            foreach (var grupo in resultadosAgrupados)
            {
                string nombreBanco = grupo.Key;
                ///Cada resultado específico del grupo
                var resAnual = grupo.Single(r => r.Modalidad == "Anual");
                var resTrim = grupo.Single(r => r.Modalidad == "Trimestral");
                var resMensual = grupo.Single(r => r.Modalidad == "Mensual");

                sb.AppendLine("<tr>");
                sb.AppendFormat("<td><strong>{0}</strong></td>", nombreBanco);
                sb.AppendFormat("<td>{0:P2}</td>", resAnual.TasaPromedio); // P2 = Formato Porcentaje (ej: 91.00%)

                ///Se muestra el Monto Final y la Ganancia (Rendimiento) entre paréntesis
                sb.AppendFormat(culture, "<td>{0:C2} <br/><small class='text-success'>(+ {1:C2})</small></td>",
                    resAnual.MontoFinal, resAnual.Ganancia);
                sb.AppendFormat(culture, "<td>{0:C2} <br/><small class='text-success'>(+ {1:C2})</small></td>",
                    resTrim.MontoFinal, resTrim.Ganancia);
                sb.AppendFormat(culture, "<td>{0:C2} <br/><small class='text-success'>(+ {1:C2})</small></td>",
                    resMensual.MontoFinal, resMensual.Ganancia);
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table></div>");

            //Cuadro de recomendación
            ///Muestro los datos de la mejor opcion
            sb.AppendLine("<div class='alert alert-success mt-4 p-4 rounded-3 shadow-sm'>");
            sb.AppendFormat(culture, "<h4 class='alert-heading'><i class='bi bi-star-fill'></i> ¡Recomendación!</h4>");
            sb.AppendFormat(culture, "<p>La opción más rentable es la <strong>Modalidad {0}</strong> en <strong>{1}</strong>.</p>",
                mejorOpcion.Modalidad, mejorOpcion.Banco);
            sb.AppendFormat(culture, "<hr><p class='mb-0'>Esta opción generaría un monto final de <strong>{0:C2}</strong>, con una ganancia total de <strong>{1:C2}</strong>.</p>",
                mejorOpcion.MontoFinal, mejorOpcion.Ganancia);
            sb.AppendLine("</div>");

            //Asigno el HTML generado al Literal de la página
            litResultados.Text = sb.ToString();
        }
    }
}