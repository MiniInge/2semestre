using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa14_clase_coche
{
    internal class Program
    {
        class Coche
        {
            //campos de la clase
            string color, modelo;
            int velocidad_Maxima;
            bool motorEncendido;
            //constructor de la clase
            public Coche(string sColor, string sModelo, int iVelocidadMaxima)
            {
                color = sColor;
                modelo = sModelo;
                velocidad_Maxima = iVelocidadMaxima;
                motorEncendido = false;
            }
            //métodos de la clase
            public void arrancar()
            {
                if (motorEncendido == true)
                {
                    Console.WriteLine("El motor ya estaba encendido");

                }
                else
                {
                    motorEncendido = true;
                    Console.WriteLine("El motor acaba de encender");
                }
            }
            //Proceso
            public void visualizar()
            {
                Console.WriteLine("Este coche es un " + modelo + ", de color " + color);
                if (motorEncendido == true)
                {
                    Console.WriteLine("El motor está encendido.");
                }
                else
                {
                    Console.WriteLine("El motor está apagado.");
                }
            }

            //DESTRUCTOR
            ~Coche()
            {
                Console.WriteLine("\nLa memoria del objeto coche se ha liberado");
            }

            static void Main(string[] args)
            {
                //Declaracion de variable
                string color = "";
                string modelo = "";
                int velocidad_maxima = 0;
                                 
                //Captura de datos
                Console.Write("Color del carro: ");
                color= Console.ReadLine();
                Console.Write("Modelo del carro: ");
                modelo = Console.ReadLine();
                Console.Write("¿Cual es la velocidad maxima? ");
                velocidad_maxima = int.Parse(Console.ReadLine());

                //Creación del objeto
                Coche tuCoche = new Coche(color,modelo,velocidad_maxima); //valores de campos asignados
                //Ejecución de los Métodos
                tuCoche.arrancar();
                tuCoche.visualizar();
                Console.WriteLine("Ya puede salir tecleando el espacio");
                Console.ReadKey();

            }


        }
    }
}
