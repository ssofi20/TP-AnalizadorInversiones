using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalizadorInversiones.Modelos
{
    public class ResultadoBanco
    {
        //El capital inicial es una constante de negocio.
        private const decimal CAPITAL_INICIAL = 850000m;

        public string Banco { get; set; }
        public decimal TasaPromedio { get; set; }
        public decimal MontoAnual { get; set; }
        public decimal MontoTrimestral { get; set; }
        public decimal MontoMensual { get; set; }

        //Calculamos rendimientos (ganancia neta)
        public decimal RendimientoAnual => MontoAnual - CAPITAL_INICIAL;
        public decimal RendimientoTrimestral => MontoTrimestral - CAPITAL_INICIAL;
        public decimal RendimientoMensual => MontoMensual - CAPITAL_INICIAL;
    }
}
