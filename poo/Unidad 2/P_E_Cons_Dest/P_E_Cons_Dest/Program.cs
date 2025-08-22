using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_E_Cons_Dest
{
    internal class Program
    {
        class Modelo
        {
            string color_vestido;
            double estatura;
            int edad;

            public Modelo()
            {
                Console.WriteLine("Presentacion de la modelo");
                color_vestido = "azul";
                estatura = 1.89;
                edad = 28;

            }

            public void desplegar()
            {
                Console.WriteLine("Datos de la modelo:");
                Console.WriteLine("Color del vestido: "+color_vestido);
                Console.WriteLine("Estatura de la modelo: "+ estatura);
                Console.WriteLine("Edad de la modelo: "+edad);
            }


            ~Modelo()
            {
                Console.WriteLine("Espacio de la modelo vacio");
            }

        }

        static void Main(string[] args)
        {
            Modelo modelo = new Modelo();
            modelo.desplegar();

            Console.ReadKey();
        }

    }
}
