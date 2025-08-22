using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Ejemplo_implementacion_redefinición_método
{
    internal class Program
    {
        class Base//clase usando metodo proceso
        {
            //metodo por virtual por proceso
            public virtual void Saludar()
            {
                Console.WriteLine("Hola, soy de la clase base");
            }
            //destructor
            ~Base()
            {
                Console.WriteLine("Destructor de la clase base");
            }
        }

        class Derivada : Base//clase derivada
        {
            //metodo por override por proceso
            public override void Saludar()
            {
                Console.WriteLine("Hola, soy de la clase derivada");
            }
            //destructor
            ~Derivada()
            {
                Console.WriteLine("Destructor de la clase derivada");
            }
        }

        class Operacion//clase usando metodo funcion
        {
            public virtual int calcular(int a, int b)//metodo virtual con funcion
            {
                Console.WriteLine("Operación base");
                return 0;
            }
            ~Operacion()//destructor
            {
                Console.WriteLine("El objeto de operacion vaciado");
            }
        }

        class Suma : Operacion//clase derivada
        {
            public override int calcular(int a, int b)//metodo override con funcion
            {
                int resultado = a + b;
                Console.WriteLine("Sumando {0} y {1} para obtener {2}", a, b, resultado);
                return resultado;
            }
            ~Suma()//destructor
            {
                Console.WriteLine("Clase suma de operacion vaciado");
            }
        }

        class Resta : Operacion//clase derivada
        {
            public override int calcular(int a, int b)//metodo override con funcion
            {
                int resultado = a - b;
                Console.WriteLine("Restando {0} y {1} para obtener {2}", a, b, resultado);
                return resultado;
            }
            ~Resta()//destructor
            {
                Console.WriteLine("Clase resta de operacion vaciado");
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Mensaje de los metodos virtual y override");

            //objetos
            Base b = new Base();
            Derivada d = new Derivada();
            //ejecucion de los metodos
            b.Saludar();
            d.Saludar();
            Console.WriteLine("enter para continuar");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Operacion de los metodos virtual y override");
            //objeto operacion
            Operacion op;
            op = new Suma();//del objeto llamamos a la clase derivada suma
            op.calcular(5, 3);
            op = new Resta();//del objeto llamamos a la clase derivada rest
            op.calcular(7, 2);
            Console.ReadKey();

        }
    }
}
