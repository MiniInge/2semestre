using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Ejemplo_excepciones_definidas_por_el_usuario
{
    class MyException : Exception
    {
        public MyException(string message): base(message)
        {

        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int input = 0;
                Console.WriteLine("Ingrese un nùmero menor que 10:");
                input = Int32.Parse(Console.ReadLine());

                if (input >= 10)
                {
                    throw new MyException("El nùmero ingresado es mayor que 10");
                }
            }
            catch (MyException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocurrió un error: " + ex.Message);
            }
        }
    }
}
