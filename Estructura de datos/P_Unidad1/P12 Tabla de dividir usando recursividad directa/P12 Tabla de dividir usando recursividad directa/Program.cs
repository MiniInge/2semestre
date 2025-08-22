using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace P12_Tabla_de_dividir_usando_recursividad_directa
{
    class Program
    {
        static void Captura(int[] tabla, int[] resultante, int condicion, int x, int dato, int valor)
        {
            if (x < 12)//condicion para salir
            {
                dato = tabla[x];
                resultante[x] = dato / condicion;//proceso aritmetico

                mostrar(tabla, resultante, condicion, x, dato, valor);//se llama el proceso 2
            }

        }
        static void mostrar(int[] tabla, int[] resultante, int condicion, int x, int dato, int valor)
        {
            if (x < 12)
            {
                Console.WriteLine(resultante[x]);//impresion del resultado
                x++;
            }
            Captura(tabla, resultante, condicion, x, dato, valor);//se llama el proceso 1
        }

        static void Main(string[] args)
        {
            //inicializamos los vectores
            int[] tabla = new int[12];
            int[] resultante = new int[12];
            //inicializamos las variables que necesitamos
            int condicion = 0, x = 0, dato = 1;
            int valor = 0;
            //aqui se captura sobre el numero que se pide la tabla de division
            Console.Write("Numero: ");
            condicion = int.Parse(Console.ReadLine());
            for (int i = 0; i < 12; i++)//este ciclo solo es para sacar la tabla de division completa 
            {
                valor = valor + condicion;
                tabla[i]=valor;   
            }
            Console.WriteLine();
            //lo mandamos al proceso recursivo indirecto
            Console.WriteLine("Tabla de division");
            Captura(tabla, resultante, condicion, x, dato, valor);
            Console.ReadKey();
        }
    }
}
