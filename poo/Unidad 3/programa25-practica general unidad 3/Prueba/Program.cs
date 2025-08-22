using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prueba
{
    class A //clase base
    {
        //método clase base
        public void X()
        {
            Console.WriteLine("Método virtual X de clase base A.1");
        }
        public virtual void Y()
        {
            Console.WriteLine("Método virtual X de clase base A.2");
        }
    }
    class B : A //clase derivada
    {
        //método clase derivada
        new public void X()
        {
            Console.WriteLine("Método override X de clase derivada B.1");
        }
        public override void Y()
        {
            Console.WriteLine("Método virtual X de clase base A.2");
        }
    }
    internal class Program
    {
        public static void Main(string[] args)
        {
            //creación de objetos
            A objeto1 = new A();
            B objeto2 = new B();
            //ejecución de métodos
            objeto1.X();
            objeto2.Y();
            objeto2.X();
            objeto2.Y();
            Console.ReadKey();
        }
    }
}