using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//añadir nombre de la librería al proyecto
using VOLUMENES;

namespace programa_29_uso_librería_volúmenes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Declaracion de variables
            float radio = 0, altura = 0, lado = 0;

            Console.WriteLine("Captura de datos para la Esfera");
            Console.Write("El valor del radio de la Esfera: ");
            radio = float.Parse(Console.ReadLine());

            //creación de objeto
            Esfera esfera = new Esfera(radio);
            esfera.desplegarVolumen(esfera.calcularVolumen());

            Console.WriteLine("Enter para continuar");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Captura de datos para el Cubo");
            Console.Write("El valor del radio del Cubo: ");
            lado = float.Parse(Console.ReadLine());

            //creación de objeto
            Cubo cubo = new Cubo(lado);
            cubo.desplegarVolumen(cubo.calcularVolumen());

            Console.WriteLine("Enter para continuar");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Captura de datos para el Cilindro");
            Console.Write("Valor del radio del cilindro: ");
            radio = float.Parse(Console.ReadLine());
            Console.Write("Valor de la altura del cilindro: ");
            altura = float.Parse(Console.ReadLine());

            Cilindro cilindro = new Cilindro(radio, altura);
            cilindro.desplegarVolumen(cilindro.calcularVolumen());

            Console.WriteLine("Enter para continuar");
            Console.ReadKey();
            Console.Clear();

            //Captura de datos 
            Console.Write("Valor del radio del cono: ");
            radio = float.Parse(Console.ReadLine());
            Console.Write("Valor de la altura del cono: ");
            altura = float.Parse(Console.ReadLine());

            Cono cono = new Cono(radio, altura);//objeto y ejecutando metodos
            cono.desplegarVolumen(cono.calcularVolumen());

            Console.WriteLine("Enter para Salir");
            Console.ReadKey();
        }
    }
}
