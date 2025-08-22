using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P35_Radix_método_largo
{
    internal class Program
    {
        static int[] numeros = new int[30];//vector
        static List<List<int>> urna = new List<List<int>>();//lista dinamica
        static int tamano = 0;

        static void MetodoRadix()
        {
            // Inicializa las listas en urna
            for (int i = 0; i < 10; i++)
            {
                urna.Add(new List<int>());
            }

            for (int i = 0; i < tamano; i++)
            {
                for (int j = 0; j < numeros.Length; j++)
                {
                    int digito = (int)(numeros[j] % Math.Pow(10, i + 1) / Math.Pow(10, i));//devuelve la base elevada al exponente y la guarda en digitos
                    urna[digito].Add(numeros[j]);//lee lo que se tiene en el arreglo llamado dato y guardalo en la lista llamada digitos en la posicion digito
                }

                int indice = 0;
                for (int x = 0; x < urna.Count; x++)
                {
                    List<int> aux = urna[x];//creando una lista llamada aux y a su vez copiando lo que se genero y guardo en la lista digitud
                    for (int y = 0; y < aux.Count; y++)
                    {
                        numeros[indice++] = aux[y];//copiando los resultados finales de la lista aux el arreglo llamado numeros
                    }
                }
                LimpiarCodigo();
            }
            MostrarDatosOrdenadas();
        }
        static void LimpiarCodigo()//metodo para limpiar
        {
            for (int k = 0; k < urna.Count; k++)
            {
                urna[k].Clear();
            }
        }

        static void MostrarDatosOrdenadas()//metodo para imprimir
        {
            Console.WriteLine();
            Console.WriteLine("Los numeros ordenados son");
            for (int i = 0; i < numeros.Length; i++)
            {
                Console.Write(numeros[i]+"\n");
            }
        }


        static void Main(string[] args)
        {
            Console.Write("A continuacion vera numeros aleatorios siendo ordenados por el metodo Radixlong");

            Random random = new Random();//se inicializar el objeto para colocar los numeros aleatorios al vector
            for (int i = 0; i < numeros.Length; i++)
            {
                numeros[i] = random.Next(1, 100);
                if (tamano < numeros[i].ToString().Length)//obteniendo el numero maximo de digitos que tiene el valor
                {
                    tamano = numeros[i].ToString().Length;//guardando el numero maximo de digitos
                }
            }
            //se hace el llamado a los metodos
            Console.WriteLine();
            MetodoRadix();

            Console.ReadKey();
        }
    }
}