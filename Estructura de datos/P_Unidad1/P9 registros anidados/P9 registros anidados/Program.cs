using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P9_registros_anidados
{
    internal class Program
    {
        struct AreadeConocimineto//registro anidado
        {
            public string area;
            public int cantidadEjemplares;
        }

        //registro principal
        struct libro
        {
            public int codigoLibro;
            public string nombreLibro;
            public string autor;
            public AreadeConocimineto conocimineto;
        }

        static void Main(string[] args)
        {
            do
            {
                Console.Clear();//para limpiar pantalla

                int eleccion = 0;//incializacion de variable
                libro[] libros = new libro[6];//incializacion de la estructura 

                for (int i = 0; i < libros.Length; i++)//ciclo para capturar los datos
                {
                    if (i < 5)//aqui especificamos que solo capture los primeros 5
                    {
                        Console.Write("Nombre del libro {0}: ", i + 1);
                        libros[i].nombreLibro = Console.ReadLine();
                        Console.Write("Codigo del libro: ");
                        libros[i].codigoLibro = int.Parse(Console.ReadLine());
                        Console.Write("Autor de libro: ");
                        libros[i].autor = Console.ReadLine();
                        Console.Write("Rama que pertenece el libro: ");
                        libros[i].conocimineto.area = Console.ReadLine();
                        Console.Write("Cantidad de ejemplares del libro: ");
                        libros[i].conocimineto.cantidadEjemplares = int.Parse(Console.ReadLine());
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine("Presione el numero de la opcion para:\t1)Imprimir 5 registros\t2)Repetir registro");
                        eleccion = int.Parse(Console.ReadLine());
                        if (eleccion != 1)
                        {
                            break;
                        }
                    }
                }
                Console.ReadKey();
                Console.Clear();
                for (int i = 0; i < libros.Length; i++)
                {
                    if (i < 5)
                    {
                        Console.WriteLine("El nombre del libro {0} es: {1}", 1 + i, libros[i].nombreLibro);
                        Console.WriteLine("El Codigo del libro {0} es: {1}", 1 + i, libros[i].codigoLibro);

                        Console.WriteLine("El Autor del libro {0} es: {1}", 1 + i, libros[i].autor);

                        Console.WriteLine("La Rama que pertenece el libro {0} es: {1}", 1 + i, libros[i].conocimineto.area);

                        Console.WriteLine("Cantidad de ejemplares del libro {0} es: {1}", 1 + i, libros[i].conocimineto.cantidadEjemplares);
                        Console.WriteLine();

                    }
                    else
                    {
                        break;
                    }
                }
                Console.WriteLine("Presiona enter para salir si no espacio para continuar...");
            } while (Console.ReadKey().Key != ConsoleKey.Enter);
        }
    }
}
