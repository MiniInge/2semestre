using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa34_practica_Excepción_Indice_Fuera_de_Rango
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            try
            {
                //arreglos
                int[] valores = new int[10];
                Random numeros = new Random();

                for(int i = 0;i< valores.Length;i++)
                {
                    valores[i]= numeros.Next(10, 99);//usando el random para rellenar el areglo
                }

                Array.Sort(valores);//ordenando el arreglo

                for (int i = 0; i < valores.Length; i++)//imprimiendo los datos del arreglo
                {
                    Console.WriteLine((i+1)+".-"+valores[i]);
                }
                Console.WriteLine("Teclea enter para continuar");

                valores[15] = 12345;//para provocar el error
            }
            catch (IndexOutOfRangeException f)//mensajes de error
            {
                Console.WriteLine("\nMensaje del Error: " + f.Message);
                Console.WriteLine("\nRuta del Error: " + f.StackTrace);
                Console.Write("\npresione <enter> para continuar."); Console.ReadKey();
            }
            finally //mensaje para finalizar
            {
                Console.WriteLine("\n\nEl bloque finally siempre se ejecuta.");
                Console.Write("\nPresione <enter> para Salir del Programa"); Console.ReadKey();
            }
            Console.ReadKey();
        }
    }
}
