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

        ///Metodo principal que orquesta el análisis y guardado de datos
        public List<ResultadoBanco> ProcesarAnalisis(List<TasasBancoInput> listaBancosInput, decimal capitalInicial)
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

        ///Calculamos las modalidades de inversión para un banco dado
        private ResultadoBanco CalcularModalidades(string banco, decimal tpa) // tpa = Tasa Promedio Anual
        {
            var res = new ResultadoBanco { Banco = banco, TasaPromedio = tpa };

            // Modalidad 1: Inversión por un año completo
            res.MontoAnual = capitalInicial * (1 + tpa);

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
