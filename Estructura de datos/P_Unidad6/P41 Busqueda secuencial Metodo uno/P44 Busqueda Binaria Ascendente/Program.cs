using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace P44_Busqueda_Binaria_Ascendente
{
    internal class Program
    {
        static void ordenamiento()
        {

            //declaracion de las variable y vector
            int i, j;
            int[] temp = new int[nControl.Length];
            //ciclo donde se hara un recorrido segun los bits totales del int 
            for (int shift = 31; shift > -1; --shift)
            {
                j = 0;

                for (i = 0; i < nControl.Length; ++i)//segun el tamaño del vector seguira el ciclo
                {
                    bool move = (nControl[i] << shift) >= 0;//se movera a la izquierda del vector mientras sea un valor mayor al 0

                    if (shift == 0 ? !move : move)//si una variable llamada shiftes igual a cero. Si es así, se evalúa otra condición ternaria: si movees falso, se ejecuta el bloque de código dentro del if, de lo contrario, se ejecuta el bloque de código dentro del else.
                    {
                        nControl[i - j] = nControl[i];//se asigna el valor en la posicion [i-j]
                    }
                    else
                    {
                        temp[j++] = nControl[i];//se le asigna en la posicion e incrementa
                    }
                }
                Array.Copy(temp, 0, nControl, nControl.Length - j, j);
            }

        }
        static void busquedaBi()
        {
            int li = 0, ls = nControl.Length - 1, mitad;
            bool semaforo = false;
            int sitio = 0;

            while (li <= ls && semaforo != true)//si el ladoInicial es menor o igual al ladofinal y el semaforo es false entra
            {
                mitad = (li + ls) / 2;
                if (nControl[mitad] == buscador)//el valor que se encuentra en la posicion de la mitad se compara con el valor que se quiere buscar
                {
                    sitio = mitad;
                    semaforo = true;
                }
                else
                {
                    if (buscador > nControl[mitad])//si el valor buscado no se encontro se hace la comparacion de si el buscado es mayor al sitio donde se encuntra li se mueve a la derecha
                    {
                        li = mitad + 1;
                    }
                    else//si no ls se mueve a la izquierda esto para reducir el espacio
                    {
                        ls = mitad - 1;
                    }
                }
            }
            if (semaforo == true)//si al momento de encontrar el valor el semaforo se encendio entra aqui
            {
                Console.WriteLine("Numero de control fue encontrado, No.Control: {0}", buscador);
            }
            else
            {
                Console.WriteLine("Numero de control no fue encontrado...");
            }
        }

        static int[] nControl = new int[5];
        static int buscador = 0;

        static void Main(string[] args)
        {
            Console.WriteLine("Coloque los numeros de control:");//se capturan los datos
            for (int i = 0; i < nControl.Length; i++)
            {
                Console.Write("Dame el numero de control {0}: ", i + 1);
                nControl[i] = int.Parse(Console.ReadLine());
            }
            ordenamiento();//se ordenan los datos
            Console.Write("Pon el numero de control que quiere encontrar: ");
            buscador = int.Parse(Console.ReadLine());
            busquedaBi();//se hace la busqueda

            Console.WriteLine();
            Console.WriteLine("Mostramos los datos ordenados de forma ascendente");//se imprimeel arreglo ordenado
            foreach (var element in nControl)
            {
                Console.WriteLine(element);
            }
            Console.ReadKey();
        }
    }
}