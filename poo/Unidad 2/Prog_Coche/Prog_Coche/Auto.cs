using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prog_Coche
{
    //Declaracion de clase
    public class Auto
    {
        //Atributos
        public int numero_de_ruedas;
        public int litros_gasolina;
        public string modelo;

        //metodos
        public void avanza()
        {
            Console.WriteLine("avanzo el carro");
        }
    }
}
