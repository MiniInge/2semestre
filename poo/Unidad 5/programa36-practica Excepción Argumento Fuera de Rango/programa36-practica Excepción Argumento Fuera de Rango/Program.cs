using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa36_practica_Excepción_Argumento_Fuera_de_Rango
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaracion de variable
            char opcion = 'A';
            int Base = 0;
            double resultado = 0;

            do
            {//menu
                Console.WriteLine("a) Capturar y Realizar Función.\nb) Salir del Programa.");
                opcion = char.Parse(Console.ReadLine().ToLower());
                switch (opcion)
                {
                    case 'a':
                        try
                        {//captura de datos
                            Console.Write("Valor del numero: ");
                            Base = int.Parse(Console.ReadLine());

                            if (Base <= 999)//condicion que cumplir
                            {
                                resultado = Math.Pow(5, Base);
                                Console.WriteLine("El valor es de: {0}", resultado);
                            }
                            else
                            {
                                throw new ArgumentOutOfRangeException(); //lanzamiento de la excepción al cumplir la condicion del if
                            }
                        }
                        catch (ArgumentOutOfRangeException f)//impresion de excepcion de fuera del valor
                        {
                            Console.WriteLine("\nMensaje del Error: " + f.Message);
                            Console.WriteLine("\nRuta del Error: " + f.StackTrace);
                            Console.Write("\npresione <enter> para continuar."); Console.ReadKey();
                        }

                        catch (FormatException f)//impresion de excepcion de error de formato 
                        {
                            Console.WriteLine("\nMensaje del Error: " + f.Message);
                            Console.WriteLine("\nRuta del Error: " + f.StackTrace);
                            Console.Write("\npresione <enter> para continuar."); Console.ReadKey();
                        }
                        finally
                        {
                            Console.WriteLine("El bloque finally siempre se ejecuta");
                        }
                        break;
                    default:
                        Console.WriteLine("Enter para salir");
                        break;
                }
                Console.WriteLine("Enter para continuar");
                Console.ReadKey();
                Console.Clear();

            } while (opcion != 'b');

            Console.ReadKey();
        }
    }
}
