using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P17.Potencia_numero_con_R.I
{
    internal class Program
    {
        static void captura(int potencia, int numero, int acumulador)//segundo metodo
        {

            if (potencia > 0)//condicion para romper
            {
                Console.WriteLine(acumulador);//impresion de los datos que van saliendo
                proceso(potencia - 1, numero, acumulador);//llamamos el otro metodo
            }
        }
        static void proceso(int potencia, int numero, int acumulador)//prime metodo
        {
            if (potencia > 0)//condicion para romper
            {
                acumulador = acumulador * numero;//proceso aritmetico para conseguir la potencia
                captura(potencia, numero, acumulador);//llamamos el otro metodo
            }
        }

        static void Main(string[] args)
        {
            //incializacion de variables
            int pot = 0;
            int numero = 0;
            int acumulador = 1;
            //captura de datos
            Console.Write("Numero base: ");
            numero = int.Parse(Console.ReadLine());
            Console.Write("Potencia a elevar: ");
            pot = int.Parse(Console.ReadLine());

            Console.WriteLine("Impresion de datos hasta llegar al valor deseado");
            proceso(pot, numero, acumulador);//se llama al metodo recursivo indirecto

            Console.ReadKey();
        }
    }
}
