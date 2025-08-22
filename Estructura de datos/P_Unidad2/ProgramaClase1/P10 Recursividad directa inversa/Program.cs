using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P10_Recursividad_directa_inversa
{
    internal class Program
    {
        static void MostrarInverso(int numero)//proceso
        {
            if (numero > 1)//condicion para salir de la recursividad
            {
                Console.Write(numero + ", ");
                MostrarInverso(numero - 1);//llamamos el mismo metodo
            }
            else
            {
                Console.Write(numero);//imprimos los numero
            }
        }

        static void Main(string[] args)
        {
            //Variable inicializada
            int num = 0;

            //captura de datos
            Console.Write("Ingresa un número: ");
            num = int.Parse(Console.ReadLine());

            //proceso para hacer la recursividad
            Console.Write("El número invertido es: ");
            MostrarInverso(num);

            Console.ReadKey();
        }
    }
}