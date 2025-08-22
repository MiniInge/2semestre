using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P32.Ascendente_burbuja_simple
{
    internal class Program
    {
        static void insercion()//se van capturando los valores
        {

            for (int i = 0; i < apodos.Length; i++)
            {
                Console.Write("Coloque apodo {0}: ",i+1);
                apodo = Console.ReadLine();
                apodos[i] = apodo;
            }

            BurbujaSimple();
        }
        static void BurbujaSimple()//se hace el metodo de burbuja
        {
            string t;//variable local

            for (int i = 0; i < apodos.Length - 1; i++)
            {
                for (int j = 0; j < apodos.Length - 1; j++)
                {
                    if (string.Compare(apodos[j], apodos[j+1])>0)//Compara los elementos en las posiciones j y j+1 utilizando la función Compare para comparar cadenas de texto. Si el resultado de esta comparación es mayor que cero, significa que el elemento en la posición j es mayor que el elemento en la posición j+1.
                    {
                        t = apodos[j+1];//Se guarda el valor del elemento en la posición j+1en una variable temporal t
                        apodos[j+1]= apodos[j];//Se copia el valor del elemento en la posición jen la posición j+1, lo que efectivamente intercambia los elementos.
                        apodos[j]= t;// Luego, se copia el valor previamente guardado en la variable ten la posición j, completando el intercambio.
                    }
                }
            }
        }
        static void MostrarAscendente()//se imprime los datos
        {
            Console.WriteLine("Apodos de forma Ascendente:");
            for (int i = 0; i < apodos.Length; i++)
            {
                Console.WriteLine("Apodo {0}: {1}",i+1,apodos[i]);
            }
            Console.ReadKey();

        }

        //variables globales
        static string apodo = "";
        static string[] apodos = new string[15];

        static void Main(string[] args)
        {
            int menu = 0;//variable local
            do
            {
                Console.Clear();//menu
                Console.Write("1)Insertar apodos\n2)Mostrar los datos\n3)Salir: ");
                menu = int.Parse(Console.ReadLine());

                switch (menu)
                {
                    case 1:
                        insercion();//se llama al metodo

                        break;
                    case 2:
                        MostrarAscendente();//se llama al metodo

                        break;
                    case 3:
                        Console.WriteLine("Adios...");
                        break;
                    default:
                        Console.WriteLine("Opcion no valida vuelvelo a intentar...");
                        break;
                }
            } while (menu != 3);
        }
    }
}