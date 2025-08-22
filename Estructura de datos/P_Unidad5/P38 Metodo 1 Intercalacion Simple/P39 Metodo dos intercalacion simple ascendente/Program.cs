using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P39_Metodo_dos_intercalacion_simple_ascendente
{
    internal class Program
    {
        static void Quicksort1(int primero, int ultimo)//metodo recursivo 1
        {
            int i, j, central;
            int pivote, temp;

            central = (primero + ultimo) / 2;//sacamos el valor centrar el arreglo
            pivote = almacen1[central];//el valor que se encuentra en esa posicion se copia en pivote
            i = primero; j = ultimo;

            do
            {
                //en estos dos while lo que se busca es una posicion donde los numeros a la izquiera "i" y derecha"j"
                //se vayan comparando con el valor pivote mientras que la condicion se cumpla seguira incrementado o decrementando
                //segun cada ciclo para encontrar esos valores para comparar
                while (almacen1[i] < pivote) { i++; }
                while (almacen1[j] > pivote) { j--; }

                if (i <= j)//en este if esos valores se comparan si cumple la condicion reemplazara las ubicaciones de los valores
                {//lo que esta en "i" se copia luego lo que esta en "j" se pone en la posicion "i" y vice versa en la "j" del dato copiado
                    temp = almacen1[i];
                    almacen1[i] = almacen1[j];
                    almacen1[j] = temp;
                    i++;
                    j--;
                }
            } while (i <= j);

            if (primero < j)
            {
                Quicksort1(primero, j);//se remplaza el valor de ultimo al hacer la recursividad
            }

            if (i < ultimo)
            {
                Quicksort1(i, ultimo);//se remplaza el valor de primero al hacer la recursividad
            }
        }

        static void Quicksort2(int primero, int ultimo)//metodo recursivo 2
        {
            int i, j, central;
            int pivote, temp;

            central = (primero + ultimo) / 2;//sacamos el valor centrar el arreglo
            pivote = almacen2[central];//el valor que se encuentra en esa posicion se copia en pivote
            i = primero; j = ultimo;

            do
            {
                //en estos dos while lo que se busca es una posicion donde los numeros a la izquiera "i" y derecha"j"
                //se vayan comparando con el valor pivote mientras que la condicion se cumpla seguira incrementado o decrementando
                //segun cada ciclo para encontrar esos valores para comparar
                while (almacen2[i] < pivote) { i++; }
                while (almacen2[j] > pivote) { j--; }

                if (i <= j)//en este if esos valores se comparan si cumple la condicion reemplazara las ubicaciones de los valores
                {//lo que esta en "i" se copia luego lo que esta en "j" se pone en la posicion "i" y vice versa en la "j" del dato copiado
                    temp = almacen2[i];
                    almacen2[i] = almacen2[j];
                    almacen2[j] = temp;
                    i++;
                    j--;
                }
            } while (i <= j);

            if (primero < j)//si 0 es menor a la posicion guardada de "j" entra
            {
                Quicksort2(primero, j);
            }

            if (i < ultimo)//si la posicion guardada de "i" es menor al tamaño del vector entra
            {
                Quicksort2(i, ultimo);//se remplaza el valor de primero al hacer la recursividad
            }
        }

        static void Almacenamiento()
        {
            int i = 0, j = 0, k = 0;//variable local

            while (i < almacen1.Length && j < almacen2.Length)//condicion para salir hasta que "i" y "j" lleguen al tamaño de los arreglos
            {
                if (almacen1[i] <= almacen2[j])//si valor del arreglo1 en la posicion dada es menor al arreglo2 entra
                {
                    almacen3[k] = almacen1[i];//se almacena en el tercer arreglo el valor del arreglo1
                    i++;
                }
                else
                {
                    almacen3[k] = almacen2[j];//se almacena en el tercer arreglo el valor del arreglo2
                    j++;
                }
                k++;
            }

            if (i == almacen1.Length)//si nuestro contador "i" es del mismo tamaño que el arreglo1 entra
            {
                for (int p = j; p < almacen2.Length; p++)//
                {
                    almacen3[k] = almacen2[p];//si se paso lo que hay en el arreglo 1, se copea todo lo del arreglo2
                    k++;
                }
            }
            else//de lo contrario se copea todo lo del arreglo1
            {
                for (int p = i; p < almacen1.Length; p++)
                {
                    almacen3[k] = almacen1[p];
                    k++;
                }
            }
        }

        static void Captura()//captura de los datos en los arreglos
        {
            Console.WriteLine("Ingreso de números de calificaciones\n");
            Console.WriteLine("Calificaciones para el primer almacen con un tamaño de 10");
            for (int x = 0; x < almacen1.Length; x++)
            {
                Console.Write("Dame la calificacion {0}: ", x + 1);
                almacen1[x] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Calificaciones para el segundo almacen con un tamaño de 15");
            for (int y = 0; y < almacen2.Length; y++)
            {
                Console.Write("Dame la calificacion {0}: ", y + 1);
                almacen2[y] = int.Parse(Console.ReadLine());
            }
        }

        static void Impresion()//impresion de los datos
        {
            int contador = 1;
            foreach (int elemento in almacen3)
            {
                Console.WriteLine("Calificacion No.{0} es: {1}", contador++, elemento);
            }
        }
        //variables globares inicializadas
        static int[] almacen1 = new int[10];
        static int[] almacen2 = new int[15];
        static int[] almacen3 = new int[25];

        static void Main(string[] args)
        {
            //se llaman los metodos
            Captura();
            Quicksort1(0, almacen1.Length - 1);
            Quicksort2(0, almacen2.Length - 1);
            Console.Clear();
            Console.WriteLine();
            Almacenamiento();
            Impresion();
        }
    }
}