using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A
{
    public class Perro
    {
        public string nombre { get; set; }
        public string raza { get; set; }
        public string altura { get; set; }

        //Constructor por defecto
        public Perro() { }

        //Construtor mio
        public Perro(string name, string race, string height)
        {
            this.nombre = name + " jaja";
            this.raza = race;
            this.altura = height;
        }

        public void comer()
        {

        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            Perro perrito = new Perro();
            perrito.nombre = "cofee";
            perrito.raza = "pitbull";
            perrito.altura = "1m";
            Console.WriteLine(perrito.nombre);


            Console.ReadKey();

        }
    }
}
