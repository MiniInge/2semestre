using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*nota: para hacer la libreria no se te olvide primero, la libreria se debe hacer 
 * desde la solucion en New Proyect y buscar las librerias como dll, no se te olvide
 * quitar lo que este dentro del namespace y al final lo compilas desde la solucion
 * y en el Program lo agregas en la referencia y lo nombras es el using*/

namespace Abstraccion
{
    //para que la herencia funcione en asbtraccion y en interface ambos se deben mencionar sus metodos heredados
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
}