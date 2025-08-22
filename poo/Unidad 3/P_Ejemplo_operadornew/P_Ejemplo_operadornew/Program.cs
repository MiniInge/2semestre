using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Ejemplo_operadornew
{
    class Program
    {
        class Persona//clase
        {
            public string Nombre { get; set; }//campo
        }

        class Empleado : Persona//clase heredada
        {
            public double Salario { get; set; }//campo del objeto

            //Constructor del objeto
            public Empleado(string nombre, double salario)
            {
                //campos
                Nombre = nombre;
                Salario = salario;
            }
        }

        static void Main(string[] args)
        {
            //objeto
            Empleado empleado1 = new Empleado("Juan", 2000.50);
            //imprimiendo los datos del constructor de la clase que hereda 
            Console.WriteLine("Nombre del empleado: {0}",empleado1.Nombre);
            Console.WriteLine("Salario del empleado: {0}",empleado1.Salario);

            Console.ReadKey();
        }
    }
}
