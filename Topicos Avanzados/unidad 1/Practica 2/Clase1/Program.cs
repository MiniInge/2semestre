using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase1
{
    internal class Program
    {
        public int numero, edad;
        public string nombre, apellido;
        static void Main(string[] args)
        {

            Program acceso = new Program();
            Console.Write("Numero de control: ");
            acceso.numero = int.Parse(Console.ReadLine());
            Console.Write("Nombre: ");
            acceso.nombre = Console.ReadLine();
            Console.Write("Apellido: ");
            acceso.apellido = Console.ReadLine();
            Console.Write("Edad: ");
            acceso.edad = int.Parse(Console.ReadLine());
            if (acceso.edad > 18)
            {

                Console.ForegroundColor = ConsoleColor.Blue;

                Console.WriteLine("Es mayo de edad");
                acceso.impresion();

            }
            else
            {

                Console.ForegroundColor = ConsoleColor.Blue;

                Console.WriteLine("Es menor de edad");
                acceso.impresion();
            }
        }

        public void impresion()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Impresion de datos");
            Console.WriteLine("numero: {0}", numero);
            Console.WriteLine("nombre: {0}", nombre);
            Console.WriteLine("apellido: {0}", apellido);
            Console.WriteLine("edad: {0}", edad);

        }
    }
}
