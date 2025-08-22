using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//añadida la librería al proyecto
using Perímetros;

namespace programa_32_uso_librería_perímetros
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaracion de variable
            float lado = 0;
            float Base = 0;
            float altura = 0;
            int numero_lado = 0;
            char opcion = 'A';

            do
            {//menu
                Console.WriteLine("Perimetro que desea obtener: \na)Rombo\nb)Romboide\nc)Poligono Regular\nd)Salir del programs");
                opcion = char.Parse(Console.ReadLine().ToLower());
                switch (opcion)
                {
                    case 'a'://captura de datos 
                        Console.Write("Valor del lado_: ");
                        lado = float.Parse(Console.ReadLine());
                        Rombo rombo = new Rombo(lado);//creacion del objeto
                        rombo.DesplegarPerimetro(rombo.CalcularPerimetro());//ejecucion de los metodos
                        Console.WriteLine("Enter para continuar");
                        break;
                    case 'b'://captura de datos
                        Console.Write("Valor de la base: ");
                        Base = float.Parse(Console.ReadLine());
                        Console.Write("Valor del altura: ");
                        altura = float.Parse(Console.ReadLine());
                        Romboide romboide = new Romboide(Base, altura);//creacion del objeto
                        romboide.DesplegarPerimetro(romboide.CalcularPerimetro());//ejecucion de los metodos
                        Console.WriteLine("Enter para continuar");
                        break;
                    case 'c'://captura de datos
                        Console.Write("Valor del lado_: ");
                        lado = float.Parse(Console.ReadLine());
                        Console.Write("Numero de lados de la figura: ");
                        numero_lado = int.Parse(Console.ReadLine());
                        PoligonoRegular poligono = new PoligonoRegular(lado, numero_lado);//creacion del objeto
                        poligono.DesplegarPerimetro(poligono.CalcularPerimetro());//ejecucion de los metodos
                        Console.WriteLine("Enter para continuar");
                        break;
                    default:
                        Console.WriteLine("Enter para salir ");
                        break;
                }
                Console.ReadKey();
                Console.Clear();

            } while (opcion != 'd');//salida del menu

            Console.ReadKey();
        }
    }
}
