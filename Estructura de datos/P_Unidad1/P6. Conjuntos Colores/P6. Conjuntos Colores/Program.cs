using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P6.Conjuntos_Colores
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //inicializamos las variables y el HashSet
            string colores1 = " ";
            string colores2 = " ";
            HashSet<string> Conjunto1 = new HashSet<string>();
            HashSet<string> Conjunto2 = new HashSet<string>();

            Program ob = new Program();//objeto de la clase program
            do
            {
                for (int i = 0; i < 7; i++)//captura de datos
                {
                    Console.Write("Dime un color para el grupo A: ");
                    colores1 = Console.ReadLine();
                    Conjunto1.Add(colores1);
                }
                for (int i = 0; i < 6; i++)//captura de datos
                {
                    Console.Write("Dime un color para el grupo B: ");
                    colores2 = Console.ReadLine();
                    Conjunto2.Add(colores2);
                }
                //hacemos los procesos con los HashSet
                HashSet<string> union = new HashSet<string>(Conjunto1);
                union.UnionWith(Conjunto2);
                HashSet<string> interseccion = new HashSet<string>(Conjunto2);
                interseccion.IntersectWith(Conjunto1);
                HashSet<string> diferencia = new HashSet<string>(Conjunto1);
                diferencia.ExceptWith(Conjunto2);
                HashSet<string> difSimetrica = new HashSet<string>(Conjunto2);
                difSimetrica.SymmetricExceptWith(Conjunto1);
                ob.Imprimir(union, interseccion, diferencia, difSimetrica);
                //condicion para el ciclo
                Console.WriteLine("Enter para salir o espacio para continuar...");
            } while (Console.ReadKey().Key != ConsoleKey.Enter);
        }
        //metodos para imprimir
        void Imprimir(HashSet<string> comb1, HashSet<string> comb2, HashSet<string> comb3, HashSet<string> comb4)
        {
            //aqui les establezco el formato que quiero
            Console.WriteLine("Union de conjuntos 1 al 2: ");
            Console.Write("{ ");
            foreach (string a in comb1)
            {
                Console.Write("{0} ", a);
            }
            Console.WriteLine(" }");
            Console.Write("Interseccion de conjuntos 2 al 1: ");
            Console.Write("{ ");
            foreach (string b in comb2)
            {
                Console.Write("{0} ", b);
            }
            Console.WriteLine(" }");
            Console.Write("Diferencia de conjuntos 1 al 2: ");
            Console.Write("{ ");
            foreach (string c in comb3)
            {
                Console.Write("{0} ", c);
            }
            Console.WriteLine(" }");
            Console.Write("Diferencia asimetrica de conjuntos 2 al 1: ");
            Console.Write("{ ");
            foreach (string d in comb4)
            {
                Console.Write("{0} ", d);
            }
            Console.WriteLine(" }");
        }
    }
}