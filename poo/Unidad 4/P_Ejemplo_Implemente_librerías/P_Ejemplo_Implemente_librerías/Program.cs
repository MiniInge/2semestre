using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Ejemplo_Implemente_librerías
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Declaracion de variable
            float numero1 = 0;
            float numero2 = 0;

            Console.Write("Valor del numero 1: ");
            numero1=float.Parse(Console.ReadLine());
            Console.Write("Valor del numero 2: ");
            numero2 = float.Parse(Console.ReadLine());
            Console.WriteLine(Operacion.Operaciones.Sumar(numero1, numero2));

            Console.Write("Valor del numero 1: ");
            numero1 = float.Parse(Console.ReadLine());
            Console.Write("Valor del numero 2: ");
            numero2 = float.Parse(Console.ReadLine());
            Console.WriteLine(Operacion.Operaciones.Resta(numero1,numero2));

            Console.Write("Valor del numero 1: ");
            numero1 = float.Parse(Console.ReadLine());
            Console.Write("Valor del numero 2: ");
            numero2 = float.Parse(Console.ReadLine());
            Console.WriteLine(Operacion.Operaciones.Division(numero1,numero2));

            Console.Write("Valor del numero 1: ");
            numero1 = float.Parse(Console.ReadLine());
            Console.Write("Valor del numero 2: ");
            numero2 = float.Parse(Console.ReadLine());
            Console.WriteLine(Operacion.Operaciones.Multiplicacion(numero1, numero2));
            Console.ReadKey();
        }
    }
}
