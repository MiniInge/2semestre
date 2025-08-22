using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P36_Quick_Sort
{
    internal class Program
    {
        static int[] numeros = new int[25];//vector

        static void quicksort(int primero,int ultimo)//metodo con recursividad
        {
            //algunas variables locales
            int i, j, central;
            int pivote, temp;

            central=(primero+ultimo)/2;//sacamos el valor centrar el arreglo
            pivote = numeros[central];//el valor que se encuentra en esa posicion se copia en pivote
            i=primero; j=ultimo;

            do
            {
                //en estos dos while lo que se busca es una posicion donde los numeros a la izquiera "i" y derecha"j"
                //se vayan comparando con el valor pivote mientras que la condicion se cumpla seguira incrementado o decrementando
                //segun cada ciclo para encontrar esos valores para comparar
                while (numeros[i] < pivote) { i++; }
                while (numeros[j] > pivote) { j--; }
                if (i <= j)//en este if esos valores se comparan si cumple la condicion reemplazara las ubicaciones de los valores
                {//lo que esta en "i" se copia luego lo que esta en "j" se pone en la posicion "i" y vice versa en la "j" del dato copiado
                    temp = numeros[i];
                    numeros[i] = numeros[j];
                    numeros[j] = temp;
                    //se mueven las posiciones para rompe con la condicion
                    i++;
                    j--;
                }
            } while (i<=j);
            if (primero < j)//si 0 es menor a la posicion guardada de "j" entra
            {
                quicksort(primero, j);//se remplaza el valor de ultimo al hacer la recursividad
            }
            if (i < ultimo)//si la posicion guardada de "i" es menor al tamaño del vector entra
            {
                quicksort(i,ultimo);//se remplaza el valor de primero al hacer la recursividad
            }
        }

        static void mostrar()//metodo mostrando el arreglo
        {
            for(int i = 0; i < numeros.Length; i++)
            {
                Console.WriteLine(numeros[i]);
            }
        }

        static void Main(string[] args)
        {
            Console.Write("A continuacion vera numeros aleatorios siendo ordenados por el metodo Quick Sort");

            Random random = new Random();//se inicializar el objeto para colocar los numeros aleatorios al vector
            for (int i = 0; i < numeros.Length; i++)
            {
                numeros[i] = random.Next(-100, 100);
            }
            //se hace el llamado a los metodos
            Console.WriteLine();
            quicksort(0, numeros.Length - 1);//se mandan como datos numericos la primera y ultima posicion
            Console.WriteLine("Impresion de los datos:");
            mostrar();
            Console.ReadKey();
        }
    }
}