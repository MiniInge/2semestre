using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programa_Struct
{
    internal class Program
    {
        struct campos {
            public float numeros;
            public string palabra;
        }

        static void Main(string[] args)
        {
            campos variables;
            bool si=false;

            int [] elementos=new int[10];
            Random random = new Random();
            for(int i = 0; i < 10; i++)
            {
                elementos[i] = random.Next(20);
            }
            foreach(int i in elementos)
            {
                Console.WriteLine(i);
            }

            if (si == true)
            {
                Console.Write("Dame un numero: ");
                float numero = float.Parse(Console.ReadLine());
                Console.Write("Dame un nombre: ");
                string palabra = Console.ReadLine();

                variables.numeros = numero;
                variables.palabra = palabra;

                Console.WriteLine("el numero fue: {0}", variables.numeros);
            }

            Console.ReadKey();
        }
    }
}
