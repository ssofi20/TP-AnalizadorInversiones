using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalizadorInversiones.Modelos
{
    public class TasasBancoInput
    {
        public string NombreBanco { get; set; }
        public List<decimal> TasasHistoricas { get; set; }
    }
}
