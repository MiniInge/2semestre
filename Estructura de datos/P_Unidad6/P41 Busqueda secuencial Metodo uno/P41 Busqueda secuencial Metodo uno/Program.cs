using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P41_Busqueda_secuencial_Metodo_uno
{
    internal class Program
    {
        //Se declara una variables locales
        static string[] mascota = new string[15];
        static string busca = "";
        static bool comprob = false;

        static void secuencia1()//metodo donde buscamos el dato solicitado
        {
            Console.WriteLine();
            for (int i = 0; i < mascota.Length; i++)
            {
                if (mascota[i] == busca)//condicion para encontrar el dato solicitado
                {
                    Console.WriteLine("Valor encontrado: {0}", mascota[i]);//se muestra el dato encontrado
                    comprob = true;
                }
            }
            if (comprob == false)//si es falso es que no se encontro el dato solicitado
            {
                Console.WriteLine("Valor no encontrado...");
            }
            Console.WriteLine();
            Console.WriteLine("Los valores del arreglo son:");//se imprimen los datos insertados
            for (int i = 0; i < mascota.Length; i++)
            {
                Console.WriteLine(mascota[i]);
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Captura los nombres de las mascotas");
            for (int i = 0; i < mascota.Length; i++)//se capturan los datos
            {
                Console.Write("Nombre de la mascota: ");
                mascota[i] = Console.ReadLine();
            }
            Console.Write("Nombre de la mascota que quiere buscar: ");//se pide la variable a buscar
            busca = Console.ReadLine();
            secuencia1();//llamando al metodo
            Console.ReadKey();
        }
    }
}