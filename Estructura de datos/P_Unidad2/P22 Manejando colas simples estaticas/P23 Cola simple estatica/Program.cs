using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P23_Cola_simple_estatica
{
    internal class Program
    {
        static void insertar()//proceso donde insertamos los valores
        {
            if (llena())//llamamos a la funcion "llena" para verificar si aun hay espacio en la cola
            {
                Console.WriteLine("No hay espacio para la cola...");
            }
            else//si hay espacio insertamos, y aumentamos las posiciones en "f" e "y" para que se vayan acomodando segun el avance del programa
            {
                ciudades[f] = ciudad;
                f++;
                i++;
            }
        }
        static void buscar()
        {
            if (vacio())//llamamos a otra funcion para verificar si esta vacio
            {
                Console.WriteLine("La cola esta vacia...");
            }
            else//si hay valores se hace un recorrido en la cola para encontrar el valor solicitados
            {
                for (int x = 0; x < ciudades.Length-1; x++)
                {
                    if (ciudad == ciudades[x])//condicion para encontrar el dato
                    {
                        Console.WriteLine("El nombre de la ciudad {0} fue encontrada en este arreglo", ciudad);
                        verificacion = true;//se le asigna a este valor booleano verdadero si se encontro
                    }
                }
                if (verificacion == false)//si no lo encontro con el valor predeterminado en falso mandara el siguiente mensaje
                {
                    Console.WriteLine("Su valor no fue encontrado...");
                }
            }
        }
        static void eliminar()//proceso para eliminar valores
        {
            if (vacio())//usamos la misma funcion para verificar si hay valores en la cola
            {
                Console.WriteLine("No hay valores para eliminar...");
            }
            else//al momento de eliminar lo hacemos con el null 
            {
                //en el arreglo se utiliza la variable "i" para ubicar el sitio donde queremos borrar
                Console.WriteLine("El valor {0} fue eliminado", ciudades[i]);
                ciudades[i] = null;
                f--;//se decrementa este para poder colocar el siguiente valor nuevo en su posicion y no gastar espacio
                i--;//se decrementa para continuar en la posicion debida en el espacio
            }
        }
        static void mostrar()//proceso donde imprimimos todos los valores accedidos
        {
            if (opcion == 1)//condicion si quiere ver todos los datos insertados
            {
                for (int x = 0; x < ciudades.Length - 1; x++)
                {
                    Console.Write(" [{0}] ",ciudades[x]);
                }
            }
            else//para ver los 5 primeros datos insertados
            {
                for (int x = 0; x < 5; x++)
                {
                    Console.Write(" [{0}] ",ciudades[x]);
                }
            }
        }
        static bool llena()//funcion donde verificamos si hay espacio
        {
            return f > ciudades.Length - 1;//si "f" es menor que el tamaño mandara un false donde entrara al else y si es mayor mandara un true
        }
        static bool vacio()//funcion donde verificamos si no hay valores
        {
            return i == -1;//mandara un true si "i" es igual a -1 y si no mandara un false
        }
        //globalizamos e inicializamos las variables y un vector
        static string[] ciudades = new string[30];
        static string ciudad = " ";
        static int opcion = 0;
        static int f = 0, i = -1;
        static bool verificacion = false;
        static void Main(string[] args)
        {
            do
            {//menu
                Console.Clear();
                Console.Write("Elije una opcion:\n1) Ingresar ciudad\n2) Eliminar una ciudad\n3) Buscar una ciudad\n4) Mostrar lista\n5) salida\nEscribe la opcion: ");//menu donde seleccion
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)//segun la variable elije que parte del proceso hara
                {
                    case 1://se captura los datos
                        Console.Write("Nombre de la ciudad: ");
                        ciudad = Console.ReadLine();
                        insertar();
                        break;
                    case 2:
                        eliminar();//se llama al proceso indicado
                        Console.ReadKey();
                        break;
                    case 3:
                        Console.Write("Nombre de la ciudad que quiere buscar: ");//se pregunta el valor por buscar
                        ciudad = Console.ReadLine();
                        buscar();//se llama al proceso indicado
                        Console.ReadKey();
                        break;
                    case 4:
                        Console.Write("1)Imprimir todo\t\t2)Imprimir los 5 primeros: ");
                        opcion=int.Parse(Console.ReadLine());
                        mostrar();//proceso donde se muestras todos ciertos datos o todos
                        Console.ReadKey();
                        break;
                    case 5:
                        Console.WriteLine("Enter para salir...");//mensaje de salida
                        Console.ReadKey();
                        break;
                    default:
                        Console.WriteLine("Opcion no valida...");//mensaje si se equivoco de opcion
                        Console.ReadKey();
                        break;
                }
            } while (opcion != 5);
        }
    }
}