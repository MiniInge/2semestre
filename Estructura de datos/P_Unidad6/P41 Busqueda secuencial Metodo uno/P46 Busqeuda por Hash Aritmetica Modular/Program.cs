using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P46_Busqeuda_por_Hash_Aritmetica_Modular
{
    internal class Program
    {
        static int[] matriculas = new int[10];
        static int[] aux = new int[10];

        static void Main(string[] args)
        {
            LlenadoMatriculaAleatorio();
            MostrarMatriculas();

            AritmeticaModular();

            BuscarMatricula();
            Console.ReadKey();
        }

        static void LlenadoMatriculaAleatorio()//se llenan el arreglo
        {
            Random rnd = new Random();
            for (int i = 0; i < matriculas.Length; i++)
            {
                matriculas[i] = rnd.Next(1, 1000);
            }
        }

        static void MostrarMatriculas()//se muestra el arreglo con sus valores
        {
            Console.WriteLine("Mostrando Matriculas:");
            for (int i = 0; i < matriculas.Length; i++)
            {
                Console.WriteLine("Matricula {0}: {1}", i + 1, matriculas[i]);
            }
        }

        static void AritmeticaModular()
        {
            for (int i = 0; i < matriculas.Length; i++)
            {
                int indice = (matriculas[i] % aux.Length);//se saca el residuo de la cantidad que se encuentra en la posicion y se le asigna a indice

                // Manejo de colisiones usando exploración lineal
                while (aux[indice] != 0)//si existe un valor en la posicion del arreglo entrara a la condicion
                {
                    indice = (indice + 1) % aux.Length;//si el índice alcanza el final del arreglo, vuelve al principio, permitiendo una búsqueda circular.
                }

                aux[indice] = matriculas[i];
            }
        }

        static void BuscarMatricula()
        {
            int buscado, indice, INDICE;//variables locales

            Console.WriteLine("\nMostrando el arreglo con aritmética modular:");
            for (int j = 0; j < aux.Length; j++)
            {
                Console.WriteLine("Matricula {0}: {1}", j + 1, aux[j]);
            }

            Console.Write("\nColoca la matricula que quieres encontrar: ");
            buscado = int.Parse(Console.ReadLine());
            indice = (buscado % aux.Length);//se saca el residuo para tratar de encontrarlo

            if (aux[indice] == buscado)//si en el nuevo arreglo ubicada en la nueva posicion se encuentra el valor pedido entrara
            {
                Console.WriteLine("\nLa matricula {0} se ubica en la posición {1}", buscado, indice + 1);
            }
            else
            {
                INDICE = indice + 1;
                while (INDICE <= matriculas.Length && aux[INDICE] != buscado && aux[INDICE] != 0 && INDICE != indice)
                {
                    //asegura que el índice no excede el tamaño del arreglo,Comprueba si el valor almacenado en la
                    //posición INDICE no es igual a la matrícula que estamos buscando, tambien busca que en la posicion
                    //no este vacia y que INDICE sea diferente a indice para no entrar en un bucle
                    INDICE = (INDICE + 1) % aux.Length;
                }
                if (aux[INDICE] == buscado)// si con la nueva posicion se encuentra el valor buscado entrara
                {
                    Console.WriteLine("\nLa matricula {0} está en la posición {1}", buscado, INDICE + 1);
                }
                else
                {
                    Console.WriteLine("\nLa matricula {0} no está en el arreglo", buscado);
                }
            }
        }
    }
}