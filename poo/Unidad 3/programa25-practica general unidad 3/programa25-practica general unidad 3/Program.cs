using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa25_practica_general_unidad_3
{
    internal class Program
    {
        class Funciones_Matemáticas//clase base
        { 
            public float angulo { get; set; }

            public Funciones_Matemáticas(float angulo)//constructor
            {
                this.angulo = angulo;
            } 
            //metodos
            public virtual double CalcularFuncion()
            {
                return 0;
            }

            public void DesplegarFuncion(double valor)
            {
            }

            ~Funciones_Matemáticas()//Destructor
            {
                Console.WriteLine("Memoria liberada del objeto angulo");
            } 
        }

        class Seno : Funciones_Matemáticas//clase derivada
        {
            public Seno(float angulo) : base(angulo) { }//constructor
            //metodos
            public override double CalcularFuncion()
            {
                return Math.Sin(angulo);
            }
            new public void DesplegarFuncion(double valor)
            {
                Console.WriteLine("Valor del angulo {0}", this.angulo);
                Console.WriteLine("Seno del angulo {0:f3}",valor);
            }

            ~Seno()//Destructor
            {
                Console.WriteLine("Memoria liberada del objeto seno");
            }
        }

        class Coseno : Funciones_Matemáticas//clase derivada
        {
            public Coseno(float angulo) : base(angulo) { }//constructor
            //metodos
            public override double CalcularFuncion()
            {
                return Math.Cos(angulo);
            }
            new public void DesplegarFuncion(double valor)
            {
                Console.WriteLine("Valor del angulo {0}", this.angulo);
                Console.WriteLine("Coseno del angulo {0:f3}", valor);
            }
            ~Coseno()//Destructor
            {
                Console.WriteLine("Memoria liberada del objeto coseno");
            }
        }

        class Tangente : Funciones_Matemáticas//clase derivada
        {
            public Tangente(float angulo) : base(angulo) { }//constructor
            //metodos
            public override double CalcularFuncion()
            {
                return Math.Tan(angulo);
            }
            new public void DesplegarFuncion(double valor)
            {
                Console.WriteLine("Valor del angulo {0}", this.angulo);
                Console.WriteLine("Tangente del angulo {0:f3}", valor);
            }
            ~Tangente()//Destructor
            {
                Console.WriteLine("Memoria liberada del objeto tangente");
            }
        }

        static void Main(string[] args)
        {
            //Declaracion de variables
            float angulo = 0;
            //captura de datos
            Console.Write("El valor del angulo ");
            angulo=float.Parse(Console.ReadLine());
            //objeto 1
            Funciones_Matemáticas Angulo = new Funciones_Matemáticas(angulo);

            Seno seno=new Seno(Angulo.angulo);//objeto 2
            seno.DesplegarFuncion(seno.CalcularFuncion());//llamando a los metodos

            Console.WriteLine("Enter para seguir con los demas angulos ");
            Console.ReadKey();
            Console.Clear();

            Coseno coseno =new Coseno(Angulo.angulo);//objeto 3
            coseno.DesplegarFuncion(coseno.CalcularFuncion());//llamando a los metodos

            Console.WriteLine("Enter para sseguir con los demas angulos ");
            Console.ReadKey();
            Console.Clear();

            Tangente tangente=new Tangente(Angulo.angulo);//objeto 4
            tangente.DesplegarFuncion(tangente.CalcularFuncion());//llamando a los metodos
            Console.WriteLine("Enter para terminar el programa ");

            Console.ReadKey();
        }
    }
}