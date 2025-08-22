using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programa_ejemplo_5._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaracion de variable
            int numero=0;

            try
            {
                // código que puede generar una excepción
                Console.Write("Nombre del usuario: ");
                numero = int.Parse(Console.ReadLine());
            }
            catch (Exception ex)
            {
                // código para manejar la excepción
                Console.WriteLine("Se produjo una excepción: " + ex.Message);
            }
            finally
            {
                // código que se ejecuta después
                // de las cláusulas try y catch,
                // independientemente de si se generó
                Console.WriteLine("Finalizo el programa");

            }

            Console.ReadKey();

        }
    }
}
