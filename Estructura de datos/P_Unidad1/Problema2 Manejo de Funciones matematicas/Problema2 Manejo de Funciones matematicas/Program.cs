using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problema2_Manejo_de_Funciones_matematicas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //inicializacion de variables
            int numero1 = 0;
            int numero2 = 0;
            int potencia = 0;
            float numero3 = 0;
            float numero4 = 0;
            do
            {
                //captura de datos
                Console.Write("Primer numero entero: ");
                numero1 = int.Parse(Console.ReadLine());
                Console.Write("Segundo numero entero: ");
                numero2 = int.Parse(Console.ReadLine());
                Console.Write("Primer numero con decimal: ");
                numero3 = float.Parse(Console.ReadLine());
                Console.Write("Segundo numeero con decimal: ");
                numero4 = float.Parse(Console.ReadLine());
                Console.Write("Dame un numero para una potencia: ");
                potencia = int.Parse(Console.ReadLine());
                //impresion de las funciones matematicas a la vez ejecutando las mismas funciones 
                Console.WriteLine("El valor absoluto del numero {0} entero es: {1}", numero1, Math.Abs(numero1));
                Console.WriteLine("La raiz cuadrada del numero entero {0} es: {1}", numero1, Math.Sqrt(numero1));
                Console.WriteLine("La raiz cuadrada del numero entero {0} es: {1}", numero2, Math.Sqrt(numero2));
                Console.WriteLine("La raiz cuadrada del numero flotante {0} es: {1}", numero3, Math.Sqrt(numero3));
                Console.WriteLine("La raiz cuadrada del numero flotante {0} es: {1}", numero4, Math.Sqrt(numero4));
                Console.WriteLine("El numero {0} elevado {1} es igual a: {2}", numero1,potencia, Math.Pow(numero1, potencia));
                Console.WriteLine("El valor maximo entre {0} y {1} es {2}", numero1, numero2, Math.Max(numero1, numero2));
                Console.WriteLine("El valor maximo entre {0} y {1} es {2}", numero3, numero4, Math.Max(numero3, numero4));
                Console.WriteLine("El valor minimo entre {0} y {1} es {2}", numero1, numero2, Math.Min(numero1, numero2));
                Console.WriteLine("El valor minimo entre {0} y {1} es {2}", numero3, numero4, Math.Min(numero3, numero4));

                //con esta condicion verificamos el continuo ciclo del progama
                Console.WriteLine("Presiona la barra espaciadora para continuar o Enter para salir...");
            } while (Console.ReadKey().Key != ConsoleKey.Enter);
        }
    }
}
