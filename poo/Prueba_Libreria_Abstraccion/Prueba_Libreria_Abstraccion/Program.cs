using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//libreria
using Abstraccion;

namespace Prueba_Libreria_Abstraccion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Declaracion de variable
            float radio = 0, altura = 0, lado = 0;

            //Captura de datos
            Console.Write("Valor del radio_ de la esfera: ");
            radio = float.Parse(Console.ReadLine());
            Esfera d1 = new Esfera(radio);//objeto y ejecutando metodos
            d1.calcularVolumen();
            d1.desplegarVolumen();
            Console.WriteLine("Enter para continuar");
            Console.ReadKey();
            Console.Clear();

            //Captura de datos
            Console.Write("Valor del lado_ del cubo: ");
            lado = float.Parse(Console.ReadLine());
            Cubo d2 = new Cubo(lado);//objeto y ejecutando metodos
            d2.calcularVolumen();
            d2.desplegarVolumen();
            Console.WriteLine("Enter para continuar");
            Console.ReadKey();
            Console.Clear();

            //Captura de datos
            Console.Write("Valor del radio_ del cilindro: ");
            radio = float.Parse(Console.ReadLine());
            Console.Write("Valor de la altura_ del cilindro: ");
            altura = float.Parse(Console.ReadLine());
            Cilindro d3 = new Cilindro(radio, altura);//objeto y ejecutando metodos
            d3.calcularVolumen();
            d3.desplegarVolumen();
            Console.WriteLine("Enter para continuar");
            Console.ReadKey();
            Console.Clear();

            //Captura de datos
            Console.Write("Valor del radio_ del cono: ");
            radio = float.Parse(Console.ReadLine());
            Console.Write("Valor de la altura_ del cono: ");
            altura = float.Parse(Console.ReadLine());
            Cono d4 = new Cono(radio, altura);//objeto y ejecutando metodos
            d4.calcularVolumen();
            d4.desplegarVolumen();
            Console.WriteLine("Enter para continuar");

            Console.ReadKey();
        }
    }
}
