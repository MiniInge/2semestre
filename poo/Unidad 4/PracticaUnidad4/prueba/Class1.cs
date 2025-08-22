using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prueba
{
    public class operacion
    {
        public float numero;

        public operacion(float numero)
        {
            this.numero = numero;
        }

        public float Operacion()
        {
            return numero*9;
        }
        public void resultado(float cantidad)
        {
            Console.WriteLine("El numero en sus distintas formas {0:f4},{0:c}", cantidad);
        }
        ~operacion()
        {
            Console.WriteLine("Bye");
        }
    }

    public class nombre
    {
        public string name;

        public nombre(string name)
        {
            this.name = name;
        }

        public void datos(string datos)
        {
            Console.WriteLine("tu nombre es: {0}", datos);
        }
        ~nombre()
        {
            Console.WriteLine("adios");
        }
    }
}
