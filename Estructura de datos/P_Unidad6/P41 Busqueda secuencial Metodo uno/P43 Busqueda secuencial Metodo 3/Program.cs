using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P43_Busqueda_secuencial_Metodo_3
{
    internal class Program
    {
        static string[] nombre = new string[5];
        static void busca()
        {//variables locales del metodo
            int cont = 0;
            bool detener = false;
            bool semaforo = false;
            string busca = "";
            //valor a buscar
            Console.Write("Escribe el nombre que quiere buscar: ");
            busca = Console.ReadLine();
            //mientras que no llegue al maximo del arreglo y los booleanos esten apagados entrara
            while (cont < nombre.Length && semaforo != true || detener == true)
            {
                if (busca == nombre[cont])//buscamos la variable
                {
                    Console.WriteLine("Valor encontrado: {0}", busca);
                    semaforo = true;
                }
                else
                {
                    if (cont < nombre.Length)//si al final no lo encontro aumenta el contador para analizar el siguiente
                    {
                        cont++;
                    }
                    else
                    {
                        detener = true;//si llega al final del arreglo se le da este valor para que cierre
                    }
                }
            }
            if (semaforo == false)//si el valor no fue encontrado manda el siguiente mensaje
            {
                Console.WriteLine("Valor no encontrado...");
            }
            if (semaforo == true)
            {
                Console.WriteLine("Los valores son");
                for (int i = 0; i < nombre.Length; i++)
                {
                    Console.WriteLine(nombre[i]);
                }
            }
        }

        static void OrdenamientoBur()//se hace el metodo de burbuja
        {
            string t;//variable local
            for (int i = 0; i < nombre.Length - 1; i++)
            {
                for (int j = 0; j > nombre.Length - 1; j++)
                {
                    if (string.Compare(nombre[j], nombre[j + 1]) < 0)//Si el resultado de esta comparación es mayor que
                    {//cero, significa que el elemento en la posición j es mayor que el elemento en la posición j+1.
                        t = nombre[j + 1];
                        nombre[j + 1] = nombre[j];
                        nombre[j] = t;
                    }
                }
            }
        }

        static void Main(string[] args)
        {
            //captura de datos
            Console.WriteLine("Escribe los nombres");
            for (int i = 0; i < nombre.Length; i++)
            {
                Console.Write("Dame el nombre {0}: ", i+1);
                nombre[i] = Console.ReadLine();
            }
            OrdenamientoBur();
            busca();
            Console.ReadKey();
        }
    }
}