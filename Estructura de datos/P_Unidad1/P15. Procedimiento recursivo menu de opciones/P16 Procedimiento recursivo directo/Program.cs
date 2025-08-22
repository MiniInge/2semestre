using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P16_Procedimiento_recursivo_directo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string oracion;//incializacion de la variable
            //captura de datos
            Console.WriteLine("Ingrese una frase para mostrarla inversamente: ");
            oracion = Console.ReadLine();
            Console.WriteLine("Su frase invertida es: ");
            InvertirFrase(oracion, oracion.Length - 1);//aqui llamamos a la recursividad
            Console.ReadKey();
        }

        public static void InvertirFrase(string frase, int x)//recursividad directa
        {

            if (x >= 0)//condicion para el ciclo
            {
                Console.Write(frase[x]);//aqui un caractero tras otro de una forma inversa
                InvertirFrase(frase, x - 1);//llamamos al metodo
            }
        }
    }
}
