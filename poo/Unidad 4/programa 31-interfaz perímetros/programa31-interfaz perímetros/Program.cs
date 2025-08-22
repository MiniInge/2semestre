using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa31_interfaz_perímetros
{
    interface IPerimetro//clase por interface
    {
        //metodos
        float CalcularPerimetro();
        void DesplegarPerimetro(float perimetro);
    }
    public class Rombo : IPerimetro//clase heredada de una interface
    {
        //campos
        public float lado { get; set; }

        public Rombo(float lado)//constructor
        {
            this.lado = lado;
        }

        public float CalcularPerimetro()//funcion
        {
            return 4 * this.lado;
        }

        public void DesplegarPerimetro(float perimetro)//proceso
        {
            Console.WriteLine("Valor del lado: {0}", this.lado);
            Console.WriteLine("El valor del perimetro del rombo es de: {0}", perimetro);
        }

        ~Rombo()//destructor
        {
            Console.WriteLine("Se libero la memoria del rombo");
        }
    }

    public class Romboide : IPerimetro//clase heredada de una interface
    {
        //campos
        public float altura { get; set; }
        public float Base { get; set; }

        public Romboide(float Base, float altura)//constructor
        {
            this.Base = Base;
            this.altura = altura;
        }

        public float CalcularPerimetro()//funcion
        {
            return (2 * this.Base) + (2 * this.altura);
        }
        public void DesplegarPerimetro(float perimetro)//proceso
        {
            Console.WriteLine("Valor de la base: {0}", this.Base);
            Console.WriteLine("Valor de la altura: {0}", this.altura);
            Console.WriteLine("El valor del perimetro del romboide es de: {0}", perimetro);
        }
        ~Romboide()//destructor
        {
            Console.WriteLine("Se libero la memoria del romboide");
        }
    }

    public class PoligonoRegular : IPerimetro//clase heredada de una interface
    {
        public float lado { get; set; }
        public int NumeroLados { get; set; }

        public PoligonoRegular(float lado, int numeroLados)//constructor
        {
            this.lado = lado;
            NumeroLados = numeroLados;
        }
        public float CalcularPerimetro()//funcion
        {
            return this.lado * NumeroLados;
        }
        public void DesplegarPerimetro(float perimetro)//proceso
        {
            Console.WriteLine("Valor del lado: {0}", this.lado);
            Console.WriteLine("Numero de lados de la figura: {0}", NumeroLados);
            Console.WriteLine("El valor del perimetro del Poligono regular es de {0}", perimetro);
        }
        ~PoligonoRegular()//destructor
        {
            Console.WriteLine("Se libero la memoria del Poligono Regular");
        }
    }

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
                        Console.Write("Valor del lado: ");
                        lado = float.Parse(Console.ReadLine());
                        Rombo rombo = new Rombo(lado);//creacion del objeto
                        rombo.DesplegarPerimetro(rombo.CalcularPerimetro());//ejecucion de los metodos
                        Console.WriteLine("Enter para continuar");
                        break;
                    case 'b'://captura de dato  s
                        Console.Write("Valor de la base: ");
                        Base = float.Parse(Console.ReadLine());
                        Console.Write("Valor del altura: ");
                        altura = float.Parse(Console.ReadLine());
                        Romboide romboide = new Romboide(Base, altura);//creacion del objeto
                        romboide.DesplegarPerimetro(romboide.CalcularPerimetro());//ejecucion de los metodos
                        Console.WriteLine("Enter para continuar");
                        break;
                    case 'c'://captura de datos
                        Console.Write("Valor del lado: ");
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
