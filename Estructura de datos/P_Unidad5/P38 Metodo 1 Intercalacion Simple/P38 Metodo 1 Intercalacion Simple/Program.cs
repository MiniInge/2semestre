using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P38_Metodo_1_Intercalacion_Simple
{
    internal class Program
    {
        static int[] vector = new int[20];
        static void Main(string[] args)
        {
            int calificacion;
            Console.WriteLine("Ingreso y acomodo de números de empleados\n");//capturamos datos
            for (int i = 0; i < vector.Length; i++)
            {
                Console.Write("Dame la calificacion {0}: ", i + 1);
                calificacion = int.Parse(Console.ReadLine());
                vector[i] = calificacion;
            }
            Console.WriteLine("RESULTADOS:");
            MSimple();
            for (int j = 0; j < vector.Length; j++)
            {
                Console.WriteLine(vector[j]);
            }
            Console.ReadKey();
        }

        static void MSimple()
        {
            int i, j, izq, der, mitad, aux;//inicializamos las variables
            for (i = 1; i <= vector.Length - 1; i++)
            {
                aux = vector[i];//en aux se le asigna el valor de la posicion actual
                izq = 0;
                der = i - 1; 
                while (izq <= der)//se compara si izquierda es menor o igual a la derecha entra y podra hacer lo que esta dentro del while
                {
                    mitad = (izq + der) / 2;
                    if (aux >= vector[mitad])//si aux es menor a la posicion de la mitad del vector
                    {
                        der = mitad - 1;//se mueve hacia la izquirda
                    }
                    else
                    {
                        izq = mitad + 1;//se mueve hacia la derecha
                    }
                }
                j = i - 1;//la posicion de j es asignada
                while (j >= izq)//si j es mayor a la posicion izquierda entra
                {
                    vector[j + 1] = vector[j];//lo que se ubica en j se le coloca en j+1
                    j--;//se decrementa
                }
                vector[izq] = aux;//el valor se le asigna a la posicion de la izquierda
            }
        }
    }
}