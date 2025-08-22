using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Ejemplo_HerenciaSimple
{
    internal class Program
    {
        // Definición de la clase base
        public class OperacionMatematica
        {
            //campos
            public double valor1;
            public double valor2;
            //constructor
            public OperacionMatematica(double valor1, double valor2)
            {
                this.valor1 = valor1;
                this.valor2 = valor2;
            }
            //funcion
            public double Sumar()
            {
                return valor1 + valor2;
            }

            //Destructor
            ~OperacionMatematica()
            {
                Console.WriteLine("Vaciada la memoria del objeto miSuma");
            }
        }

        // Definición de la clase derivada para la suma
        public class Suma : OperacionMatematica
        {
            public Suma(double valor1, double valor2) : base(valor1, valor2)//constructor
            {
                Console.WriteLine("valor 1: {0}", valor1);
                Console.WriteLine("valor 2: {0}", valor2);
            }
        }

        static void Main(string[] args)
        {
            //objeto
            Suma miSuma = new Suma(5, 10);
            //llamado de la funcion
            double resultado = miSuma.Sumar();
            Console.WriteLine("El resultado de la suma es de: {0}",resultado);

            Console.ReadKey();
        }
    }
}
