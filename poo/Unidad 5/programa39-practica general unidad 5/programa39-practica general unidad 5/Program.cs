using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace programa39_practica_general_unidad_5
{
    internal class Program
    {
        class ParámetroFueraDeRango : ApplicationException//clase nueva excepción
        {
            public ParámetroFueraDeRango() : base("El Número Alimentado está fuera del Rango establecido.") //constructor de la clase
            {
                //vacío
            }
        }
        class ParámetroInválido : ApplicationException//clase nueva excepción
        {
            public ParámetroInválido():base("Número Inválido para esta Operación.")//constructor de la clase
            {
                //vacío
            }
        }

        class ParámetroNulo : ApplicationException//clase nueva excepción
        {
            public ParámetroNulo() : base("El Valor del Número debe ser Diferente de Cero.")//constructor de la clase
            {
                //vacío
            }
        }

        static void Main(string[] args)
        {
            //declaracion de variable
            int Base = 0;
            int opciones= 0;
            double coseno = 0;
            double tangente = 0;

            do
            {
                //menu
                Console.WriteLine("1)Calcular Coseno y Tangente\n2)Salir del programa");
                Console.Write("Elije una opcion: ");
                opciones = int.Parse(Console.ReadLine());
                switch (opciones)
                {
                    case 1:
                        try
                        {
                            //captura de dato
                            Console.Write("Valor de un numero entero: ");
                            Base = int.Parse(Console.ReadLine());

                            if (Base > 500000)
                            {
                                throw new ParámetroFueraDeRango();//lanzamiento de la excepción
                            }
                            else if (Base < 0)
                            {
                                throw new ParámetroInválido();//lanzamiento de la excepción
                            }
                            else if (Base == 0)
                            {
                                throw new ParámetroNulo();//lanzamiento de la excepción
                            }
                            else
                            {
                                //calculando función matemática
                                coseno = Math.Cos(Base);
                                tangente = Math.Tan(Base);
                                //despliegue del resultado
                                Console.WriteLine("El valor del coseno de la base es de: {0}", coseno);
                                Console.WriteLine("El valor de la tangete de la base es de: {0}", tangente);
                            }
                            Console.ReadKey();
                        }
                        catch (ParámetroFueraDeRango a)//mensaje de excepciones
                        {
                            Console.WriteLine("\nMensaje del error: " + a.Message);
                            Console.WriteLine("\nRuta del error: " + a.StackTrace);
                            Console.WriteLine("{0}",a.Message);
                            Console.ReadKey();

                        }
                        catch (ParámetroInválido b)//mensaje de excepciones
                        {
                            Console.WriteLine("\nMensaje del error: " + b.Message);
                            Console.WriteLine("\nRuta del error: " + b.StackTrace);
                            Console.ReadKey();

                        }
                        catch (ParámetroNulo c)//mensaje de excepciones
                        {
                            Console.WriteLine("\nMensaje del error: " + c.Message);
                            Console.WriteLine("\nRuta del error: " + c.StackTrace);
                            Console.ReadKey();

                        }
                        catch (FormatException d)//mensaje de excepciones
                        {
                            Console.WriteLine("\nMensaje del error: " + d.Message);
                            Console.WriteLine("\nRuta del error: " + d.StackTrace);
                            Console.ReadKey();

                        }
                        finally
                        {
                            Console.WriteLine("Presione enter para continuar y regresar al menu");
                            Console.ReadKey();
                        }
                        break;

                    case 2://caso para salir
                        Console.WriteLine("Presiona enter para salir ");
                        Console.ReadKey();
                        break;

                    default://caso si la opcion no es valida
                        Console.WriteLine("ingresa una opcion valida ");
                        Console.ReadKey();
                        break;

                }
                Console.Clear();
            } while (opciones != 2);
            
            Console.ReadKey();

        }
    }
}
