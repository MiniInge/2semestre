using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica
{
    abstract class LaSeccion
    {
        public long numero { get; set; }
        public string nombre { get; set; }
        public short edad { get; set; }
        public float sueldo { get; set; }
        public abstract void imprime();
    }
    class intento1 : LaSeccion
    {
        public intento1(long numero, string nombre)
        {
            this.numero = numero;
            this.nombre = nombre;
        }
        public override void imprime()
        {
            Console.WriteLine("Nombre: {0}", this.nombre);
            Console.WriteLine("Numero: {0}", this.numero);
        }
        ~intento1()
        {
            Console.WriteLine("adios 1");
        }
    }

    class intento2 : LaSeccion
    {
        public intento2(long numero, string nombre, short edad, float sueldo)
        {
            this.numero = numero;
            this.nombre = nombre;
            this.edad = edad;
            this.sueldo = sueldo;
        }
        public override void imprime()
        {
            Console.WriteLine("Nombre: {0}", this.nombre);
            Console.WriteLine("Numero: {0}", this.numero);
            Console.WriteLine("Edad: {0}", this.edad);
            Console.WriteLine("Sueldo: {0:c}", this.sueldo);
        }
        ~intento2()
        {
            Console.WriteLine("adios 2");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            long numero = 0;
            short edad = 0;
            string nombre = " ";
            float sueldo = 0;

            Console.Write("Dame tu numero: ");
            numero = long.Parse(Console.ReadLine());
            Console.Write("Dame tu nombre: ");
            nombre = Console.ReadLine();

            intento1 p1 = new intento1(numero, nombre);
            p1.imprime();

            Console.Write("Enter para seguir con el programa ");
            Console.ReadKey();
            Console.Clear();
            Console.Write("Dame tu edad: ");
            edad = short.Parse(Console.ReadLine());
            Console.Write("Dame tu sueldo: ");
            sueldo = float.Parse(Console.ReadLine());

            intento2 p2 = new intento2(numero, nombre, edad, sueldo);
            p2.imprime();

            Console.ReadKey();
            Console.WriteLine("Enter para salir ");
        }
    }
}
