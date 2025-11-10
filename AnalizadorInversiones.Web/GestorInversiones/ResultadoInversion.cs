using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorInversiones
{
    public class ResultadoInversion
    {
        public string Banco { get; set; }
        public string Modalidad { get; set; }
        public decimal TasaPromedio { get; set; }
        public decimal Ganancia { get; set; }
        public decimal MontoFinal { get; set; }
    }

}
