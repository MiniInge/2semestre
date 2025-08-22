using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace prueba1._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] colores = { "Rojo", "Verde", "Azul" };

            // Recorrer el vector de colores e imprimir cada uno
            foreach (string color in colores)
            {
                Console.WriteLine("El color es: " + color);
            }

            Console.ReadKey();
        }
    }
}
