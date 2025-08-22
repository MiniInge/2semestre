using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P7.Manejando_Conjuntos__calificaciones_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            //inicializacion de variables y del HasSet
            int numero1 = 0;
            int numero2 = 0;
            int numero3 = 0;
            int numero4 = 0;
            HashSet<int> Conjunto1 = new HashSet<int>();
            HashSet<int> Conjunto2 = new HashSet<int>();
            HashSet<int> Conjunto3 = new HashSet<int>();
            HashSet<int> Conjunto4 = new HashSet<int>();

            do
            {
                for (int i = 0; i < 5; i++)//captura de datos
                {
                    Console.Write("Dame una calificacion 1-100 para el grupo A: ");
                    numero1 = int.Parse(Console.ReadLine());
                    Conjunto1.Add(numero1);
                }
                for (int i = 0; i < 6; i++)//captura de datos
                {
                    Console.Write("Dame una calificacion 1-100 para el grupo B: ");
                    numero2 = int.Parse(Console.ReadLine());
                    Conjunto2.Add(numero2);
                }
                for (int i = 0; i < 6; i++)//captura de datos
                {
                    Console.Write("Dame una calificacion 1-100 para el grupo C: ");
                    numero3 = int.Parse(Console.ReadLine());
                    Conjunto3.Add(numero3);
                }
                for (int i = 0; i < 7; i++)//captura de datos
                {
                    Console.Write("Dame una calificacion 1-100 para el grupo D: ");
                    numero4 = int.Parse(Console.ReadLine());
                    Conjunto4.Add(numero4);
                }
                //aqui hacemos los procesos con el HashSet
                HashSet<int> union = new HashSet<int>(Conjunto1);
                union.UnionWith(Conjunto3);
                HashSet<int> interseccion = new HashSet<int>(Conjunto2);
                interseccion.IntersectWith(Conjunto4);
                HashSet<int> diferencia = new HashSet<int>(Conjunto3);
                diferencia.ExceptWith(Conjunto2);
                HashSet<int> difSimetrica = new HashSet<int>(Conjunto4);
                difSimetrica.SymmetricExceptWith(Conjunto1);

                //aqui les establezco el formato que quiero
                Console.WriteLine("Union de conjuntos 1 al 3: ");
                Console.Write("{ ");
                foreach (int a in union)
                {
                    Console.Write("{0} ", a);
                }
                Console.WriteLine(" }");
                Console.Write("Interseccion de conjuntos 2 al 4: ");
                Console.Write("{ ");
                foreach (int b in interseccion)
                {
                    Console.Write("{0} ", b);
                }
                Console.WriteLine(" }");
                Console.Write("Diferencia de conjuntos 3 al 2: ");
                Console.Write("{ ");
                foreach (int c in diferencia)
                {
                    Console.Write("{0} ", c);
                }
                Console.WriteLine(" }");
                Console.Write("Diferencia asimetrica de conjuntos 4 al 1: ");
                Console.Write("{ ");
                foreach (int d in difSimetrica)
                {
                    Console.Write("{0} ", d);
                }
                Console.WriteLine(" }");
                //final del programa con el con la condicion del ciclo
                Console.WriteLine("Enter para salir o espacio para continuar...");
            } while (Console.ReadKey().Key != ConsoleKey.Enter);
        }
    }
}
