using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace programa21_herencia_clase_persona_y_trabajador
{
    internal class Program
    {
        class Persona //clase base
        {
            public string Nombre; // campo de objeto Persona que almacena su nombre
            public int Edad; // campo de objeto Persona que almacena su edad
            public string NIP; // campo de objeto Persona que almacena su NIP
            
            public Persona(string nombre, int edad, string nip)// constructor de Persona
            {
                Nombre = nombre;
                Edad = edad;
                NIP = nip;
            }
            public void Cumpleaños() // método que incrementa en uno la Edad
            {
                Edad++;
            }

            public void DesplegarDatospersona()//proceso
            {
                //Impresion de datos
                Console.WriteLine("Nombre de la persona: {0}", Nombre);
                Console.WriteLine("Edad de la persona: {0}", Edad);
                Console.WriteLine("NIP de la persona: {0}", NIP);

            }
            ~Persona()//destructor
            {
                Console.WriteLine("Clase Persona {0} destruido ",this.Nombre);
            }

        } //fin clase base

        class Trabajador : Persona //clase derivada
        {
            public float Sueldo; //campo de objeto Trabajador que almacena su sueldo
                                 //constructor de Trabajador
            public Trabajador(string nombre, int edad, string nip, float sueldo): base(nombre, edad, nip) //inicializa Trabajador en base al constructor de la clase Persona
            {
                Sueldo = sueldo;
            }

            public void DesplegarDatosTrabajador()//proceso
            {
                //impresion de datos
                Console.WriteLine("Nombre de la persona: {0}", Nombre);
                Console.WriteLine("Edad de la persona: {0}", Edad);
                Console.WriteLine("NIP de la persona: {0}", NIP);
                Console.WriteLine("Sueldo del trabajador: {0:c}", Sueldo);
            }
            ~Trabajador()//destructor
            {
                Console.WriteLine("Clase Trabajador {0} destruido ", this.Nombre);
            }

        } //fin clase derivada


        public static void Main(string[] args)
        {
            //Declaracion de variable
            string nombre = "";
            string nip = "";
            int edad = 0;
            float sueldo = 0;
        
            //Captura de datos
            Console.Write("nombre del trabajador: ");
            nombre= Console.ReadLine();
            Console.Write("Numero de identificacion personal: ");
            nip= Console.ReadLine();
            Console.Write("edad del trabajador: ");
            edad=int.Parse(Console.ReadLine());

            //creación del objeto de la clase Persona
            Persona persona=new Persona(nombre,edad,nip);
            persona.DesplegarDatospersona();

            Console.WriteLine("Enter para continuar ");
            Console.ReadKey();
            Console.Clear();

            //Ultimo dato capturado
            Console.Write("sueldo del trabajador: ");
            sueldo = float.Parse(Console.ReadLine());

            //creación del objeto de la clase Trabajador
            Trabajador trabajador = new Trabajador(persona.Nombre,persona.Edad,persona.NIP,sueldo);
            trabajador.Cumpleaños();
            trabajador.DesplegarDatosTrabajador();

            Console.ReadKey();
        }
    }
}
