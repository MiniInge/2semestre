using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_EjemploExcepcion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Declaro una variable que almacena
            * un número entero para este ejemplo.*/
            int num = 0;

            try // Intentamos ejecutar el programa...
            {
                /* Aquí iran las instrucciones del programa que
                 * se quieran ejecutar, por ejemplo:
                 * Pedimos un número*/
                Console.WriteLine("Escribe un número: ");

                /* Lo leemos. Recordamos que debemos hacer
                 * la conversión del tipo de dato.*/
                num = int.Parse(Console.ReadLine());

                /* En la variable num se tiene que almacenar un
                 * número entero. Si no se puede pasar a número
                 * el valor que introduce el usuario, si por ejemplo
                 * introduce una A, habrá un error en el programa.
                 * En ese caso saltará al bloque catch.*/
            }

            catch (Exception Msg)
            {
                /* Este bloque lo ejecutará solo si existe algun error.
                 * En este bloque solo mostraremos un mensaje.
                 * Podemos mostrar un mensaje personalizado de esta forma*/
                Console.WriteLine("Dato no válido.");

                /* Podemos mostrar la excepción que nos de el programa
                 * mostrando el valor de la la variable*/
                Console.WriteLine(Msg);
            }
            finally
            {
                /* Independientemente de ejecutar el try, una vez se ejecuten
                 * uno de los dos bloques, saltará a este bloque finally
                 * donde ejecutará lo siguiente*/
                Console.ReadKey();
            }
        }
    }
}
