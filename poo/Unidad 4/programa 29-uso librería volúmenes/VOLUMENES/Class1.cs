using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VOLUMENES
{
    public class Esfera
    {
        //campo
        float radio;
        //constructor
        public Esfera(float radio)
        {
            this.radio = radio;
        }
        //métodos
        public double calcularVolumen()
        {
            return (4 / 3f) * Math.PI * Math.Pow(radio, 3);
        }
        public void desplegarVolumen(double volumen)
        {
            Console.WriteLine("El Radio de la Esfera es: {0}", this.radio);
            Console.WriteLine("El Volumen de la Esfera es: {0}", volumen);
        }
        //destructor
        ~Esfera()
        {
            Console.WriteLine("Memoria Objeto Esfera Liberada");
        }
    }//fin clase esfera

    public class Cubo
    {
        //campo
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

    public class Cilindro
    {
        //campo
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

    public class Cono 
    {
        //campo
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
    }// fin namespace volúmenes
}