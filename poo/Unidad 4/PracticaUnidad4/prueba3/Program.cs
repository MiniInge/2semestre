using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prueba3
{
    interface IOperacion
    {
        float operacion();
        void resultado(float cantidad);
    }

    public class suma : IOperacion
    {
        public float numero1;
        public float numero2;

        public suma(float numero1, float numero2)
        {
            this.numero1 = numero1;
            this.numero2 = numero2;
        }
        public float operacion()
        {
            return this.numero1 + this.numero2;
        }
        public void resultado(float cantidad)
        {
            Console.WriteLine("la cantidad es de: {0:c}", cantidad);
        }
        ~suma()
        {
            Console.WriteLine("El objeto suma fue liberado");
        }
    }

    public class resta : IOperacion
    {
        public float numero1;
        public float numero2;

        public resta(float numero1, float numero2)
        {
            this.numero1 = numero1;
            this.numero2 = numero2;
        }
        public float operacion()
        {
            return this.numero1-this.numero2;
        }
        public void resultado(float cantidad)
        {
            Console.WriteLine("la cantidad da de: {0:c}", cantidad);
        }
        ~resta()
        {
            Console.WriteLine("El objeto resta fue liberado");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            float numero1, numero2;

            Console.Write("numero uno: ");
            numero1 = float.Parse(Console.ReadLine());
            Console.Write("dame el numero 2: ");
            numero2 = float.Parse(Console.ReadLine());

            suma opaa = new suma(numero1, numero2);

            opaa.resultado(opaa.operacion());

            Console.ReadKey();
            Console.Clear();

            Console.Write("numero uno: ");
            numero1 = float.Parse(Console.ReadLine());
            Console.Write("dame el numero 2: ");
            numero2 = float.Parse(Console.ReadLine());

            resta upaa = new resta(numero1, numero2);

            upaa.resultado(upaa.operacion());

            Console.ReadKey();
        }
    }
}
