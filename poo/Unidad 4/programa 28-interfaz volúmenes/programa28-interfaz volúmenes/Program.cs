using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa28_interfaz_volúmenes
{
    interface IFiguras//clase interface
    {
        double calcularVolumen();
        void desplegarVolumen(double resultado);

    }
    interface IProbando
    {
        void desplegar();
    }

    class Esfera : IFiguras, IProbando//clase derivada
    {
        private float radio;

        // Constructor
        public Esfera(float radio)
        {
            this.radio = radio;
        }
        // metodos funcion y proceso
        public double calcularVolumen()
        {
            return (4 / 3f) * Math.PI * Math.Pow(radio, 3);
        }
        public void desplegarVolumen(double resultado)
        {
            Console.WriteLine("El radio de la Esfera es: " + this.radio);
            Console.WriteLine("El Volumen de la Esfera es: {0:f3}", resultado);
        }
        public void desplegar() { }//si quiero poner otra interface debo verificar que el metodo de esa
                                   //interface nueva este en uso, si no dara error, esto para simular la herencia multiple
        //destructor
        ~Esfera()
        {
            Console.WriteLine("Memoria Objeto Esfera Liberada");
        }
    }//fin clase esfera

    class Cubo : IFiguras//clase derivada
    {
        private float lado;

        public Cubo(float lado)// Constructor
        {
            this.lado = lado;
        }
        // metodos funcion y proceso
        public double calcularVolumen()
        {
            return Math.Pow(lado, 3);
        }
        public void desplegarVolumen(double resultado)
        {
            Console.WriteLine("El radio del cubo es: " + this.lado);
            Console.WriteLine("El Volumen del cubo es: {0:f3}", resultado);
        }
        ~Cubo()//destructor
        {
            Console.WriteLine("Memoria Objeto Cubo Liberada");
        }
    }
    class Cilindro : IFiguras//clase derivada
    {
        private float radio;
        private float altura;

        public Cilindro(float radio, float altura)// Constructor
        {
            this.radio = radio;
            this.altura = altura;
        }
        // metodos funcion y proceso
        public double calcularVolumen()
        {
            return Math.PI * Math.Pow(radio, 2) * altura;
        }
        public void desplegarVolumen(double resultado)
        {
            Console.WriteLine("El radio del cilindro es: " + this.radio);
            Console.WriteLine("El altura del cilindro es: " + this.altura);
            Console.WriteLine("El Volumen del cilindro es: {0:f3}", resultado);
        }
        ~Cilindro()//destructor
        {
            Console.WriteLine("Memoria Objeto Cilindro Liberada");
        }
    }
    class Cono : IFiguras//clase derivada
    {
        private float radio;
        private float altura;

        public Cono(float radio, float altura)// Constructor
        {
            this.radio = radio;
            this.altura = altura;
        }
        // metodos funcion y proceso
        public double calcularVolumen()
        {
            return (1 / 3f) * Math.PI * Math.Pow(radio, 2) * altura;
        }
        public void desplegarVolumen(double resultado)
        {
            Console.WriteLine("El radio del Cono es: " + this.radio);
            Console.WriteLine("El altura del Cono es: " + this.altura);
            Console.WriteLine("El Volumen del Cono es: {0:f3}", resultado);
        }
        ~Cono()//destructor
        {
            Console.WriteLine("Memoria Objeto Cono Liberada");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //Declaracion de variable
            float radio = 0, altura = 0, lado = 0;

            //Captura de datos 
            Console.Write("Valor del radio de la esfera: ");
            radio = float.Parse(Console.ReadLine());

            Esfera d1 = new Esfera(radio);//objeto y ejecutando metodos
            d1.desplegarVolumen(d1.calcularVolumen());

            Console.WriteLine("Enter para continuar");
            Console.ReadKey();
            Console.Clear();

            //Captura de datos 
            Console.Write("Valor del lado del cubo: ");
            lado = float.Parse(Console.ReadLine());

            Cubo d2 = new Cubo(lado);//objeto y ejecutando metodos
            d2.desplegarVolumen(d2.calcularVolumen());

            Console.WriteLine("Enter para continuar");
            Console.ReadKey();
            Console.Clear();

            //Captura de datos 
            Console.Write("Valor del radio del cilindro: ");
            radio = float.Parse(Console.ReadLine());
            Console.Write("Valor de la altura del cilindro: ");
            altura = float.Parse(Console.ReadLine());

            Cilindro d3 = new Cilindro(radio, altura);//objeto y ejecutando metodos
            d3.desplegarVolumen(d3.calcularVolumen());

            Console.WriteLine("Enter para continuar");
            Console.ReadKey();
            Console.Clear();

            //Captura de datos 
            Console.Write("Valor del radio del cono: ");
            radio = float.Parse(Console.ReadLine());
            Console.Write("Valor de la altura del cono: ");
            altura = float.Parse(Console.ReadLine());

            Cono d4 = new Cono(radio, altura);//objeto y ejecutando metodos
            d4.desplegarVolumen(d4.calcularVolumen());

            Console.WriteLine("Enter para Salir");
            Console.ReadKey();
        }
    }
}
