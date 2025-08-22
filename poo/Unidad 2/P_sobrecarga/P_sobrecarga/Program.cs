using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_sobrecarga
{
    class Program
    {
        //metodo de sobrecarga
        public int Suma(int n1, int n2)
        {
            //suma
            int Total = n1 + n2;
            return Total;
        }

        public string Suma_nombre(string nombre1, string nombre2)
        {
            string nombrecompleto = nombre1 + nombre2;
            return nombrecompleto;
        }

        static void Main(string[] args)
        {
            //Declaracion de variable
            int numero1 = 0;
            int numero2 = 0;

            //Captura de datos
            Console.WriteLine("Numero 1: ");
            numero1=int.Parse(Console.ReadLine());
            Console.WriteLine("Numero 2: ");
            numero2=int.Parse(Console.ReadLine());
            //objeto
            Program numeros = new Program();
            Console.WriteLine("La suma es de: {0}",numeros.Suma(numero1, numero2));
            Console.WriteLine("La concatenacion de \"Juan\" y \" Carlos\" es ");
            Console.WriteLine(numeros.Suma_nombre("Juan", " Carlos"));

            Console.ReadKey();
        }
    }
}
