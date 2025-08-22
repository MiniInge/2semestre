using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P5_Matrices
{
    internal class Program
    {
        static void Main(string[] args)
        {
            do
            {
                Console.Clear();
                int[,] matriz = new int[2, 3];//matriz original
                int[,] matrizTraspuesta = new int[3, 2];//matriz para guardar la traspuesta

                for (int i = 0; i < 2; i++)//renglones
                {
                    for (int j = 0; j < 3; j++)//columas
                    {
                        Console.Write("Dame el {0},{1} numero: ", i + 1,j+1);
                        matriz[i, j] = int.Parse(Console.ReadLine());
                    }
                }
                
                //impresion de la matriz original
                Console.WriteLine("Matriz original: ");
                for (int i = 0; i < 2; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        Console.Write("\t{0}\t", matriz[i, j]);
                    }
                    Console.WriteLine(" ");
                }
                //aqui utilizamos especialmente un for anidado para hacer la traspuesta
                for (int i = 0; i < 2; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        matrizTraspuesta[j, i] = matriz[i, j];
                    }
                }
                Console.WriteLine("Matriz Traspuesta: ");
                // Imprimir la matriz traspuesta
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 2; j++)
                    {
                        Console.Write("\t{0}\t",matrizTraspuesta[i, j]);
                    }
                    Console.WriteLine();
                }
                Console.WriteLine("Presiona enter para salir o Presiona espacio para salir...");
            } while (Console.ReadKey().Key != ConsoleKey.Enter);
        }
    }
}
