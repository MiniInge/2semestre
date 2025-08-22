using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Ejemplo_HerenciaS
{
    internal class Program
    {
        //creacion de clase
        class Vehiculo
        {
            //proceso 1
            public void Arrancar()
            {
                Console.WriteLine("Arrancando el vehículo");
            }
        }
        //herencia
        class Coche : Vehiculo
        {
            //proceso 2
            public void Acelerar()
            {
                Console.WriteLine("Acelerando el coche");
            }
        }
    

        static void Main(string[] args)
        {
            Coche miCoche = new Coche();
            miCoche.Arrancar();   // Imprime "Arrancando el vehículo"
            miCoche.Acelerar();   // Imprime "Acelerando el coche"

        }
    }
}
