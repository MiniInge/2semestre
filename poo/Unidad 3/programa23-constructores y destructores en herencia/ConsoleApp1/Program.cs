using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        class Escuela//clase base
        {//campos
            public string nombreEscuela;
            public string direccion;
            public int telefono;

            public Escuela(string nombreEscuela,string direccion,int telefono)//constructor
            {
                this.nombreEscuela = nombreEscuela;
                this.direccion = direccion;
                this.telefono= telefono;
            }
            public void escuela()//proceso
            {
                Console.WriteLine("Nombre de la escuela: {0}",this.nombreEscuela);
                Console.WriteLine("Direccion: {0}", this.direccion);
                Console.WriteLine("Telefono de la eacuela: {0}", this.telefono);
            }
            ~Escuela()//destructor
            {
                Console.WriteLine("Memoria Liberada Objeto Escuela {0}", this.nombreEscuela);
            }
        }
        class Alumno : Escuela//clase derivada
        {//campos
            string nombreAlumno;
            int numeroControl;
            string carrera;
            int semestre;

            public Alumno(string nombreAlumno, int numeroControl, string carrera, int semestre, string nombreEscuela, string direccion, int telefono) :base(nombreEscuela,direccion,telefono)//constructor
            {
                this.nombreAlumno = nombreAlumno;
                this.numeroControl = numeroControl;
                this.carrera = carrera;
                this.semestre = semestre;
            }
            public void alumno()//proceso
            {
                Console.WriteLine("Nombre de la escuela: {0}",nombreEscuela);
                Console.WriteLine("Direccion: {0}",direccion);
                Console.WriteLine("Telefono de la eacuela: {0}",telefono);
                Console.WriteLine("Nombre del alumno: {0}", this.nombreAlumno);
                Console.WriteLine("Numeor de control: {0}", this.numeroControl);
                Console.WriteLine("Carrera: {0}", this.carrera);
                Console.WriteLine("Semestre: {0}", this.semestre);
            }
            ~Alumno() { Console.WriteLine("Memoria Liberada Objeto Alumno ",this.nombreAlumno); }//destructor
        }


        class Maestro : Escuela//clase derivada
        {//campos
            string nombreMaestro;
            int numeroFiliacion;
            string profesión;
            string departamento;

            public Maestro(string nombreMaestro, int numeroFiliacion, string profesión, string departamento, string nombreEscuela, string direccion, int telefono) :base(nombreEscuela, direccion, telefono)//constructor
            {
                this.nombreMaestro = nombreMaestro;
                this.numeroFiliacion = numeroFiliacion;
                this.profesión = profesión;
                this.departamento = departamento;
            }
            public void maestro()//proceso
            {
                Console.WriteLine("Nombre de la escuela: {0}", nombreEscuela);
                Console.WriteLine("Direccion: {0}", direccion);
                Console.WriteLine("Telefono de la eacuela: {0}", telefono);
                Console.WriteLine("Nombre del maestro: {0}", this.nombreMaestro);
                Console.WriteLine("Numeor de afiliacion: {0}", this.numeroFiliacion);
                Console.WriteLine("Profesion: {0}", this.profesión);
                Console.WriteLine("Departamento: {0}", this.departamento);
            }
            ~Maestro() { Console.WriteLine("Memoria Liberada Objeto Maestro ",this.nombreMaestro); }//destructor
        }

        static void Main(string[] args)
        {
            //Declaracion de variables
            string nombre_escuela = "";
            string direccion = "";
            string nombre_alumno = "";
            string carrera = "";
            string nombre_maestro = "";
            string profesion = "";
            string departamento = "";
            int telefono = 0;
            int numero_control = 0;
            int semestre = 0;
            int numero_afiliacion = 0;
            //captura de datos
            Console.Write("Nombre de la escuela: ");
            nombre_escuela=Console.ReadLine();
            Console.Write("Direccion de la escuela: ");
            direccion=Console.ReadLine();
            Console.Write("Telefono de la escuela: ");
            telefono=int.Parse(Console.ReadLine());
            //objeto 1
            Escuela Datos_Escuela = new Escuela(nombre_escuela, direccion, telefono);
            Datos_Escuela.escuela();//ejecucion del proceso

            Console.ReadKey();
            // captura de datos
            Console.Write("Nombre del alumno: ");
            nombre_alumno=Console.ReadLine();
            Console.Write("Numero de control: ");
            numero_control=int.Parse(Console.ReadLine());
            Console.Write("Carrera del alumno: ");
            carrera=Console.ReadLine();
            Console.Write("Semestre del alumno: ");
            semestre=int.Parse(Console.ReadLine());
            //objeto 2
            Alumno Datos_Alumno = new Alumno(nombre_alumno, numero_control, carrera, semestre,Datos_Escuela.nombreEscuela, Datos_Escuela.direccion, Datos_Escuela.telefono);
            Datos_Alumno.alumno();//ejecucion del proceso

            Console.ReadKey();
            // captura de datos
            Console.Write("Nombre de la maestro: ");
            nombre_maestro = Console.ReadLine();
            Console.Write("Numero de afiliacion: ");
            numero_afiliacion = int.Parse(Console.ReadLine());
            Console.Write("Profesion del maestro: ");
            profesion = Console.ReadLine();
            Console.Write("Departamento: ");
            departamento = Console.ReadLine();
            //objeto 3
            Maestro Datos_Maestro = new Maestro(nombre_maestro, numero_afiliacion, profesion, departamento, Datos_Escuela.nombreEscuela, Datos_Escuela.direccion, Datos_Escuela.telefono);
            Datos_Maestro.maestro();//ejecucion del proceso

            Console.ReadKey();
                        
        }
    }
}
