using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P18.Tabla_de_mutliplicar_de_manera_R.I
{
    internal class Program
    {
        static void proceso(int valor1, int valor2, int cantidad, int contador)//proceso 1
        {
            if (contador <= valor2)//condicion para romper ciclo
            {
                cantidad = contador * valor1;//operacion aritmetica para calcular la tabla que desea el usuario
                mostrar(valor1, valor2, cantidad, contador);//llamamos al proceso 2
            }

        }
        static void mostrar(int valor1, int valor2, int cantidad, int contador)//proceso 2
        {
            if (contador <= valor2)//condicion para romper el ciclo
            {
                Console.WriteLine(cantidad);//imprimimos las varibles
                proceso(valor1, valor2, cantidad, contador+1);//llamamos al proceso 1 y aprovechamos la variable contador del metodo para contar los ciclos
            }
        }

        static void Main(string[] args)
        {
            //variables
            int variable1 = 0;
            int variable2 = 0;
            int variable3 = 0;
            int contador = 1;
            //captura de datos
            Console.Write("Dame el numero de la tabla que quiere acceder: ");
            variable1 = int.Parse(Console.ReadLine());
            Console.Write("Hasta que cantidad quieres que llegue la tabla de multimplicar: ");
            variable2 = int.Parse(Console.ReadLine());
            Console.WriteLine();
            Console.WriteLine("La tabla con el tamaño que solicito fue impresa");
            //llamamos a la recursividad indirecta
            proceso(variable1, variable2, variable3, contador);
            Console.ReadKey();
        }
    }
}
