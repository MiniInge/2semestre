using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prueba4
{
    public abstract class numero
    {
        public abstract long telefono();
        public abstract void desplegar(float resultado);
    }

    public class dato:numero 
    {
        public long celular;

        public dato(long celular)
        {
            this.celular = celular;
        }
        public override long telefono()
        {
            return this.celular;
        }
        public override void desplegar(float resultado)
        {
            Console.WriteLine("su numero es {0}",resultado);
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Write("dame tu numero: ");
            long numero=long.Parse(Console.ReadLine());

            dato celular=new dato(numero);
            celular.desplegar(celular.telefono());
            Console.ReadKey();
        }
    }
}
