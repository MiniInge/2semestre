using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace Problema1_Manejo_de_Datos_Primitivos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //inicializacion de variables
            int numero1 = 0;
            int numero2 = 0;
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

                //aqui imprimo el resultado de las operacion y estas misma operacion se hacen en el momento de impresion
                Console.WriteLine("El resultado de la primera suma: {0}", numero1 + numero2);
                Console.WriteLine("El resultado de la segunda suma: {0}", numero3 + numero4);
                Console.WriteLine("El resultado de la primera resta: {0}", numero1 - numero2);
                Console.WriteLine("El resultado de la segunda resta: {0}", numero3 - numero4);
                Console.WriteLine("El resultado de la primera multiplicacion: {0}", numero1 * numero2);
                Console.WriteLine("El resultado de la segunda multiplicacion: {0}", numero3 * numero4);
                Console.WriteLine("El resultado de la primera division: {0} y su residuo es de: {1}", numero1 / numero2, numero1 % numero2);
                Console.WriteLine("El resultado de la segundo division: {0} y su residuo es de: {1}", numero3 / numero4, numero3 % numero4);

                //con esta condicion verificamos el continuo ciclo del progama
                Console.WriteLine("Presiona la barra espaciadora para continuar o Enter para salir...");
            } while (Console.ReadKey().Key != ConsoleKey.Enter);
        }
    }
}
