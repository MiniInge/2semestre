using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa_27_clase_abstracta_volúmenes
{
    internal class Program
    {
        public abstract class Figuras
        {
            // atributos – campos
            public float radio_, altura_, lado_;
            public double volumen { get; set; }
            // métodos
            abstract public double calcularVolumen();
            abstract public void desplegarVolumen();
            //destructor
            ~Figuras()
            {
                Console.WriteLine("Memoria Objeto Clase Abstracta Figuras Liberada");
            }
        }//fin clase base abstracta figuras

        public class Esfera : Figuras//clase derivada
        {
            // Constructor
            public Esfera(float radio)
            {
                this.radio_ = radio;
            }
            // Implementación de Métodos Abstractos
            public override double calcularVolumen()
            {
                return this.volumen = (4 / 3f) * Math.PI * Math.Pow(radio_, 3);
            }
            public override void desplegarVolumen()
            {
                Console.WriteLine("El radio_ de la Esfera es:" + this.radio_);
                Console.WriteLine("El Volumen de la Esfera es: {0:f3}", this.volumen);
            }
            //destructor
            ~Esfera()
            {
                Console.WriteLine("Memoria Objeto Clase Derivada Esfera Liberada");
            }
        }//fin clase derivada esfera

        public class Cubo : Figuras//clase derivada
        {
            public Cubo(float lado)// Constructor
            {
                this.lado_ = lado;
            }
            // Implementación de Métodos Abstractos
            public override double calcularVolumen()
            {
                return this.volumen = Math.Pow(lado_, 3);
            }
            public override void desplegarVolumen()
            {
                Console.WriteLine("El radio_ del cubo es:" + this.lado_);
                Console.WriteLine("El Volumen del cubo es: {0:f3}", this.volumen);
            }
            ~Cubo()//destructor
            {
                Console.WriteLine("Memoria Objeto Clase Derivada Cubo Liberada");
            }
        }
        public class Cilindro : Figuras//clase derivada
        {
            public Cilindro(float radio, float altura)// Constructor
            {
                this.radio_ = radio;
                this.altura_ = altura;
            }
            // Implementación de Métodos Abstractos
            public override double calcularVolumen()
            {
                return this.volumen = Math.PI * Math.Pow(radio_, 2) * altura_;
            }
            public override void desplegarVolumen()
            {
                Console.WriteLine("El radio_ del cilindro es:" + this.radio_);
                Console.WriteLine("El altura_ del cilindro es:" + this.altura_);
                Console.WriteLine("El Volumen del cilindro es: {0:f3}", this.volumen);
            }
            ~Cilindro()//destructor
            {
                Console.WriteLine("Memoria Objeto Clase Derivada Cilindro Liberada");
            }
        }
        public class Cono : Figuras//clase derivada
        {
            public Cono(float radio, float altura)// Constructor
            {
                this.radio_ = radio;
                this.altura_ = altura;
            }
            // Implementación de Métodos Abstractos
            public override double calcularVolumen()
            {
                return this.volumen = (1 / 3f) * Math.PI * Math.Pow(radio_, 2) * altura_;
            }
            public override void desplegarVolumen()
            {
                Console.WriteLine("El radio_ del Cono es:" + this.radio_);
                Console.WriteLine("El altura_ del Cono es:" + this.altura_);
                Console.WriteLine("El Volumen del Cono es: {0:f3}", this.volumen);
            }
            ~Cono()//destructor
            {
                Console.WriteLine("Memoria Objeto Clase Derivada Cono Liberada");
            }
        }

        static void Main(string[] args)
        {
            //Declaracion de variable
            float radio = 0, altura = 0, lado = 0;

            //Captura de datos
            Console.Write("Valor del radio_ de la esfera: ");
            radio = float.Parse(Console.ReadLine());
            Esfera d1 = new Esfera(radio);//objeto y ejecutando metodos
            d1.calcularVolumen();
            d1.desplegarVolumen();
            Console.WriteLine("Enter para continuar");
            Console.ReadKey();
            Console.Clear();

            //Captura de datos
            Console.Write("Valor del lado_ del cubo: ");
            lado = float.Parse(Console.ReadLine());
            Cubo d2 = new Cubo(lado);//objeto y ejecutando metodos
            d2.calcularVolumen();
            d2.desplegarVolumen();
            Console.WriteLine("Enter para continuar");
            Console.ReadKey();
            Console.Clear();

            //Captura de datos
            Console.Write("Valor del radio_ del cilindro: ");
            radio = float.Parse(Console.ReadLine());
            Console.Write("Valor de la altura_ del cilindro: ");
            altura = float.Parse(Console.ReadLine());
            Cilindro d3 = new Cilindro(radio, altura);//objeto y ejecutando metodos
            d3.calcularVolumen();
            d3.desplegarVolumen();
            Console.WriteLine("Enter para continuar");
            Console.ReadKey();
            Console.Clear();

            //Captura de datos
            Console.Write("Valor del radio_ del cono: ");
            radio = float.Parse(Console.ReadLine());
            Console.Write("Valor de la altura_ del cono: ");
            altura = float.Parse(Console.ReadLine());
            Cono d4 = new Cono(radio, altura);//objeto y ejecutando metodos
            d4.calcularVolumen();
            d4.desplegarVolumen();
            Console.WriteLine("Enter para continuar");

            Console.ReadKey();

        }
    }
}
