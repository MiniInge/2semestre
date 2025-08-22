using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa15_clase_alumno
{
    internal class Program
    {
        class alumno
        {
            //Declaracion de los Campos
            public string nombre;
            public int numero_control;
            public int promedio;
            public int semestre;
            public string carrera;

            //Constructor 
            public alumno(string nombre, int numero_control,int promedio, int semestre,string carrera)
            {
                this.nombre = nombre;
                this.numero_control = numero_control;
                this.promedio = promedio;
                this.semestre = semestre;
                this.carrera = carrera;
            }
            // proceso
            public void desplegar()
            {
                Console.WriteLine("Datos del alumno:");
                Console.WriteLine(this.nombre);
                Console.WriteLine(this.numero_control);
                Console.WriteLine(this.promedio);
                Console.WriteLine(this.semestre);
                Console.WriteLine(this.carrera);
            }

            //Destructor
            ~alumno()
            {
                Console.WriteLine("El espacio del alumno se libero");
            }

        }

        static void Main(string[] args)
        {
            //Declaracion de variable
            string nombre = "";
            string carrera = "";
            int numero_control = 0;
            int promedio = 0;
            int semestre = 0;

            Console.Write("Escriba un nombre: ");
            nombre = Console.ReadLine();
            Console.Write("Escriba una carrera: ");
            carrera = Console.ReadLine();
            Console.Write("Numero de control del usuario: ");
            numero_control=int.Parse(Console.ReadLine());
            Console.Write("El numero de semestre del usuario: ");
            semestre = int.Parse(Console.ReadLine());
            Console.Write("Promedio del usuario: ");
            promedio = int.Parse(Console.ReadLine());

            //Creacion del objeto
            alumno estudiante = new alumno(nombre, numero_control, promedio, semestre, carrera);
            //llamando el metodo
            estudiante.desplegar();
            Console.ReadKey();
        }
    }
}
