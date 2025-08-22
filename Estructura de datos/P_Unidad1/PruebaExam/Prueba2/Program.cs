using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prueba2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nombre, apPaterno, apMaterno;
            int edad;

            Console.Write("Dime tu nombre: ");
            nombre=Console.ReadLine();
            Console.Write("Dime tu apellido paterno: ");
            apPaterno=Console.ReadLine();
            Console.Write("Dime tu apelldio materno: ");
            apMaterno=Console.ReadLine();
            Console.Write("Dime tu edad: ");
            edad=int.Parse(Console.ReadLine());

            Program obj= new Program();
            obj.Imprimiro(nombre, apPaterno, apMaterno, edad);
            Console.ReadKey();
        }
        void Imprimiro(string nombre,string apPaterno,string apMaterno,int edad)
        {
            string Tnombre; int dias;
            dias = edad * 365;
            Tnombre = String.Concat(nombre, " ", apPaterno, " ", apMaterno);
            Console.WriteLine("Tu nombre completo es: {0}",Tnombre);
            Console.WriteLine("Tu edad: {0}", edad);
            Console.WriteLine("Tu edad en dias: {0} dias", dias);

        }

    }
}
