using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_EjemploInterfaz
{
    internal class Program
    {
        public interface IVehiculo//clase interfaz
        {
            void Conducir();
            void Repostar();
        }

        public class Coche : IVehiculo//clase derivada de la interfaz
        {
            //metodos
            public void Conducir()
            {
                Console.WriteLine("Conduciendo el coche...");
            }

            public void Repostar()
            {
                Console.WriteLine("Repostando el coche...");
            }
            ~Coche()//destructor
            {
                Console.WriteLine("Objeto Coche vaciado");
            }
        }

        public class Moto : IVehiculo//clase derivada de la interfaz
        {
            //metodos
            public void Conducir()
            {
                Console.WriteLine("Conduciendo la moto...");
            }

            public void Repostar()
            {
                Console.WriteLine("Repostando la moto...");
            }
            ~Moto()//destructor
            {
                Console.WriteLine("Objeto Moto vaciado");
            }
        }

        static void Main(string[] args)
        {
            //objetos
            Coche coche = new Coche();
            Moto moto = new Moto();
            //ejecucion de metodos del objeto 1
            coche.Conducir();
            coche.Repostar();
            //ejecucion de metodos del objeto 2
            moto.Conducir();
            moto.Repostar();

            Console.ReadKey();
        }
    }
}
