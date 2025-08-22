using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P37_Radix_Corto
{
    internal class Program
    {
        //vector global
        public static int[] numemp = new int[15];

        static void Main(string[] args)
        {
            Console.WriteLine("Ingreso y acomodo de números de empleados\n");
            //se capturan los datos
            for (int i = 0; i < numemp.Length; i++)
            {
                Console.Write("Ingresa un número de empleado {0}: ", i + 1);
                numemp[i] = int.Parse(Console.ReadLine());
            }
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("\nNumeros ingresados: ");//imprime los datos como se insertaron
            for (int i = 0; i < numemp.Length; i++)
            {
                Console.WriteLine(numemp[i]);
            }
            Console.ReadKey();

            SorteoRaiz(numemp);//se llama al proceso para ordenar

            Console.WriteLine("\nNumeros ingresados ya ordenados: ");//impresion de los datos ordenadamente
            for (int i = 0; i < numemp.Length; i++)
            {
                Console.WriteLine(numemp[i]);
            }
            Console.ReadKey();
        }

        public static void SorteoRaiz(int[] numemp)
        {
            //declaracion de las variable y vector
            int i, j;
            int[] temp = new int[numemp.Length];
            //ciclo donde se hara un recorrido segun los bits totales del int 
            for (int shift = 31; shift > -1; --shift)
            {
                j = 0;

                for (i = 0; i < numemp.Length; ++i)//segun el tamaño del vector seguira el ciclo
                {
                    bool move = (numemp[i] << shift) >= 0;//se movera a la izquierda del vector mientras sea un valor mayor al 0

                    if (shift == 0 ? !move : move)//si una variable llamada shiftes igual a cero. Si es así, se evalúa otra condición ternaria: si movees falso, se ejecuta el bloque de código dentro del if, de lo contrario, se ejecuta el bloque de código dentro del else.
                    {
                        numemp[i - j] = numemp[i];//se asigna el valor en la posicion [i-j]
                    }
                    else
                    {
                        temp[j++] = numemp[i];//se le asigna en la posicion e incrementa
                    }
                }
                Array.Copy(temp, 0, numemp, numemp.Length - j, j);
            }
        }
    }
}
/*temp: Es el arreglo de origen desde el cual se copiarán los elementos.
0: Es el índice de inicio en el arreglo de origen desde donde se comenzará a copiar los elementos.
numemp: Es el arreglo de destino donde se copiarán los elementos.
numemp.Length - j: Es el índice de inicio en el arreglo de destino donde se comenzará a copiar los elementos. 
numemp.Lengthrepresenta la longitud total del arreglo numemp, y j es la cantidad de elementos que se han almacenado
j: Es la cantidad de elementos que se copiarán desde el arreglo de origen al arreglo de destino.*/