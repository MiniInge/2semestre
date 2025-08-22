using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Remoting.Services;
using System.Text;
using System.Threading.Tasks;

namespace P15.Procedimiento_recursivo_menu_de_opciones
{
    internal class Program
    {
        static void decision(int opcion, string nombre)//proceso recursivo directo 1
        {
            if (opcion == 0)
            {
                Console.Write("Elije una opcion:\n1) Ingresa el nombre de una persona\n2) Muestra el nombre de la persona ingresada junto con un saludo\n3) Salida\nEscribe la opcion: ");//menu donde seleccion
                opcion = int.Parse(Console.ReadLine());
            }
            Console.Clear();

            switch (opcion)//segun la variable elije que parte del proceso hara
            {
                case 1:
                    Console.WriteLine();
                    Console.Write("Dame el nombre: ");
                    nombre = Console.ReadLine();
                    opcion++;
                    decision(opcion, nombre);
                    break;
                case 2:
                    Console.WriteLine("\nEl nombre del usuario es: {0}\n", nombre);
                    opcion++;
                    Console.ReadKey();
                    decision(opcion, nombre);
                    break;
                case 3:
                    Console.WriteLine("Enter para salir...");
                    break;
                default:
                    Console.WriteLine("Opcion no valida...");
                    break;
            }
        }

        static void Main(string[] args)
        {
            //inicializando las variables necesarias
            int opcion = 0;
            string nombre = " ";
            decision(opcion, nombre);//mandamos llamar la recursividad directa
            Console.ReadKey();
        }
    }
}