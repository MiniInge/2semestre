using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P40_Mezcla_ascendente
{
    internal class Program
    {
        static void relleno()//metodo donde almacenamos 30 numeros aleatorios
        {
            Random aleatorio = new Random();
            for (int i = 0; i < bodegaNum.Length; i++)
            {
                bodegaNum[i] = aleatorio.Next(1,100);
            }
        }
        static void acomodo()
        {//primero se muestra los datos capturados
            Console.WriteLine("Impresion de los datos antes de ser acomodados\n");
            for (int i = 0; i < bodegaNum.Length; i++)
            {
                Console.WriteLine(bodegaNum[i]);
            }
            Console.WriteLine();
            mezcla(0, bodegaNum.Length - 1);
            Console.Write("Presiona enter para verlo ordenado...");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("Impresion de los datos acomodados\n");
            foreach (int i in bodegaNum)
            {
                Console.WriteLine(i);
            }
        }
        static void mezcla(int inicio, int final)
        {

            if (inicio == final)//si el inicio y el final son iguales se regresa
            {
                return;
            }
            int mitad = (inicio + final) / 2;//sacamos la mitas
            mezcla(inicio, mitad);
            mezcla(mitad + 1, final);

            int[] aux = Merge(bodegaNum, inicio, mitad, mitad + 1, final);//se guarda el arreglo resultante
            Array.Copy(aux, 0, bodegaNum, inicio, aux.Length);//se copia el arreglo
        }
        static int[] Merge(int[] arreglo, int In1, int Fi1, int In2, int Fi2)
        {
            int posicionA = In1;//la posicion A es el inicio1
            int posicionB = In2;//la posicion B es el inicio2
            int[] Mezclado = new int[Fi1 - In1 + Fi2 - In2 + 2];//se busca el tamaño del vector 

            for (int i = 0; i < Mezclado.Length; i++)
            {
                if (posicionB != Mezclado.Length)//si la posicion B es diferente al tamaño del vector
                {
                    if (posicionA > Fi1 && posicionB <= Fi2)//entrara a la condicion mientras que cada posicion llege a la Fi
                    {
                        Mezclado[i] = arreglo[posicionB];
                        posicionB++;
                    }
                    if(posicionB> Fi2&&posicionA <= Fi1)//la misma condicion que la anterior pero Fi estan cambiadas esto para cubrir los datos
                    {
                        Mezclado[i] = arreglo[posicionA];
                        posicionA++;
                    }
                    if(posicionA<= Fi1 && posicionB <= Fi2)//vemos si hay algun espacio en A o en B
                    {
                        if (arreglo[posicionB] <= arreglo[posicionA])//si A es mayor entra
                        {
                            Mezclado[i] = arreglo[posicionB];//se almacena los ultimos datos de B
                            posicionB++;
                        }
                        else
                        {
                            Mezclado[i] = arreglo[posicionA];//se almacena los ultimos datos de A
                            posicionA++;
                        }
                    }
                }
                else
                {
                    if (posicionA <= Fi1)
                    {
                        Mezclado[i] = arreglo[posicionA];
                        posicionA++;
                    }
                }
            }
            return Mezclado;
        }
        //vector global
        static int[] bodegaNum = new int[30];

        static void Main(string[] args)
        {
            relleno();
            acomodo();
            Console.ReadKey();
        }
    }
}
