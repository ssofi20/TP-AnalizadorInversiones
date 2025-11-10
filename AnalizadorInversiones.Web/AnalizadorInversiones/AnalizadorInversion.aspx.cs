using AnalizadorInversiones.Datos;
using AnalizadorInversiones.Modelos;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AnalizadorInversiones.Negocio;

namespace AnalizadorInversiones
{
    public partial class AnalizadorInversion : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        // La UI crea una instancia del Gestor de Negocio
        private GestorInversiones _gestorInversiones = new GestorInversiones();

        protected void btnCalcular_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            try
            {
                // 1. Recolectar datos de la UI
                var inputs = new List<TasasBancoInput>
                {
                    new TasasBancoInput
                    {
                        NombreBanco = "Banco Provincia",
                        TasasHistoricas = ObtenerTasas(txtProv1, txtProv2, txtProv3)
                    },
                    new TasasBancoInput
                    {
                        NombreBanco = "Banco Nación",
                        TasasHistoricas = ObtenerTasas(txtNacion1, txtNacion2, txtNacion3)
                    },
                    new TasasBancoInput
                    {
                        NombreBanco = "Banco Hipotecario",
                        TasasHistoricas = ObtenerTasas(txtHipo1, txtHipo2, txtHipo3)
                    }
                };

                // 2. Enviar a la capa de Negocio para procesar y guardar
                List<ResultadoBanco> resultados = _gestorInversiones.ProcesarAnalisis(inputs);

                // 3. Recibir resultados y mostrar
                MostrarResultados(resultados);
            }
            catch (FormatException ex)
            {
                // Error específico por si el usuario escribe "abc" en lugar de un número
                lblError.Text = "Error: Por favor, ingrese solo números válidos en las tasas. Use '.' como separador decimal. " + ex.Message;
                lblError.Visible = true;
            }
            catch (Exception ex)
            {
                // Captura cualquier error que venga de la capa de Negocio o Datos
                lblError.Text = "Ha ocurrido un error: " + ex.Message;
                lblError.Visible = true;
            }
        }

        /// <summary>
        /// (UI) Helper para validar y parsear los TextBoxes
        /// </summary>
        private List<decimal> ObtenerTasas(TextBox txt1, TextBox txt2, TextBox txt3)
        {
            // Usamos CultureInfo.InvariantCulture para asegurar que el '.' sea el separador decimal
            // y no la ',' (coma).
            var culture = CultureInfo.InvariantCulture;

            return new List<decimal>
            {
                decimal.Parse(txt1.Text.Replace(",", "."), culture) / 100m, // Convertimos de 50.5 a 0.505
                decimal.Parse(txt2.Text.Replace(",", "."), culture) / 100m,
                decimal.Parse(txt3.Text.Replace(",", "."), culture) / 100m
            };
        }

        /// <summary>
        /// (UI) Formatea y muestra los resultados en el HTML
        /// </summary>
        private void MostrarResultados(List<ResultadoBanco> resultados)
        {
            StringBuilder sb = new StringBuilder();
            // Pedimos a la capa de negocio que nos diga cuál es la mejor opción
            ResultadoMejor mejorOpcion = _gestorInversiones.EncontrarMejorOpcion(resultados);

            var culture = new CultureInfo("es-AR"); // Formato de moneda ($)

            // --- Construcción de la tabla de resultados ---
            sb.AppendLine("<div class='table-responsive rounded-3'>");
            sb.AppendLine("<table class='table table-bordered table-hover align-middle' style='border-radius: 10px; overflow: hidden;'>");
            sb.AppendLine("<thead class='table-light'>");
            sb.AppendLine("<tr><th>Banco</th><th>Tasa Promedio</th><th>Modalidad Anual</th><th>Modalidad Trimestral</th><th>Modalidad Mensual</th></tr>");
            sb.AppendLine("</thead><tbody>");

            foreach (var res in resultados)
            {
                sb.AppendLine("<tr>");
                sb.AppendFormat("<td><strong>{0}</strong></td>", res.Banco);
                sb.AppendFormat("<td>{0:P2}</td>", res.TasaPromedio); // P2 = Formato Porcentaje (ej: 50.12%)

                // Mostramos el Monto Final y la Ganancia (Rendimiento) entre paréntesis
                sb.AppendFormat(culture, "<td>{0:C2} <br/><small class='text-success'>(+ {1:C2})</small></td>",
                    res.MontoAnual, res.RendimientoAnual);
                sb.AppendFormat(culture, "<td>{0:C2} <br/><small class='text-success'>(+ {1:C2})</small></td>",
                    res.MontoTrimestral, res.RendimientoTrimestral);
                sb.AppendFormat(culture, "<td>{0:C2} <br/><small class='text-success'>(+ {1:C2})</small></td>",
                    res.MontoMensual, res.RendimientoMensual);
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table></div>");

            // --- Construcción del cuadro de recomendación ---
            sb.AppendLine("<div class='alert alert-success mt-4 p-4 rounded-3'>");
            sb.AppendFormat(culture, "<h4 class='alert-heading'>Recomendación</h4>");
            sb.AppendFormat(culture, "<p>La opción más rentable es la <strong>Modalidad {0}</strong> en <strong>{1}</strong>.</p>",
                mejorOpcion.Modalidad, mejorOpcion.Banco);
            sb.AppendFormat(culture, "<p class='mb-0'>Esta opción generaría un monto final de <strong>{0:C2}</strong>, con un rendimiento total de <strong>{1:C2}</strong>.</p>",
                mejorOpcion.MontoFinal, mejorOpcion.RendimientoTotal);
            sb.AppendLine("</div>");

            // Asignamos el HTML generado al control 'Literal' en la página .aspx
            litResultados.Text = sb.ToString();
        }
    }

}