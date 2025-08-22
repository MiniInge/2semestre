using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prueba_y_error
{
    internal class Program
    {
        //declaracion de variables
        static int[] numEmpleados = new int[35];
        static int[] aux = new int[35];
        static int[] comp = new int[35];
        static int tamañoTabla = 35;

        static void Main(string[] args)
        {
            LlenadoMatriculaAleatorio();
            MostrarMatriculas();
            AritmeticaModular();
            MostrarTablaHash();
            Console.WriteLine("\nAplicando Metodo de Hash Mitad al Cuadrado:");
            HashMitadCuadrado();
            MostrarDatos();
            BusquedaNumero();
            Console.ReadKey();
        }

        static void LlenadoMatriculaAleatorio()//captura de datos
        {
            Random rnd = new Random();
            for (int i = 0; i < numEmpleados.Length; i++)
            {
                numEmpleados[i] = rnd.Next(100, 200);
            }
        }

        static void MostrarMatriculas()
        {
            Console.WriteLine("Mostrando Matriculas:");
            for (int i = 0; i < numEmpleados.Length; i++)
            {
                Console.WriteLine("Matricula {0}: {1}", i + 1, numEmpleados[i]);
            }
        }

        static void AritmeticaModular()
        {
            for (int i = 0; i < numEmpleados.Length; i++)
            {
                int indice = (numEmpleados[i] % aux.Length);//se saca el residuo de la cantidad que se encuentra en la posicion y se le asigna a indice

                while (aux[indice] != 0)//si existe un valor en la posicion del arreglo entrara a la condicion
                {
                    indice = (indice + 1) % aux.Length;//si el índice alcanza el final del arreglo, vuelve al principio, permitiendo una búsqueda circular.
                }
                aux[indice] = numEmpleados[i];
                comp[indice] = numEmpleados[i];
            }
        }

        static void MostrarTablaHash()
        {
            Console.WriteLine("\nTabla Hash Aritmetica Modular:");
            for (int i = 0; i < tamañoTabla; i++)
            {
                Console.WriteLine($"Indice {i}: {aux[i]}");
            }
        }

        static void HashMitadCuadrado()
        {
            int Num = numEmpleados.Length;
            int[] reorganizedNúmeros = new int[Num];
            Array.Copy(numEmpleados, reorganizedNúmeros, Num);//copiamos el arreglo

            for (int i = 0; i < Num; i++)
            {
                int guardado = (int)Math.Pow(numEmpleados[i], 2) + 1;
                string cadena = guardado.ToString();
                // Calcula el índice tomando los dos dígitos centrales
                int centro = cadena.Length / 2;
                string exponencial = cadena.Substring(centro - 1, 2);
                int numero = int.Parse(exponencial);
                // Utiliza el índice calculado para reorganizar el número en el arreglo
                reorganizedNúmeros[numero % Num] = numEmpleados[i];

            }
            // Copia los números reorganizados de vuelta al arreglo original
            Array.Copy(reorganizedNúmeros, numEmpleados, Num);
        }

        static void MostrarDatos()
        {
            Console.WriteLine("\nNumeros del arreglo reorganizado Hash Mitad al Cuadrado:");
            for (int k = 0; k < numEmpleados.Length; k++)
            {
                Console.WriteLine($"Numero {k + 1}: {numEmpleados[k]}");
            }
        }

        static void BusquedaNumero()
        {
            //declaracion de variables locales
            int buscada, indice, INDEX = 0;
            do
            {
                // Solicita al usuario que ingrese el número de empleado que desea encontrar
                Console.Write("\nIngresa el numeros de empleado que quieres encontrar,salir con -1: ");
                buscada = int.Parse(Console.ReadLine());
                // Verifica si el usuario no ha decidido salir
                if (buscada != -1)
                {        
                    // Calcula el índice utilizando la función de hash (Aritmética Modular)
                    indice = buscada % numEmpleados.Length;
                    // Verifica si el número está en el índice calculado
                    if (numEmpleados[indice] == buscada)
                    {
                        Console.WriteLine($"\nEl numero {buscada} se encuentra en la posición {indice + 1} Aritmetica Modular");
                    }
                    else
                    {
                        // Inicializa INDEX para la búsqueda lineal en el caso de colisiones
                        INDEX = (indice + 1) % numEmpleados.Length;
                        // Búsqueda lineal si el número no está en el índice calculado
                        while (INDEX != indice && (numEmpleados[INDEX] != buscada && numEmpleados[INDEX] != 0))
                        {
                            INDEX = (INDEX + 1) % numEmpleados.Length;
                        }
                        // Resultado de la búsqueda lineal
                        if (numEmpleados[INDEX] == buscada)
                        {
                            Console.WriteLine($"\nEl numero {buscada} está en la posición {INDEX + 1} Hash Mitad al Cuadrado");
                        }
                        else
                        {
                            Console.WriteLine($"\nEl numero {buscada} no se encuentra en el arreglo hash cuadrado.");
                        }
                    }
                }
            } while (buscada != -1);
        }
    }
}