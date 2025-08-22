using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa_26_Polimorfismo_por_herencia
{
    class Animal//clase base
    {
        public void Desplegar()//metodo base
        {
            //vacio
        }
        ~Animal()//destructor
        {
            Console.WriteLine("Memoria Liberada clase base Animal");
        }
    }

    class Mamifero : Animal//clase derivada
    {
        string nombre;//campo

        public Mamifero(string nombre)//Constructor 1
        {
            this.nombre = nombre;
        }

        new public void Desplegar()//reutilizando metodo
        {
            Console.WriteLine("Hola mi nombre es: {0} y me desplazo Caminando", this.nombre);
        }
        ~Mamifero()//destructor
        {
            Console.WriteLine("Memoria Liberada clase derivada Mamífero" + this.nombre);
        }
    }
    class Ave : Animal//clase derivada
    {
        string nombre;//campo

        public Ave(string nombre)//Constructor 2
        {
            this.nombre = nombre;
        }

        new public void Desplegar()//reutilizando metodo
        {
            Console.WriteLine("Hola mi nombre es: {0} me desplazo Volando", this.nombre);
        }
        ~Ave()//destructor
        {
            Console.WriteLine("Memoria Liberada clase derivada Ave" + this.nombre);
        }
    }
    class Pez : Animal//clase derivada
    {
        string nombre;//campo

        public Pez(string nombre)//Constructor 3
        {
            this.nombre = nombre;
        }

        new public void Desplegar()//reutilizando metodo
        {
            Console.WriteLine("Hola mi nombre es: {0} me desplazo Nadando", this.nombre);
        }
        ~Pez()//destructor
        {
            Console.WriteLine("Memoria Liberada clase derivada Pez" + this.nombre);
        }
    }
    class Reptil : Animal//clase derivada
    {
        string nombre;//campo

        public Reptil(string nombre)//Constructor 4
        {
            this.nombre = nombre;
        }

        new public void Desplegar()//reutilizando metodo
        {
            Console.WriteLine("Hola mi nombre es: {0} me desplazo Reptando", this.nombre);
        }
        ~Reptil()//destructor
        {
            Console.WriteLine("Memoria Liberada clase derivada Reptil" + this.nombre);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //Declaracion de variable
            string Name_Mamifero = "";
            string Name_Ave = "";
            string Name_Pez = "";
            string Name_Reptil = "";

            //Captura de datos
            Console.Write("Nombre del mamifero: ");
            Name_Mamifero = Console.ReadLine();
            Console.Write("Nombre del ave: ");
            Name_Ave = Console.ReadLine();
            Console.Write("Nombre del Pez: ");
            Name_Pez = Console.ReadLine();
            Console.Write("Nombre del reptil: ");
            Name_Reptil = Console.ReadLine();
            //objeto 1
            Animal animal = new Animal();
            Mamifero mamifero = new Mamifero(Name_Mamifero);//objeto 2
            mamifero.Desplegar();//llamamos los metodos

            Console.WriteLine("Enter para seguir ");
            Console.ReadKey();

            Ave ave = new Ave(Name_Ave);//objeto 3
            ave.Desplegar();//llamamos los metodos
            Console.WriteLine("Enter para seguir ");
            Console.ReadKey();

            Pez pez = new Pez(Name_Pez);//objeto 4
            pez.Desplegar();//llamamos los metodos
            Console.WriteLine("Enter para seguir ");
            Console.ReadKey();

            Reptil reptil = new Reptil(Name_Reptil);//objeto 5
            reptil.Desplegar();//llamamos los metodos
            Console.ReadKey();
        }
    }
}
