using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa35_practica_Excepción_División_sobre_Cero
{
    class Program
    { //método estático
        static float Divide(float x, float y)
        {
            if (y == 0) //CONDICION ESPECIFICA
                throw new DivideByZeroException(); //lanzamiento de la excepción al cumplir la condicion del if
            else 
                return x / y;
        }
        static void Main(string[] args)
        {
            //declaración de variables auxiliares
            float n1, n2, resultado;
            try
            { //capturar los datos flotantes n1 y n2
                Console.Write("Valor del numero 1: ");
                n1=float.Parse(Console.ReadLine());
                Console.Write("Valor del numero 2: ");
                n2 = float.Parse(Console.ReadLine());
                //llamada al método
                resultado = Divide(n1, n2);
                //despliegue del resultado obtenido
                Console.WriteLine("Resultado es de: {0}", resultado);
            }
            catch (DivideByZeroException d)
            { //desplegar mensaje y ruta del error
                Console.WriteLine("\nMensaje del Error: " + d.Message);
                Console.WriteLine("\nRuta del Error: " + d.StackTrace);
                Console.Write("\npresione <enter> para continuar."); Console.ReadKey();
            }
            catch (FormatException f)
            { //desplegar mensaje y ruta del error
                Console.WriteLine("\nMensaje del Error: " + f.Message);
                Console.WriteLine("\nRuta del Error: " + f.StackTrace);
                Console.Write("\npresione <enter> para continuar."); Console.ReadKey();
            }
            finally
            { //desplegar mensaje de programas anteriores
                Console.WriteLine("\n\nEl bloque finally siempre se ejecuta.");
                Console.Write("\nPresione <enter> para Salir del Programa"); Console.ReadKey();
            }

            Console.ReadKey();

        }
    }
}
