using AnalizadorInversiones.Datos;
using AnalizadorInversiones.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalizadorInversiones.Negocio
{
    public class GestorInversiones
    {
        private const decimal CAPITAL_INICIAL = 850000m;

        /// <summary>
        /// Método principal que la página (UI) llamará.
        /// </summary>
        public List<ResultadoBanco> ProcesarAnalisis(List<TasasBancoInput> listaBancosInput)
        {
            // 1. Guardar los datos históricos en la BD
            GuardarDatosHistoricos(listaBancosInput);

            // 2. Calcular los resultados (lógica de negocio)
            var resultados = new List<ResultadoBanco>();
            foreach (var bancoInput in listaBancosInput)
            {
                // 2.1 Calcular Tasa Promedio
                decimal tasaPromedio = bancoInput.TasasHistoricas.Average();

                // 2.2 Calcular Modalidades
                resultados.Add(CalcularModalidades(bancoInput.NombreBanco, tasaPromedio));
            }

            return resultados;
        }

        /// <summary>
        /// Orquesta el guardado de datos usando la clase AccesoDatos.
        /// </summary>
        private void GuardarDatosHistoricos(List<TasasBancoInput> listaBancosInput)
        {
            // Creamos una instancia de TU clase de datos
            AccesoDatos datos = new AccesoDatos();

            try
            {
                int anioActual = DateTime.Now.Year;

                foreach (var banco in listaBancosInput)
                {
                    for (int i = 0; i < banco.TasasHistoricas.Count; i++)
                    {
                        string nombreBanco = banco.NombreBanco;
                        int anioHistorico = anioActual - (i + 1); // Año-1, Año-2, Año-3
                        decimal tasa = banco.TasasHistoricas[i];

                        // --- Aquí usamos los métodos de tu clase ---
                        // (Asumiendo que tienes un SP llamado 'sp_InsertarTasaHistorica')
                        datos.setearProcedimiento("sp_InsertarTasaHistorica");
                        datos.setearParametro("@NombreBanco", nombreBanco);
                        datos.setearParametro("@Anio", anioHistorico);
                        datos.setearParametro("@TasaAnual", tasa);

                        datos.ejecutarAccion(); // Esta llamada ahora abre y cierra la conexión
                    }
                }
            }
            catch (Exception ex)
            {
                // Relanzamos la excepción para que la capa de UI (la página) la atrape y muestre
                throw new Exception("Error en la capa de negocio al guardar datos: " + ex.Message, ex);
            }
            finally
            {
                // Nos aseguramos de cerrar cualquier conexión o lector
                datos.cerrarConexion();
            }
        }

        /// <summary>
        /// (Lógica de Negocio Pura) - Calcula los 3 escenarios
        /// </summary>
        private ResultadoBanco CalcularModalidades(string banco, decimal tpa) // tpa = Tasa Promedio Anual
        {
            var res = new ResultadoBanco { Banco = banco, TasaPromedio = tpa };

            // Modalidad 1: Inversión por un año completo
            res.MontoAnual = CAPITAL_INICIAL * (1 + tpa);

            // Modalidad 2: Inversión por trimestres (interés compuesto)
            decimal tasaTrimestral = tpa / 4;
            res.MontoTrimestral = CAPITAL_INICIAL * (decimal)Math.Pow(1 + (double)tasaTrimestral, 4);

            // Modalidad 3: Inversión por meses (interés compuesto)
            decimal tasaMensual = tpa / 12;
            res.MontoMensual = CAPITAL_INICIAL * (decimal)Math.Pow(1 + (double)tasaMensual, 12);

            return res;
        }

        /// <summary>
        /// (Lógica de Negocio Pura) - Encuentra el mejor resultado
        /// </summary>
        public ResultadoMejor EncontrarMejorOpcion(List<ResultadoBanco> resultados)
        {
            var mejorOpcion = new ResultadoMejor();
            foreach (var res in resultados)
            {
                // Compara cada una de las 3 modalidades de este banco
                mejorOpcion.ActualizarSiMejor(res.Banco, "Anual", res.MontoAnual);
                mejorOpcion.ActualizarSiMejor(res.Banco, "Trimestral", res.MontoTrimestral);
                mejorOpcion.ActualizarSiMejor(res.Banco, "Mensual", res.MontoMensual);
            }
            return mejorOpcion;
        }
    }
}
