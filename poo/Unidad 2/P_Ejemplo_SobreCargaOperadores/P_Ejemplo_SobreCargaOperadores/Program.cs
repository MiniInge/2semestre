using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Ejemplo_SobreCargaOperadores
{
    class VectorEnteros
    {
        private int[] vec;

        //Constructor
        public VectorEnteros()
        {
            vec = new int[3];
        }
        //Se llama al proceso 1
        public void Cargar()
        {
            for (int f = 0; f < vec.Length; f++)
            {
                Console.Write("Ingrese numero {0}: ",f+1);
                vec[f] = int.Parse(Console.ReadLine());
            }
        }
        //Se llama al proceso 2
        public void Imprimir()
        {
            for (int f = 0; f < vec.Length; f++)
            {
                Console.Write(vec[f] + " ");
            }
            Console.WriteLine();
        }
        //funcion con sobrecarga en el operador
        public static VectorEnteros operator +(VectorEnteros v1, VectorEnteros v2)
        {
            //Objeto 3
            VectorEnteros suma = new VectorEnteros();
            for (int f = 0; f < suma.vec.Length; f++)
            {
                suma.vec[f] = v1.vec[f] + v2.vec[f];
            }
            return suma;
        }
        ~VectorEnteros()
        {
            Console.WriteLine("Memoria Liberada Objeto Vector");
        }

    }
    class Program
    {
        static void Main(string[] args)
        {
            //Objeto 1
            VectorEnteros vector1 = new VectorEnteros();
            Console.WriteLine("Carga del primer vector");
            vector1.Cargar();//Se llama al proceso 1
            //Objeto 2
            VectorEnteros vector2 = new VectorEnteros();
            Console.WriteLine("Carga del segundo vector");
            vector2.Cargar();//Se llama al proceso 1

            Console.WriteLine("Primer Vector");
            vector1.Imprimir();//Se llama al proceso 2
            Console.WriteLine("Segundo Vector");
            vector2.Imprimir();//Se llama al proceso 2

            //objeto vector total
            VectorEnteros vectortotal=new VectorEnteros();
            vectortotal = vector1 + vector2;
            Console.WriteLine("Vector Resultante");
            vectortotal.Imprimir();
            Console.ReadKey();
        }
    }
}
