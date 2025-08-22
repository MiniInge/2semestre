using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Ejemplo_Cl.Abstracta
{
    internal class Program
    {
        abstract class Figura
        {
            protected double ancho, alto;

            public Figura(double an, double al)
            {
                ancho = an;
                alto = al;
            }

            public abstract double area();
        }

        class Rectangulo : Figura
        {
            public Rectangulo(double an, double al) : base(an, al) { }

            public override double area()
            {
                Console.WriteLine("Calculando el área del rectángulo");
                return ancho * alto;
            }
        }


        static void Main(string[] args)
        {
            Rectangulo r = new Rectangulo(10, 7);
            double a = r.area();
            Console.WriteLine("Área del rectángulo: {0}", a);
            Console.ReadKey();
        }

    }
}
