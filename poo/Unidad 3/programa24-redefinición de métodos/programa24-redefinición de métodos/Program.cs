using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa24_redefinición_de_métodos
{
    internal class Program
    {
        class Areas//clase base
        {
            public float radio { get; set; }//campo

            public Areas(float radio)//constructor
            {
                this.radio = radio;
            }
            public virtual double CalcularArea()//proceso virtual utilizando funcion
            {
                return 0;
            }
            public virtual void ImprimirArea(double area)//metodo virtual utilizando proceso
            {
                //vacio
            }
            ~Areas()//destructor
            {
                Console.WriteLine("Memoria Liberada Objeto Base Areas");
            }
        }

        class Circulo : Areas//clase derivada
        {
            public Circulo(float radio) : base(radio)//constructor
            {
            }

            public override double CalcularArea()//metodo override utilizando funcion
            {
                return Math.PI*Math.Pow(radio,2);
            }
            public override void ImprimirArea(double area)//metodo override utilizando proceso
            {
                Console.WriteLine("Valor del radio es de: {0}",this.radio);
                Console.WriteLine("El area del Circulo es de: {0}",area);
            }
            ~Circulo()//destructor
            {
                Console.WriteLine("Memoria Liberada Objeto Derivada Círculo");
            }
        }

        class Esfera: Areas//clase derivada
        {
            public Esfera(float radio) : base(radio)//constructor
            {
            }
            public override double CalcularArea()//metodo override utilizando funcion
            {
                return 4*Math.PI * Math.Pow(radio, 2);
            }
            public override void ImprimirArea(double area)//metodo override utilizando proceso
            {
                Console.WriteLine("Valor del radio es de: {0}", this.radio);
                Console.WriteLine("El area de la Esfera es de: {0}", area);
            }
            ~Esfera()//destructor
            {
                Console.WriteLine("Memoria Liberada Objeto Derivada Esfera");
            }
        }

        class Cilindro : Areas//clase derivada
        {
            float altura;//campo
            public Cilindro(float radio,float altura) : base(radio)//constructor
            {
                this.altura = altura;
            }
            public override double CalcularArea()//metodo override utilizando funcion
            {
                return 2*Math.PI * radio*(altura+radio);
            }
            public override void ImprimirArea(double area)//metodo override utilizando proceso
            {
                Console.WriteLine("Valor del radio es de: {0}", this.radio);
                Console.WriteLine("Valor de la altura es de: {0}", this.altura);
                Console.WriteLine("El area de la Esfera es de: {0}", area);
            }
            ~Cilindro()//destructor
            {
                Console.WriteLine("Memoria Liberada Objeto Derivada Cilindro");
            }
        }


        static void Main(string[] args)
        {
            //declaracion de variable
            float radio = 0;
            float altura = 0;

            //captura de datos
            Console.Write("Valor del radio ");
            radio = float.Parse(Console.ReadLine());

            Areas d = new Areas(radio);//objeto base
            Circulo d1 = new Circulo(d.radio);//objeto de 1 derivada
            d1.ImprimirArea(d1.CalcularArea());//ejecucion de procesos
            //captura de datos
            Console.WriteLine("Enter para continuar");
            Console.ReadKey();
            Console.Clear();

            Esfera d2=new Esfera(d.radio);//objeto de 2 derivada
            d2.ImprimirArea(d2.CalcularArea());//ejecucion de procesos
            //captura de datos
            Console.WriteLine("Enter para continuar");
            Console.ReadKey();
            Console.Clear();
            //captura de datos
            Console.Write("Valor de la altura del Cilindro ");
            altura = float.Parse(Console.ReadLine());
            Cilindro d3 = new Cilindro(d.radio, altura);//objeto de 3 derivada
            d3.ImprimirArea(d3.CalcularArea());//ejecucion de procesos

            Console.ReadKey();
        }
    }
}
