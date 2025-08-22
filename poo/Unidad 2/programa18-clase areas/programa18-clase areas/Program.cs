using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa18_clase_areas
{
    internal class Program
    {
        class Areas
        {
            string nombreFigura;//campo
            //Constructor
            public Areas(string nombreFigura)
            {
                this.nombreFigura = nombreFigura;
            }
            //funcion
            public double CalcularArea(double lado_cuadrado)
            {

                return Math.Pow(lado_cuadrado,2);
            }
            //funcion
            public float CalcularArea(float largo,float ancho)
            {

                return largo*ancho;
            }
            //proceso
            public void DesplegarArea(double area)
            {
                Console.WriteLine("El nombre de la figura es: {0}", this.nombreFigura);
                Console.WriteLine("El area es de: {0:f4}", area);
                
            }
            //destructor
            ~Areas()
            {
                Console.WriteLine("Objeto destruido: {0}", this.nombreFigura);
            }
        }


        static void Main(string[] args)
        {
            //Declaracion devariable
            double lado = 0;
            float largo, ancho = 0;
            double cuadrado, rectangulo = 0;
            
            Console.Write("Valor del lado de un cuadrado: ");
            lado = float.Parse(Console.ReadLine());
            //objeto 1
            Areas objetoC = new Areas("Cuadrado");
            cuadrado=objetoC.CalcularArea(lado);
            objetoC.DesplegarArea(cuadrado);

            Console.ReadKey();
            Console.Clear();

            Console.Write("Valor del largo del rectangulo: ");
            largo = float.Parse(Console.ReadLine());
            Console.Write("Valor del ancho del rectangulo: ");
            ancho = float.Parse(Console.ReadLine());
            //objeto 2
            Areas objetoR = new Areas("Rectangulo");
            rectangulo = objetoR.CalcularArea(largo,ancho);
            objetoR.DesplegarArea(rectangulo);
        }
    }
}
