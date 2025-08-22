using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//se añadio la libreria
using prueba;

namespace PracticaUnidad4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float numero = 0;
            string name = "";
            Console.Write("Dame un numero: ");
            numero=float.Parse(Console.ReadLine());
            operacion ope = new operacion(numero);
            ope.resultado(ope.Operacion());
            Console.ReadKey();

            Console.Write("dime tu nombre: ");
            name = Console.ReadLine();
            nombre usuario=new nombre(name);
            usuario.datos(name);
            Console.ReadKey();
        }
    }
}
