using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa17_clase_círculo
{
    internal class Program
    {
        class circulo
        {
            //Declaracion de campos
            float radio;

            //Constructor 1
            public circulo()
            {
                Console.WriteLine("Objeto Círculo creado sin Datos");
            }
            //Constructor 2
            public circulo(float radio)
            {
                this.radio = radio;
            }

            //funcion
            public double CalcularArea()
            {

                return Math.PI*Math.Pow(radio,2) ;
            }
            public double CalcularCircunferencia()
            {

                return (2*Math.PI * radio);
            }
            //Proceso
            public void DesplegarResultados(double area,double circunferencia)
            {
                //Impresion de datos
                Console.WriteLine("Area del Circulo: {0}", area);
                Console.WriteLine("Circunferencia del Circulo: {0}",circunferencia);
            }
            ~circulo()
            {
                Console.WriteLine("Memoria Liberada Objeto Círculo");
            }
        }

        static void Main(string[] args)
        {
            //Declaracion de variable
            float radio = 0;
            double area = 0;
            double circunferencia = 0;

            //Captura de dato
            Console.Write("Valor del radio: ");
            radio=float.Parse(Console.ReadLine());
            //objeto
            circulo Circulo=new circulo(radio);
            //Ejecutando los metodos return
            area = Circulo.CalcularArea();
            circunferencia=Circulo.CalcularCircunferencia();
            //Ejecutando el metodo proceso
            Circulo.DesplegarResultados(area,circunferencia);

            Console.WriteLine("Gracias por su atencion");
            Console.ReadKey();
        }
    }
}
