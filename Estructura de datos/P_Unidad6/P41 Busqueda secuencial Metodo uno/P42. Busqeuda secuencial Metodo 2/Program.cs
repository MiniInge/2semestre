using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P42.Busqeuda_secuencial_Metodo_2
{
    internal class Program
    {
        //inicializacion de las variables globales
        static float[] sueldos = new float[20];
        static float sEmpleado = 0;
        static void buscador()//metodo buscar
        {//variables locales
            int contador = 0;
            bool semaforo = true;
            while (semaforo != false && contador < sueldos.Length)//condicion para entrar que sea verdadero y que contador no tenga el mismo tamaño que el arreglo
            {
                if (sEmpleado == sueldos[contador])//se comparan los datos
                {
                    Console.WriteLine();
                    Console.WriteLine("Sueldo encontrado: {0}", sEmpleado);
                    semaforo = false;//se le asigan este valor para que no muestre el mensaje de error
                }
                contador++;//controlamos el ciloc
            }
            if (semaforo == true)//si no encontro el valor muestra el siguiente mensaje
            {
                Console.WriteLine();
                Console.WriteLine("Valor no encontrado...");
            }
            Console.WriteLine();
            Console.WriteLine("Mostrando todos los sueldos");
            impresion();//llamamos al otro metodo
        }

        static void impresion()//impresion del arreglo
        {
            for (int i = 0; i < sueldos.Length; i++)
            {
                Console.WriteLine("Sueldo {0} es: {1}", i + 1, sueldos[i]);
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Captura los sueldos de los empleados");//se captura los datos en el arreglo
            for (int i = 0; i < sueldos.Length; i++)
            {
                Console.Write("Sueldo del empleado {0}: ", i+1);
                sueldos[i] = float.Parse(Console.ReadLine());
            }
            Console.Write("Escribe el suedo de que busca: ");//se solicita el valor que se quiere buscar
            sEmpleado = float.Parse(Console.ReadLine());
            buscador();//se llama el metodo correspondiente
            Console.ReadKey();
        }
    }
}