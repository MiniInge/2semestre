using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P33.Descendente_burbuja_optimizada
{
    internal class Program
    {
        static void insercion()//se van capturando los valores
        {

            for (int i = 0; i < Calificaciones.Length; i++)
            {
                Console.Write("Coloque calificacion {0}: ", i + 1);
                calificacion = int.Parse(Console.ReadLine());
                Calificaciones[i] = calificacion;
            }

            BurbujaSimple();
        }
        static void BurbujaSimple()//se hace el metodo de burbuja
        {
            //variables locales
            int t;
            int contador = 0;
            bool botton = true;

            do
            {
                contador++;
                botton = true;

                for (int j = 0; j < Calificaciones.Length - 1; j++)
                {
                    if (Calificaciones[j] < Calificaciones[j + 1])//Compara los elementos en las posiciones j y j+1 utilizando la función Compare para comparar cadenas de texto. Si el resultado de esta comparación es menor que cero, significa que el elemento en la posición j es menor que el elemento en la posición j+1.
                    {
                        botton = false;
                        t = Calificaciones[j + 1];//Se guarda el valor del elemento en la posición j+1 en una variable temporal t
                        Calificaciones[j + 1] = Calificaciones[j];//Se copia el valor del elemento en la posición j en la posición j+1, lo que efectivamente intercambia los elementos.
                        Calificaciones[j] = t;// Luego, se copia el valor previamente guardado en la variable ten la posición j, completando el intercambio.
                    }
                }
            } while (contador < Calificaciones.Length && botton != true);//se ocupa el contador y el valor booleano para ayudarno en controlar mejor el ciclo ya que lo que queremos orden bien
        }//basicamente la condicion dice mientras que contador sea menor que el arreglo y el botton sea diferente de verdadero sigue en el ciclo
        
        static void MostrarAscendente()//se imprime los datos
        {
            Console.WriteLine("Apodos de forma Descendente:");
            for (int i = 0; i < Calificaciones.Length; i++)
            {
                Console.WriteLine("Apodo {0}: {1}", i + 1, Calificaciones[i]);
            }
            Console.ReadKey();
        }
        //variables globales
        static int calificacion = 0;
        static int[] Calificaciones = new int[15];

        static void Main(string[] args)
        {
            int menu = 0;//variable local
            do
            {
                Console.Clear();//menu
                Console.Write("1)Insertar Calificaciones\n2)Mostrar los datos\n3)Salir\nElije una opcion: ");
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