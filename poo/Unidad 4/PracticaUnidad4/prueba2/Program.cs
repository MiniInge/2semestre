using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prueba2
{
    public abstract class operacion
    {
        //public float numero;

        public abstract float Operacion();

        public abstract void resultado(float dato);
    }

    class suma : operacion
    {
        public float numero;
        public suma(float numero)
        {
            this.numero = numero;
        }

        public override float Operacion()
        {
            return this.numero * 9;
        }
        public override void resultado(float dato)
        {
            Console.WriteLine("el resultado es igual a {0:f2}", dato);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            float cantidad = 0;

            Console.Write("dame la cantidad: ");
            cantidad = float.Parse(Console.ReadLine());

            suma Opaa = new suma(cantidad);
            Opaa.resultado(Opaa.Operacion());

            Console.ReadKey();
        }
    }
}
