using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejemplo_metodo_parametro
{
    internal class Program
    {
        class viaje
        {
            public float tiempo;

            ~viaje()
            {
                Console.WriteLine("El objeto viaje se libero ");
            }

        }

        static void tiempo_viaje(viaje t)
        {
            //Declaracion de variable
            float distancia = 0;
            float velocidad = 0;
            //Captura de dato
            Console.Write("Distancia por recorrer (km): ");
            distancia = float.Parse(Console.ReadLine());
            Console.Write("Velocidad que recorrera (km/h): ");
            velocidad = float.Parse(Console.ReadLine());

            t.tiempo=(distancia/velocidad);
        }

        public static void Main()
        {
            //objeto
            viaje carro = new viaje();
            //ejecutando el metoo
            tiempo_viaje(carro);
            //impresion de dato
            Console.WriteLine("Tardo en viajar = {0} horas", carro.tiempo);
                         
            Console.WriteLine("Presiona cualquier tecla para salir ");
            Console.ReadKey();
        }

    }
}
