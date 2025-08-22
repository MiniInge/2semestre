using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaExam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float watts = 250;
            float acumulador = 0;
            float Acumulador = 0;
            float total = 0;
            if (watts <= 200)
            {
                acumulador = watts * 0.77f;
                Console.WriteLine("Watts total: {0}", watts);
                Console.WriteLine("pago total: {0}", acumulador);
            }
            else if (watts > 200 && watts <= 300)
            {
                Acumulador = watts - 200;
                total = (Acumulador * .90f) + (200 * .77f);
                Console.WriteLine("Watts total: {0}", watts);
                Console.WriteLine("pago total: {0}", total);
            }
            else
            {
                Acumulador = watts - 200;
                acumulador = Acumulador - 100;
                total = (acumulador * 3.1f) + (200 * .77f) + (100 * 0.90f);
                Console.WriteLine("Watts total: {0}", watts);
                Console.WriteLine("pago total: {0}", total);
            }
            Console.ReadKey();
        }
    }
}
