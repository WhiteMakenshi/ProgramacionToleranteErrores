using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Excepcion
{
    public class NegativeExcepcion : Exception
    {
        public NegativeExcepcion() : base("No se permiten numeros negativos.")
        {

        }

        public NegativeExcepcion(string message) : base(message)
        {
        }

        public NegativeExcepcion(string message, Exception inner) : base(message, inner)
        {
        }
    }
}
