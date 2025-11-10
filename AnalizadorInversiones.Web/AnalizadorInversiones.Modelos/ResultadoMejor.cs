using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalizadorInversiones.Modelos
{
    public class ResultadoMejor
    {
        private const decimal CAPITAL_INICIAL = 850000m;

        public string Banco { get; private set; }
        public string Modalidad { get; private set; }
        public decimal MontoFinal { get; private set; } = 0;
        public decimal RendimientoTotal => MontoFinal - CAPITAL_INICIAL;

        public void ActualizarSiMejor(string banco, string modalidad, decimal monto)
        {
            if (monto > MontoFinal)
            {
                MontoFinal = monto;
                Banco = banco;
                Modalidad = modalidad;
            }
        }
    }
}
