using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P8.Manejando_registros_Personsa
{
    internal class Program
    {
        //registro
        struct person
        {
            public string nombreCompleto;
            public string lugarNacimiento;
            public string fechaNacimiento;
            public int edad;
        }

        static void Main(string[] args)
        {
            //variable
            int eleccion = 0;
            DateTime fechaActual = DateTime.Now;//inicializamos la variable tipo Datetime y accedemos a la fecha actual
            //objeto para llamar a la estructura
            person[] personas = new person[50];//aqui se encuentra el tamaño y mas veces que se podran acceder al registro
            do
            {
                Console.Clear();
                for (int i = 0; i < personas.Length; i++)//ciclo para acceder al registro
                {
                    if (i < 5)//condicion para solo acceder a las primeros 5 registro
                    {
                        Console.Write("Dime el Nombre completo de la persona {0}: ", i + 1);
                        personas[i].nombreCompleto = Console.ReadLine();
                        Console.Write("Dime el Lugar de nacimiento: ");
                        personas[i].lugarNacimiento = Console.ReadLine();
                        Console.Write("Dame la Fecha de nacimiento del siguiente formato; dd/MM/yyyy): ");
                        personas[i].fechaNacimiento = Console.ReadLine();
                        DateTime fecha = DateTime.ParseExact(personas[i].fechaNacimiento, "dd/MM/yyyy", null);
                        personas[i].edad = fechaActual.Year - fecha.Year;
                    }
                    else if (i > 5)//esta condicion la coloque en caso que el usuario quiera llenar todo y no solo 5
                    {
                        Console.Write("Dime el Nombre completo de la persona {0}: ", i + 1);
                        personas[i].nombreCompleto = Console.ReadLine();
                        Console.Write("Dime el Lugar de nacimiento: ");
                        personas[i].lugarNacimiento = Console.ReadLine();
                        Console.Write("Dame la Fecha de nacimiento del siguiente formato; dd/MM/yyyy): ");
                        personas[i].fechaNacimiento = Console.ReadLine();
                        DateTime fecha = DateTime.ParseExact(personas[i].fechaNacimiento, "dd/MM/yyyy", null);
                        personas[i].edad = fechaActual.Year - fecha.Year;
                    }
                    else
                    {
                        Console.Write("Presione el numero de la opcion para:\t1)Imprimir el registro\t2)Seguir en el registro: ");
                        eleccion = int.Parse(Console.ReadLine());
                        if (eleccion != 2)//condicion para romper
                        {
                            break;
                        }
                    }
                }

                Console.Clear();
                for (int i = 0; i < personas.Length; i++)//este ciclo para imprimir lo que alla en los registros
                {
                    if (i < 5)//condicion para acceder a las 5 registros
                    {
                        Console.WriteLine("Nombre de la persona {0}: {1}",i+1, personas[i].nombreCompleto);
                        Console.WriteLine("Fecha de nacimiento de la persona {0}: {1}",i+1, personas[i].fechaNacimiento);
                        Console.WriteLine("Lugar de nacimiento de la persona {0}: {1}",i+1, personas[i].lugarNacimiento);
                        Console.WriteLine("Edad de la persona {0}: {1}",i+1, personas[i].edad);
                    }
                    else
                    {
                        break;
                    }
                    if (i > 5 || eleccion == 2)//condicion si el usuario decidio llenar todos los registros
                    {
                        Console.WriteLine("Nombre de la persona {0}: {1}", i + 1, personas[i].nombreCompleto);
                        Console.WriteLine("Fecha de nacimiento de la persona {0}: {1}", i + 1, personas[i].fechaNacimiento);
                        Console.WriteLine("Lugar de nacimiento de la persona {0}: {1}", i + 1, personas[i].lugarNacimiento);
                        Console.WriteLine("Edad de la persona {0}: {1}", i + 1, personas[i].edad);
                    }
                }//condicion para salir
                Console.WriteLine("Precione entere para salir o espacio para continuar...");
            } while (Console.ReadKey().Key != ConsoleKey.Enter);
            Console.ReadKey();
        }
    }
}