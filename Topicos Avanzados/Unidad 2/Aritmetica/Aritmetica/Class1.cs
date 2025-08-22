using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aritmetica
{
    public class Mates
    {
        public double a { get; set; }
        public double b { get; set; }

        public Mates(double a, double b)
        {
            this.a = a;
            this.b = b;
        }

        public double suma()
        {
            return a + b;
        }

        public double resta()
        {
            return a - b;
        }

        public double multiplicacion()
        {
            return a * b;
        }
        public double division()
        {
            return a / b;
        }
    }
}
