using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programa15_clase_alumno
{
    internal class Program
    {
        //clase
        public class persona
        {
            //campos
            public string Nombre { get; set; }
            public persona Pareja { get; set; }

            //métodos
            public void Convivir(persona amigo)
            {
                Pareja = amigo;
                amigo.Pareja = this;
            }

            //destructor
            ~persona()
            {
                Console.WriteLine("La memoria que almacena persona ha sido vaciada");
            }
        }
        static void Main(string[] args)
        {
            //variables
            string nom1 = "", nom2 = "";
            //ingreso de datos
            Console.Write("Ingresa el nombre de la persona 1: ");
            nom1 = Console.ReadLine();
            persona p1 = new persona { Nombre = nom1 };

            Console.Write("Ingresa el nombre de la persona 2: ");
            nom2 = Console.ReadLine();
            persona p2 = new persona { Nombre = nom2 };

            p1.Convivir(p2);

            Console.WriteLine("Estas personas ahora son amigos: ");
            Console.WriteLine("\t" + p1.Nombre);
            Console.WriteLine("\t" + p1.Pareja.Nombre);
            Console.WriteLine("Presione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}