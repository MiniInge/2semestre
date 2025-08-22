using System;

namespace ProgramaClase1
{
    internal class Program
    {

        static void calcularFactorial(int numero, int acumulador)//proceso
        {
            if (numero > 0)//condicion para salir de la recursividad
            {
                acumulador = acumulador *numero ;
                calcularFactorial(numero - 1, acumulador);//llamamos el mismo metodo
            }
            else
            {
                Console.WriteLine("Factorial: {0}", acumulador);//impresion de datos
            }
        }

        static void Main(string[] args)
        {
            //Variables inicializadas
            int numero = 0;
            int acumulador = 1;
            //captura de datos
            Console.WriteLine("Dame un numero: ");
            numero=int.Parse(Console.ReadLine());
            calcularFactorial(numero,acumulador);//proceso para hacer la recursividad
            Console.ReadKey();
        }
    }
}
