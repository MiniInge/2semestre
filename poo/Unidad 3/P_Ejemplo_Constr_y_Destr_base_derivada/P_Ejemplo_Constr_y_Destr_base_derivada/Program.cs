using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static P_Ejemplo_Constr_y_Destr_base_derivada.Program;

namespace P_Ejemplo_Constr_y_Destr_base_derivada
{
    internal class Program
    {
        public class BaseClass//clase
        {//campos
            public float numero1;
            public float numero2;

            public BaseClass(float numero1,float numero2)//constructor
            {
                this.numero1 = numero1;
                this.numero2 = numero2;
            }
            public void suma()//proceso
            {
                float resultado = 0;
                resultado = numero1 + numero2;
                Console.WriteLine("El resultado de la suma es de: {0}", resultado);
            }

            ~BaseClass()//destructor
            {
                Console.WriteLine("Destructor de la clase base");
            }
        }

        public class DerivadaClass : BaseClass//clase derivada
        {
            public DerivadaClass(float numero1, float numero2):base(numero1,numero2)//constructor
            {
                
            }
            public void resta()//proceso
            {
                float resultado = 0;
                resultado = numero1 - numero2;
                Console.WriteLine("El resultado de la resta es de: {0}", resultado);
            }

            ~DerivadaClass()//destructor
            {
                Console.WriteLine("Destructor de la clase derivada.");
            }
        }

        static void Main(string[] args)
        {
            //Delcracionde variable
            float numero1 = 0;
            float numero2 = 0;

            //captura de datos
            Console.Write("Valor del numero 1: ");
            numero1=float.Parse(Console.ReadLine());
            Console.Write("Valor del numero 2: ");
            numero2 = float.Parse(Console.ReadLine());

            //oibjeto
            DerivadaClass operacion = new DerivadaClass(numero1,numero2);

            //ejecucion de procesos
            operacion.suma();
            operacion.resta();

            Console.ReadKey();
        }
    }
}
