using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorInversiones
{
    public class Calculadora
    {
        //Calula la TNA
        public decimal CalcularTNA(List<decimal> tasas)
        {
            return tasas.Average();
        }

        //Calcula la ganancia usando interés simple
        public decimal CalcularInteresSimple(decimal capitalInicial, decimal TNApromedio)
        {
            return capitalInicial* TNApromedio;
        }

        ///Calcula la ganancia usando interés compuesto
        public decimal CalcularInteresCompuesto(decimal capitalInicial, decimal tasaInteres, int periodos)
        {
            return (capitalInicial * (decimal)Math.Pow(1 + (double)tasaInteres, periodos)) - capitalInicial;
        }

        public List<ResultadoInversion> CalcularResultados(decimal tnaNacion, decimal tnaProvincia, decimal tnaHipotecario, decimal montoInicial)
        {
            List<ResultadoInversion> resultados = new List<ResultadoInversion>();

            // --- BANCO NACIÓN ---
            decimal gNacionAnual = CalcularInteresSimple(montoInicial, tnaNacion);
            resultados.Add(new ResultadoInversion { Banco = "Nación", Modalidad = "Anual", TasaPromedio = tnaNacion, Ganancia = gNacionAnual, MontoFinal = montoInicial + gNacionAnual });
            decimal gNacionTrim = CalcularInteresCompuesto(montoInicial, tnaNacion / 4, 4);
            resultados.Add(new ResultadoInversion { Banco = "Nación", Modalidad = "Trimestral", TasaPromedio = tnaNacion, Ganancia = gNacionTrim, MontoFinal = montoInicial + gNacionTrim });
            decimal gNacionMensual = CalcularInteresCompuesto(montoInicial, tnaNacion / 12, 12);
            resultados.Add(new ResultadoInversion { Banco = "Nación", Modalidad = "Mensual", TasaPromedio = tnaNacion, Ganancia = gNacionMensual, MontoFinal = montoInicial + gNacionMensual });

            // --- BANCO PROVINCIA ---
            decimal gProvAnual = CalcularInteresSimple(montoInicial, tnaProvincia);
            resultados.Add(new ResultadoInversion { Banco = "Provincia", Modalidad = "Anual", TasaPromedio = tnaProvincia, Ganancia = gProvAnual, MontoFinal = montoInicial + gProvAnual });
            decimal gProvTrim = CalcularInteresCompuesto(montoInicial, tnaProvincia / 4, 4);
            resultados.Add(new ResultadoInversion { Banco = "Provincia", Modalidad = "Trimestral", TasaPromedio = tnaProvincia, Ganancia = gProvTrim, MontoFinal = montoInicial + gProvTrim });
            decimal gProvMensual = CalcularInteresCompuesto(montoInicial, tnaProvincia / 12, 12);
            resultados.Add(new ResultadoInversion { Banco = "Provincia", Modalidad = "Mensual", TasaPromedio = tnaProvincia, Ganancia = gProvMensual, MontoFinal = montoInicial + gProvMensual });

            // --- BANCO HIPOTECARIO ---
            decimal gHipoAnual = CalcularInteresSimple(montoInicial, tnaHipotecario);
            resultados.Add(new ResultadoInversion { Banco = "Hipotecario", Modalidad = "Anual", TasaPromedio = tnaHipotecario, Ganancia = gHipoAnual, MontoFinal = montoInicial + gHipoAnual });
            decimal gHipoTrim = CalcularInteresCompuesto(montoInicial, tnaHipotecario / 4, 4);
            resultados.Add(new ResultadoInversion { Banco = "Hipotecario", Modalidad = "Trimestral", TasaPromedio = tnaHipotecario, Ganancia = gHipoTrim, MontoFinal = montoInicial + gHipoTrim });
            decimal gHipoMensual = CalcularInteresCompuesto(montoInicial, tnaHipotecario / 12, 12);
            resultados.Add(new ResultadoInversion { Banco = "Hipotecario", Modalidad = "Mensual", TasaPromedio = tnaHipotecario, Ganancia = gHipoMensual, MontoFinal = montoInicial + gHipoMensual });

            return resultados;
        }
    }
}
