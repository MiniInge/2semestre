using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5._2___Tipos_de_excepciones
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                //declaracion de variable
                int a = 10;
                int b = 0;
                int c = a / b;//intento de dividir entre cero
            }
            catch (DivideByZeroException e)
            {
                Console.WriteLine("Ocurrió un error: " + e.Message);//mensaje del error al dividir entre cero
            }
            Console.ReadKey();
        }
    }
}
