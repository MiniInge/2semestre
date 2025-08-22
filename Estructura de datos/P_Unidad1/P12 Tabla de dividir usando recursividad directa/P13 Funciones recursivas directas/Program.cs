using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P13_Funciones_recursivas_directas
{
    internal class Program
    {
        static void proceso(int pot, int numero, int acumulador, int valor, int contador)//proceso de recursividad directa
        {
            if (pot > 0)//condicion para salir de la recursividad
            {
                acumulador = acumulador * numero;

                captura(pot - 1, numero, acumulador, valor + 1, contador);//llamamos el mismo metodo
            }
        }

        static void captura(int pot, int numero, int acumulador, int valor, int contador)//proceso de recursividad direct
        {
            if (valor <= 0)//condicion para cuando este en ciclo no se repita todas la veces
            {
                //captura de datos
                Console.Write("Numero base: ");
                numero = int.Parse(Console.ReadLine());
                Console.Write("Portencia a elevar: ");
                pot = int.Parse(Console.ReadLine());
            }

            //captura de datos
            if (pot > 0)//condicion para salir de la recursividad
            {
                proceso(pot, numero, acumulador, valor, contador);//llamamos el mismo metodo
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("El resultado de el numero elevado es de: {0}",acumulador);//impresion de datos
            }
        }

        static void Main(string[] args)
        {
            //Variables inicializadas
            int pot = 1;
            int numero = 0;
            int acumulador = 1;
            int valor = 0, contador = 0;

            //proceso para hacer la recursividad
            captura(pot, numero, acumulador, valor, contador);
            Console.ReadKey();
        }
    }
}