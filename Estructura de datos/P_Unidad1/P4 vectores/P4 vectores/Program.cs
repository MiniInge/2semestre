using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P4_vectores
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //inicializacion de la variable
            string nombre = " ";
            //inicializacion del vector
            string[] mascotas = new string[10];

            do
            {
                Console.Clear();
                //aqui capturamos los nombre de las mascotas
                for (int i = 0; i < mascotas.Length; i++)
                {
                    Console.Write("Nombre de la {0} mascota: ", i + 1);
                    nombre = Console.ReadLine();
                    mascotas[i] = nombre;
                }
                //Array.Reverse(mascotas);//aqui volteamos los datos del vector con una funcion
                Console.WriteLine(" ");//aqui dejo un espacio en blanco para notar el cambio
                for (int i = mascotas.Length - 1; i > 0; i--)//aqui lo volteamos con el for
                {
                    //aqui imprimo los datos del vector
                    Console.WriteLine("nombre de la mascota es: {0}", mascotas[i]);
                }
                //mencionamos como salir del ciclo
                Console.WriteLine("Presiona espacio para continuar o presiona enter para salir...");
            } while (Console.ReadKey().Key != ConsoleKey.Enter);
        }
    }
}
