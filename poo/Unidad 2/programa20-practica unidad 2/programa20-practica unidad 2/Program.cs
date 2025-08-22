using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa20_practica_unidad_2
{
    internal class Program
    {
        //Clase
        class EscolaresITT
        {
            //campo
            string nombreAlumno;
            string carrera;
            string turno;
            int semestre;
            int numeroControl;

            //Constructor
            public EscolaresITT(string nombreAlumno,string carrera,string turno,int semestre,int numeroControl)
            {
                this.nombreAlumno = nombreAlumno;
                this.carrera = carrera;
                this.turno = turno;
                this.semestre = semestre;
                this.numeroControl = numeroControl;
            }

            //funcion 1
            public float CalcularInscripcion(float cuota)
            {
                //Declaraciond de variable
                float iva = 0;
                //operacion para el iva
                iva = (cuota * 0.080f);

                return cuota+iva;
            }
            //funcion 2
            public float CalcularInscripcion(float cuota,float sociedad_alumnos)
            {
                //Declaraciond de variable
                float iva = 0;
                //operacion para el iva
                iva = (cuota + sociedad_alumnos) * 0.080f;

                return cuota+sociedad_alumnos+iva;
            }
            //funcion 3
            public float CalcularInscripcion(float cuota, float sociedad_alumnos,float adeudo_Biblioteca)
            {
                //Declaraciond de variable
                float iva = 0;
                //operacion para el iva
                iva = (cuota + sociedad_alumnos + adeudo_Biblioteca)*0.080f; 
                return cuota+sociedad_alumnos+adeudo_Biblioteca+iva;
            }

            //proceso
            public void DesplegarInscripcion(float Pago)
            {
                Console.Clear();
                //impresion de datos
                Console.WriteLine("Nombre del alumno: {0}", this.nombreAlumno);
                Console.WriteLine("Carrera del estudiante: {0}", this.carrera);
                Console.WriteLine("Turno del estudiante: {0}", this.turno);
                Console.WriteLine("Semestre del estudiante: {0}", this.semestre);
                Console.WriteLine("Numero de control del estudiante: {0}", this.numeroControl);

                Console.WriteLine("Cuota de inscripcion: {0:c}", Pago);

                Console.WriteLine("Presiona enter para seguir");
                Console.ReadKey();
            }

            ~EscolaresITT()
            {
                Console.WriteLine("Se ah vaciado la memoria del objeto Inscripcion");
            }

        }

        static void Main(string[] args)
        {
            //Declaracion de variable
            string nombrealumno = "";
            string carrera = "";
            string turno = "";
            int semestre = 0;
            int numeroControl = 0;
            float inscripcion = 0;
            float sociedad = 0;
            float adeudo = 0;
            float cuota= 0;

            //Captura de datos del alumno
            Console.Write("Nombre del alumno: ");
            nombrealumno = Console.ReadLine();
            Console.Write("Nombre de la carrera: ");
            carrera = Console.ReadLine();
            Console.Write("Turno escolar: ");
            turno = Console.ReadLine();
            Console.Write("Semestre que cursa el alumno: ");
            semestre=int.Parse(Console.ReadLine());
            Console.Write("Numero de control del alumno: ");
            numeroControl= int.Parse(Console.ReadLine());

            //Objeto
            EscolaresITT Inscripcion = new EscolaresITT(nombrealumno,carrera,turno,semestre,numeroControl);
            //captura de datos del costo
            Console.Write("Pago de la inscripcion escolar: ");
            inscripcion= float.Parse(Console.ReadLine());
            Console.Write("Pago de la sociedad de alumnos: ");
            sociedad = float.Parse(Console.ReadLine());
            Console.Write("Pago de la sociedad de alumnos: ");
            adeudo = float.Parse(Console.ReadLine());

            //Llamamos las funciones y procesos
            cuota = Inscripcion.CalcularInscripcion(inscripcion);
            Inscripcion.DesplegarInscripcion(cuota);
            cuota = Inscripcion.CalcularInscripcion(inscripcion, sociedad);
            Inscripcion.DesplegarInscripcion(cuota);
            cuota = Inscripcion.CalcularInscripcion(inscripcion, sociedad, adeudo);
            Inscripcion.DesplegarInscripcion(cuota);

            Console.ReadKey();
        }
    }
}
