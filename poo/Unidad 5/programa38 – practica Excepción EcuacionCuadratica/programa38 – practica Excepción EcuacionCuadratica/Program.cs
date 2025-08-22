using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa38___practica_Excepción_EcuacionCuadratica
{
    internal class Program
    {
        class ExcepcionEcuacionCuadratica : ApplicationException //clase nueva excepción
        {
            //constructor de la clase
            public ExcepcionEcuacionCuadratica() : base("La Ecuación Cuadrática NO tiene Solución!!!")
            {
                //vacío
            }

        }//fin clase excepción creada


        static void Main(string[] args)
        {
            //declaracion de variable
            int a, b, c,d,x1,x2;
            char opcion= 'A';
            
            do
            {//menu
                Console.WriteLine("Elije una opcion:\na) Capturar Datos y Calcular Función.\nb) Salir del Programa.");
                opcion = char.Parse(Console.ReadLine().ToLower());
                switch(opcion)
                {
                    case 'a':

                        try
                        {
                            //captura de datos
                            Console.Write("Alimenta un numero entero 1: ");
                            a = int.Parse(Console.ReadLine());
                            Console.Write("Alimenta un numero entero 2: ");
                            b = int.Parse(Console.ReadLine());
                            Console.Write("Alimenta un numero entero 3: ");
                            c = int.Parse(Console.ReadLine());

                            d = (int)(Math.Pow(b, 2) - 4 * a * c);//discriminante


                            if (d < 0)
                            {
                                throw new ExcepcionEcuacionCuadratica();//lanzamiento de la excepción
                            }
                            else
                            {
                                //calcular función matemática
                                x1 = (int)(-b + Math.Sqrt(Math.Pow(b, 2) - 4 * a * c)) / 2 * a;
                                x2 = (int)(-b - Math.Sqrt(Math.Pow(b, 2) - 4 * a * c)) / 2 * a;
                            }
                            //despliegue del resultado
                            Console.WriteLine("El valor de x1 es de: {0}", x1);
                            Console.WriteLine("El valor de x2 es de: {0}", x2);

                        }
                        catch (ExcepcionEcuacionCuadratica n)//mensaje de excepciones
                        {
                            Console.WriteLine("\nMensaje del error: " + n.Message);
                            Console.WriteLine("\nRuta del error: " + n.StackTrace);
                            Console.WriteLine("\npresione <enter> para continuar...");
                            Console.ReadKey();
                        }
                        catch (FormatException f)//mensaje de excepciones
                        {
                            Console.WriteLine("\nMensaje del error: " + f.Message);
                            Console.WriteLine("\nRuta del error: " + f.StackTrace);
                            Console.WriteLine("\npresione <enter> para continuar...");
                            Console.ReadKey();
                        }
                        finally
                        {
                            Console.WriteLine("\nPrograma desarrollado por: Oscar Sebastian Sandoval Marquez  No.Control: 22211660.");
                            Console.WriteLine("\nMateria: Programación Orientada a Objetos 2A.");
                            Console.WriteLine("\npresione <enter> para continuar...");
                            Console.ReadKey();
                        }
                        break;

                    case 'b'://caso para salir
                        Console.WriteLine("Presiona enter para salir ");
                        Console.ReadKey();
                        break; 
                  
                        default://caso si la opcion no es valida
                        Console.WriteLine("ingresa una opcion valida ");
                        Console.ReadKey();
                        break;
                }
                Console.Clear();

            } while (opcion != 'b');

                       
            Console.ReadKey();
        }
    }
}
