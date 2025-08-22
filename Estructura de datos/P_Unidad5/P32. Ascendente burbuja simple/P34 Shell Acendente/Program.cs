using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P34_Shell_Acendente
{
    internal class Program
    {
        static int[] numeros = new int[30];//vector

        static void MetodoShell()//metodo de Shell
        {//variables locales
            int salto = 0;
            bool bandera = false;
            int aux = 0;
            //proceso aritmetico de este tipo de metodos
            salto = numeros.Length / 2;

            while (salto > 0)//si el salto es mayor entra al ciclo
            {
                bandera = true;//se le asigna verdadero para la siguiente condicion
                while (bandera != false)//si la bandera es diferente de falso entra
                {
                    bandera = false;//se le asigna falso por si entro a la condicion y no se reemplace
                    int contador = 0;
                    while (contador < (numeros.Length - salto))//si el contador del arreglo es menor al tamaño del arreglo menos salto
                    {
                        if (numeros[contador] > numeros[contador + salto])//si el valor donde se encuetre el contador sea mayor a la ubicacion de esta mas salto entrara
                        {
                            aux = numeros[contador + salto];//esta condicion se le asigna a la variable aux
                            numeros[contador + salto] = numeros[contador];//se reemplaza por la ubicacion del actual
                            numeros[contador] = aux;//el valor guardado se reemplazaen este lugar
                            bandera = false;
                        }
                        contador++;
                    }
                }
                salto = salto / 2;
            }
        }

        static void Imprimir()//se imprime los datos
        {
            Console.WriteLine("Vector ordenado en forma ascendente");
            int contador = 1;
            foreach (int i in numeros)
            {
                Console.WriteLine("Numero {0} es: {1}", contador++, i);
            }
        }

        static void Main(string[] args)
        {
            Console.Write("A continuacion vera numeros aleatorios siendo ordenados por el metodo Shellsort");

            Random random = new Random();//se inicializar el objeto para colocar los numeros aleatorios al vector
            for (int i = 0; i < numeros.Length; i++)
            {
                numeros[i] = random.Next(1, 100);
            }
            //se hace el llamado a los metodos
            Console.WriteLine();
            MetodoShell();
            Imprimir();

            Console.ReadKey();
        }
    }
}