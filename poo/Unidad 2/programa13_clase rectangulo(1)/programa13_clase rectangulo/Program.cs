using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa13_clase_rectangulo
{
    internal class Program
    {

        class Rectangulo
        {
            //Declaracion de los Campos
            public float ancho = 0f;
            public float alto = 0f;

            //Métodos
            public Rectangulo(float an, float al) //CONSTRUCTOR
            {
                ancho = an;
                alto = al;

            }
            public float Area() //Funcion
            {
                //Variable que regresa
                float area = 0f;

                area = ancho * alto;
                return area;
            }

            public void Perimetro() //PROCEDIMIENTO
            {
                float perimetro = 0f;

                perimetro = (ancho + alto) * 2;

                Console.WriteLine("\nEl Perímetro del Rectángulo es: {0:f2} ", perimetro);

            }

            //DESTRUCTOR
            ~Rectangulo()
            {
                Console.WriteLine("\nLa Memoria Del Objeto Rectángulo Ha Sido Liberada");
            }

        }
        static void Main(string[] args)
        {
            //Declaracion de variables locales
            float an, al;

            //Captura de Datos
            Console.Write("Ingresa El Valor del Ancho Del Rectángulo: ");
            an = Single.Parse(Console.ReadLine());

            Console.Write("Ingresa El Valor del Alto Del Rectángulo: ");
            al = Single.Parse(Console.ReadLine());

            //Creación del objeto
            Rectangulo r1 = new Rectangulo(an, al);

            //Ejecución de los Métodos
            Console.WriteLine("\nEl Área del Rectángulo es: {0:f2}", r1.Area());
            r1.Perimetro();

            //Detener pantalla
            Console.Write("Presiona cualquier tecla para salir......");
            Console.ReadKey();

        }
    }
}
