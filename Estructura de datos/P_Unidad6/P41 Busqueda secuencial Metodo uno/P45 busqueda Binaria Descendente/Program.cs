using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P45_busqueda_Binaria_Descendente
{
    internal class Program
    {
        static void ordenamiento()
        {
            float t=0;//variable local

            for (int i = 0; i < sueldos.Length - 1; i++)
            {
                for (int j = 0; j < sueldos.Length - 1; j++)
                {
                    if (t < sueldos[j])//Compara los elementos en las posiciones j y j+1 utilizando la función Compare para comparar cadenas de texto. Si el resultado de esta comparación es mayor que cero, significa que el elemento en la posición j es mayor que el elemento en la posición j+1.
                    {
                        t = sueldos[j + 1];//Se guarda el valor del elemento en la posición j+1en una variable temporal t
                        sueldos[j + 1] = sueldos[j];//Se copia el valor del elemento en la posición jen la posición j+1, lo que efectivamente intercambia los elementos.
                        sueldos[j] = t;// Luego, se copia el valor previamente guardado en la variable ten la posición j, completando el intercambio.
                    }
                }
            }
        }
        static void busquedaBi()
        {
            int li = 0, ls = sueldos.Length - 1, mitad;
            bool semaforo = false;
            int sitio = 0;

            while (li <= ls && semaforo != true)//si el ladoInicial es menor o igual al ladofinal y el semaforo es false entra
            {
                mitad = (li + ls) / 2;
                if (sueldos[mitad] == sBuscado)//el valor que se encuentra en la posicion de la mitad se compara con el valor que se quiere buscar
                {
                    sitio = mitad;
                    semaforo = true;
                }
                else
                {
                    if (sBuscado > mitad)//si el valor buscado no se encontro se hace la comparacion de si el buscado es mayor al sitio donde se encuntra li se mueve a la derecha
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
                Console.WriteLine("Se muestra el sueldo encontrado: {0}", sBuscado);
            }
            else
            {
                Console.WriteLine("Numero de control no fue encontrado...");
            }
        }

        static float[] sueldos = new float[2];
        static float sBuscado = 0;

        static void Main(string[] args)
        {
            Console.WriteLine("Coloque los sueldos:");//se capturan los datos
            for (int i = 0; i < sueldos.Length; i++)
            {
                Console.Write("Dame el sueldo {0}: ", i + 1);
                sueldos[i] = float.Parse(Console.ReadLine());
            }
            ordenamiento();//se ordenan los datos
            Console.WriteLine();

            Console.WriteLine("Mostramos los datos ordenados de forma descendente");//se imprimeel arreglo ordenado
            foreach (var element in sueldos)
            {
                Console.WriteLine(element);
            }
            Console.WriteLine();

            Console.Write("Pon el sueldo que quiere encontrar: ");
            sBuscado = float.Parse(Console.ReadLine());
            busquedaBi();//se hace la busqueda
            Console.ReadKey();
        }
    }
}
