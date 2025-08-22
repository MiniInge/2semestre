using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejemplo_5._4
{
    // una clase que realiza una operación
    class Operacion
    {
        // un método que lanza una excepción si el valor está fuera del rango
        public void RealizarOperacion(float valor)
        {
            if (valor < 0 || valor > 100)
            {
                throw new Exception("El valor debe estar entre 0 y 100");
            }

            // hacer alguna operación con el valor aquí
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // crear un objeto de la clase Operacion
                Operacion op = new Operacion();

                // llamar al método con parámetros fuera del rango
                op.RealizarOperacion(200f);

                Console.WriteLine("La operación se realizó satisfactoriamente.");
            }
            catch (Exception ex)
            {
                // atrapar la excepción
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();

        }
    }
}
