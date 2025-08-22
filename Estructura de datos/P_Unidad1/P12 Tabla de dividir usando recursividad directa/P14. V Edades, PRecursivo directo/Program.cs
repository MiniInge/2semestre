using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace P14.V_Edades__PRecursivo_directo
{
    internal class Program
    {
        static void captura(int x,int suma,int op,int[]Ed)//primer proceso de captura
        {
            if (op == 1)//condicion para seguir o romper el ciclo
            {
                Console.Write("Escribe una edad: ");
                Ed[x]=int.Parse(Console.ReadLine());
                proceso(x, suma, op, Ed);//llamamos al segundo metodo
            }
            else
            {//aqui imprimmimos los datos ya capturados y procesados
                Console.WriteLine("Las edades almacenadas son: ");
                for(int xy=0; xy<x; xy++)
                {
                    Console.WriteLine("{0}", Ed[xy]);
                }
                Console.WriteLine("La suma es de: {0}",suma);
            }
        }
        static void proceso(int x, int suma, int op, int[] Ed)//en este proceso que ejecuta la recursividad directa
        {
            suma = suma + Ed[x];//sumamos las edad
            x++;//contador
            Console.WriteLine("otra edad (\t1.si\t2.no\t): ");//pregunta para el ciclo
            op=int.Parse(Console.ReadLine());
            captura(x, suma, op, Ed);//llamamos el primer metodo
        }

        static void Main(string[] args)
        {
            //inicializamos un vecctor y las variables necesarias
            int[] Ed=new int[100];
            int x=0, suma = 0, op = 1;
            captura(x, suma, op,Ed);//proceso recursivo directo
            Console.ReadKey();
        }
    }
}