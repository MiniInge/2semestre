using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aaron_compartido_version_colorido
{
    internal class Program
    {
        static decimal[] calificaciones = new decimal[30];
        static int f = 0, I = -1, Dato;

        static void Main(string[] args)
        {
            Console.Title = "Problema 22 - Colas simple";
            bool menu = true;

            do
            { //Formato del menu

                Console.BackgroundColor = ConsoleColor.White;
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine("\n\tMenu principal: ");
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("\n1 Insertar Calificaciones \n2 Eliminar Calificaciones" +
                    "\n3 Buscar Calificaciones\n4 Mostrar Calificaciones \n5 Salir");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("Escoge una de las 4 opciones: ");
                Console.ForegroundColor = ConsoleColor.Black;
                string op = Console.ReadLine();
                switch (op)
                { //Aqui puse todos los casos que tenemos y su respectiva

                    case "1":
                        Console.Clear();
                        Console.WriteLine("Inserte una calificación: ");
                        Dato = int.Parse(Console.ReadLine());

                        if (Lleno())
                        {
                            Console.WriteLine("No hay lugares.");
                        }
                        else
                        {
                            calificaciones[f] = Dato;
                            f = f + 1;
                            Console.WriteLine("Dato insertado");

                        }
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Clear();
                        if (Vacia())
                        {
                            Console.WriteLine("No hay valores en la cola.");
                        }
                        else
                        {
                            Console.WriteLine("Eliminado: " + calificaciones[I]);
                            calificaciones[I] = 0;
                            I = I + 1;
                        }
                        Console.ReadKey();

                        break;

                    case "3":
                        Console.Clear();
                        Console.WriteLine("Ingrese la calificación a buscar: ");
                        decimal cali = decimal.Parse(Console.ReadLine());
                        bool chuy = false;
                        if (Vacia())
                        {
                            Console.WriteLine("No hay valores en la cola.");
                        }
                        else
                        {
                            for (double x = 0; x < f; x++)
                            {
                                if (cali == calificaciones[(int)x])
                                {
                                    chuy = true;
                                }
                            }

                            if (chuy)
                            {
                                Console.Write("Si existe " + cali);
                            }
                            else
                            {
                                Console.Write("No encontrado, no existe " + cali);
                            }
                        }
                        Console.ReadKey();

                        break;

                    case "4":
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Clear();
                        for (double x = 0; x < f; x++)
                        {
                            Console.WriteLine("[{0}]", calificaciones[(int)x]);
                        }
                        Console.ReadKey();

                        break;

                    case "5":
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nQue tengas buen día!!");
                        //Salida del programa
                        menu = false;
                        break;

                    default: //Opcion no valida
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Opción incorrecta. Por favor selecciona una opción válida. " +
                            "\nPresione enter...");
                        Console.ReadKey();
                        break;
                }
            } while (menu);
        }

        static bool Lleno()
        {
            return f >= 30;
        }

        static bool Vacia()
        {
            return I == 0;
        }
    }
}
