using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa37_practica_Excepción_de_Aplicación_NegativosException
{
    internal class Program
    {
        class NegativosException : ApplicationException //clase nueva excepción
        {
            //constructor de la clase
            public NegativosException() : base("NO se puede calcular el seno de un Angulo Negativo!!!")
            {
                //vacío
            }

        }//fin clase excepción creada


        static void Main(string[] args)
        {

            //declaración de variables
            short Angulo;
            int opcion = 0;
            double Resultado;

            do
            {//menu
                Console.WriteLine("Elije una opcion:\n1)Capturar y Calcular Función\n2)Salir del Programa");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        try
                        {
                            //captura de datos
                            Console.Write("Alimenta un numero entero: ");
                            Angulo = short.Parse(Console.ReadLine());
                            if (Angulo < 0)
                            {
                                throw new NegativosException(); //lanzamiento de la excepción
                            }
                            else
                            {
                                //calcular función matemática
                                Resultado = Math.Sin(Angulo);
                                //despliegue del resultado
                                Console.WriteLine("El Seno del Angulo {0} es : {1}", Angulo,Resultado);
                                Console.WriteLine("\npresione <enter> para continuar...");
                                Console.ReadKey();
                                Console.Clear();
                            }
                        }
                        catch (NegativosException n)
                        {
                            Console.WriteLine("\nMensaje del error: " + n.Message);
                            Console.WriteLine("\nRuta del error: " + n.StackTrace);
                            Console.WriteLine("\npresione <enter> para continuar...");
                            Console.ReadKey();
                        }
                        catch (FormatException f)
                        {
                            Console.WriteLine("\nMensaje del error: " + f.Message);
                            Console.WriteLine("\nRuta del error: " + f.StackTrace);
                            Console.WriteLine("\npresione <enter> para continuar...");
                            Console.ReadKey();
                        }
                        finally
                        {
                            Console.WriteLine("\nEl finally siempre se ejecuta.");
                            Console.WriteLine("\npresione <enter> para continuar...");
                            Console.ReadKey();
                        }
                        break;
                    case 2:
                        Console.WriteLine("Presiona enter para salir ");
                        Console.ReadKey();
                        break;
                    default:
                        Console.WriteLine("ingresa una opcion valida ");
                        Console.ReadKey();
                        break;
                }
                Console.Clear();

            } while (opcion != 2);

            Console.ReadKey();

        }
    }
}
