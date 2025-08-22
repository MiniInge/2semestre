using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P3_Manejo_de_arreglos_unidimensionales
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Declaración de variables
            int calificacion = 0;
            float suma = 0;
            double promedio_final = 0;
            string nombre = " ";

            do
            {
                Console.Clear();
                //Declaración de vector
                string[] nombres = new string[5];
                int[] calificaciones = new int[5];

                for (int i = 0; i < nombres.Length; i++)
                {

                    Console.Write("Nombre del estudiante {0}: ", i + 1);
                    nombre = Console.ReadLine();

                    //Almacenando en el vector
                    nombres[i] = nombre;
                }

                for (int i = 0; i < calificaciones.Length; i++)
                {
                    Console.Write("Dame la calificacion promedio del alumno {0}: ", nombres[i]);
                    calificacion = int.Parse(Console.ReadLine());

                    //Almacenando en el vactor
                    calificaciones[i] = calificacion;
                }

                for (int i = 0; i < calificaciones.Length; i++)
                {
                    //Impresion de datos de alumnos
                    Console.WriteLine("El alumno: {0} tiene un promedio de: {1}", nombres[i], calificaciones[i]);

                    //operacion para promedio general
                    calificacion = calificaciones[i];

                    //operacion para el promedio general
                    suma = suma + calificacion;
                }
                promedio_final = suma / calificaciones.Length;
                suma = 0;//me aseguro de que el acumulador este vacio
                Console.WriteLine("El promedio general es de: {0}", promedio_final);
                //con esta condicion verificamos el continuo ciclo del progama
                Console.WriteLine("Presiona la barra espaciadora para continuar o Enter para salir...");
            }
            while (Console.ReadKey().Key!= ConsoleKey.Enter);
        }
    }
}
