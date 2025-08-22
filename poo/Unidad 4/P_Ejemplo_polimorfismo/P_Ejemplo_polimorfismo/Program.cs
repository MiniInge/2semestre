using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Ejemplo_polimorfismo
{
    internal class Program
    {
        class Animal // clase base
        {
            public virtual void animal() // método virtual
            {
                Console.WriteLine("El animal hace un sonido");
            }
            ~Animal()
            {
                Console.WriteLine("Objeto Animal vaciado");
            }
        }

        class Perro : Animal // clase derivada
        {
            public override void animal() // método override que sustituye al virtual
            {
                Console.WriteLine("El perro hace la siguiente clase de sonido: Guau Guau!");
            }
            ~Perro()
            {
                Console.WriteLine("Objeto Perro vaciado");
            }
        }

        class Gato : Animal // otra clase derivada
        {
            public override void animal() // también sobrescribe el método virtual
            {
                Console.WriteLine("El gato hace la siguiente clase de sonido: Miau Miau!");
            }
            ~Gato()
            {
                Console.WriteLine("Objeto Gato vaciado");
            }
        }

        static void Main(string[] args)
        {

            Animal f1 = new Perro(); // instancia de la clase derivada
            Animal f2 = new Gato(); // otra instancia de otra clase derivada

            f1.animal(); // llama al método Perro
            f2.animal(); // llama al método Gato


            Console.ReadKey();
        }

    }
}
