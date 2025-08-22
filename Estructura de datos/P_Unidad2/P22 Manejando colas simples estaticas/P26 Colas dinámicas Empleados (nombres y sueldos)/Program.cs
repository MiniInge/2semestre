using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace P26_Colas_dinámicas_Empleados__nombres_y_sueldos_
{
    internal class Program
    {
        static void insercion()
        {
            int ver = 0;
            Console.Write("Nombre del empleado: ");//se captura el dato
            name = Console.ReadLine();
            if (llena())//condicion si aun no se llena que inserte el dato
            {
                names.Enqueue(name);//insercion de dato
                do//ciclo para que coloque el siguiente dato de la forma correcta
                {
                    Console.Write("Sueldo del empleado: $");
                    sueldo = Console.ReadLine();
                    if (double.TryParse(sueldo, out double pago))//si el dato es cualtipo numerico entrara en la condicion
                    {
                        sueldos.Enqueue(pago);//insercion del segundo dato
                        ver = 0;//le damos este valor para que rompa el ciclo
                    }
                    else
                    {
                        Console.WriteLine("Valor incorrecto...");//mensaje de error
                        ver = 1;//asignamos ese valor para que continue el ciclo
                    }
                } while (ver == 1);//condicion del cilo
                Console.WriteLine("Estudinate y calificacion ingresaso correctamente...");
            }
            else
            {
                Console.WriteLine("Ya no hay espacio...");//mensaje de que ya no hay espacio
            }
            Console.ReadKey();
        }
        static void eliminar()
        {
            if (names.Count == 0)//si esta vacia la cola mostrara el siguiente mensaje
            {
                Console.WriteLine("La cola esta vacia...");
            }
            else
            {
                //ante de eliminar los datos los guardamos en dato local para mostrar que dato se elimino
                string nombreEliminado = names.Dequeue();
                double sueldoEliminado = sueldos.Dequeue();
                Console.WriteLine("Empleados eliminados: [{0}], sueldo eliminado: [{1}]", nombreEliminado, sueldoEliminado);
            }
            Console.ReadKey();
        }
        static void busqueda()
        {
            //se inicializa estas colas dinamicas temporalmente
            Queue<double> sueldoTemp = new Queue<double>();
            Queue<string> nombreTemp = new Queue<string>();
            Console.WriteLine("Empleados con el sueldo menor a $1500: ");
            int contador = sueldos.Count;//al contador le asignamos el valor de la cantidad de datos que posee la cola
            while (contador > 0)//condicion para mostrar los datos
            {
                //se inicializa estas variables solo para mostrar los datos que se buscan  
                double sueldo = sueldos.Dequeue();
                string nombre = names.Dequeue();
                if (sueldo < 1500)//condicion para ver imprimir los valores correspondientes
                {
                    Console.WriteLine("nombre: {0}, sueldo: {1:c}", nombre, sueldo);
                }
                //aqui usamos las colas temporales para almacenar los dato borrados
                sueldoTemp.Enqueue(sueldo);
                nombreTemp.Enqueue(nombre);
                while (sueldoTemp.Count > 0)//y en este ciclo volverseso a dar a las colas originales
                {
                    sueldos.Enqueue(sueldoTemp.Dequeue());
                    names.Enqueue(nombreTemp.Dequeue());
                }
                contador--;//decrementamos para romper el ciclo
            }
            Console.ReadKey();
        }
        static void mostrar()
        {
            int x = 0;//incializacion de la variable para controlar el otro arreglo
            foreach (string name in names)//usamos este ciclo para para imprimir ambas colas
            {
                Console.WriteLine("Estudiante: {0} Sueldo: {1}", name, sueldos.ToArray()[x]);
                x++;//incrementamos para ir ver cada valor segun la posicion 
            }
            Console.ReadKey();
        }

        static bool llena()
        {
            return sueldos.Count < 10;
        }
        //inicializamos las colas y algunas variables globales necesarias
        static Queue<double> sueldos = new Queue<double>();
        static Queue<string> names = new Queue<string>();
        static string name = " ";
        static string sueldo = " ";

        static void Main(string[] args)
        {
            //inicializamos la unica variable que ocupamos
            int opc = 0;
            do
            {
                Console.Clear();//menu
                Console.Write("1)Altas\n2)Baja\n3)Mostrar todos los empleados\n4)Mostrar los empleados con un sueldo menor a $1500\n5)salida\nselecciona tu opción a ingresar: ");
                opc = int.Parse(Console.ReadLine());
                switch (opc)
                {
                    case 1:
                        insercion();//se llama el metodo correspondiente
                        break;
                    case 2:
                        eliminar();//se llama el metodo correspondiente
                        break;
                    case 3:
                        mostrar();//se llama el metodo correspondiente
                        break;
                    case 4:
                        busqueda();//se llama el metodo correspondiente
                        break;
                    case 5:
                        Console.WriteLine("Adios vuelva pronto...");
                        break;
                    default:
                        Console.WriteLine("Opcion no valida vuelvelo a intentar...");
                        break;
                }
            } while (opc != 5);
        }
    }
}