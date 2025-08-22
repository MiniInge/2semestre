using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgramaClase2
{
    internal class Program
    {
        static void mostrar(int pot,int numero,int acumulador)//proceso
        {
            if (pot>0)//condicion para salir de la recursividad
            {
                acumulador = acumulador*numero;
                mostrar(pot-1, numero, acumulador);//llamamos el mismo metodo
            }
            else
            {
                Console.WriteLine(acumulador);//impresion de datos
            }
        }

        static void Main(string[] args)
        {
            //Variables inicializadas
            int pot = 0;
            int numero = 0;
            int acumulador = 1;

            //captura de datos
            Console.Write("Numero base: ");
            numero=int.Parse(Console.ReadLine());
            Console.Write("Portencia a elevar: ");
            pot= int.Parse(Console.ReadLine());

            //proceso para hacer la recursividad
            mostrar(pot, numero, acumulador);
            Console.ReadKey();
        }
    }
}