using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace programa22_uso_modificador_new
{
    internal class Program
    {
        class Rectangulo//clase y campos
        {
            public float largo;
            public float ancho;

            //Constructor
            public Rectangulo(float largo,float ancho)
            {
                this.largo = largo;
                this.ancho = ancho;
            }
            public void Área()//proceso 1
            {
                float calcular_area = 0;
                calcular_area = largo * ancho;
                Console.WriteLine("El area de la figura {0}", calcular_area);
            }
            public void Perímetro()//proceso 2
            {
                float calcular_perimetro = 0;
                calcular_perimetro = 2 * (largo + ancho);
                Console.WriteLine("El perimetro de la figura {0}", calcular_perimetro);
            }
            ~Rectangulo()//destructor
            {
                Console.WriteLine("Memoria Liberada Objeto Rectángulo");
            }
        }
        class Cuadrado : Rectangulo//clase derivada
        {
            new public float largo;//campo

            public Cuadrado(float largo,float ancho):base(largo,0)//constructor derivado
            {
                this.largo = largo;//campo de la clase derivada
            }
            new public void Área()//proceso 1
            {
                float calcular_area = 0;
                calcular_area = largo * largo;
                Console.WriteLine("El area de la figura {0}", calcular_area);
            }
            new public void Perímetro()//proceso 2
            {
                float calcular_perimetro = 0;
                calcular_perimetro = 2*largo;
                Console.WriteLine("El perimetro de la figura {0}", calcular_perimetro);
            }
            ~Cuadrado()//destructor
            {
                Console.WriteLine("Memoria Liberada Objeto Cuadrado");
            }
        }

        static void Main(string[] args)
        {
            //declaracion de variable
            float largo = 0;
            float ancho = 0;
            //captura de datos
            Console.Write("Valor del largo del rectangulo: ");
            largo = float.Parse(Console.ReadLine());
            Console.Write("Valor del ancho del rectangulo: ");
            ancho = float.Parse(Console.ReadLine());
            //objeto 1
            Rectangulo rectangulo = new Rectangulo(largo, ancho);
            //ejecucion de procesos
            rectangulo.Área();
            rectangulo.Perímetro();

            Console.WriteLine("Presiona enter para continuar");
            Console.ReadKey();
            Console.Clear();
            //objeto 2
            Cuadrado cuadrado = new Cuadrado(largo,0);
            //ejecucion de procesos
            cuadrado.Área();
            cuadrado.Perímetro();

            Console.ReadKey();
        }
    }
}
