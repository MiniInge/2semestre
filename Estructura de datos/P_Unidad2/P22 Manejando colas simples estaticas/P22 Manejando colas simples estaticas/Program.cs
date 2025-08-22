using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P22_Manejando_colas_simples_estaticas
{
    internal class Program
    {
        static void insertar()//metodo donde insertamos los valores
        {
            if (llena())//llamamos al metodo llena para verificar si aun hay espacio en la cola
            {
                Console.WriteLine("No hay lugar...");
            }
            else //si hya espacio insertamos, y aumentamos las posiciones en "f" e "y" para que se vayan acomodando segun el avance del programa
            {
                calificaciones[f] = calificacion;
                f++;
                i++;
            }
        }

        static bool llena()//metodo donde verificamos si hya espacio
        {
            return f > calificaciones.Length-1;//si "f" es menor que el tamaño mandara un false donde entrara al else y si es mayor mandara un true
        }
        static bool vacio()//metodo donde verificamos si no hay valores
        {
            return i == -1;//mandara un true si "i" es igual a -1 y si no mandara un false
        }
        //funciona vacia
        static void eliminar()//metodo para eliminar valores
        {
            if (vacio())
            {
                Console.Write("No hay nada en la cola...");
            }
            else//al momento de eliminar lo hacemos con el null 
            {
                Console.WriteLine("Eliminado {0}", calificaciones[i]);
                calificaciones[i] = null;
                f--;//se decrementa este para poder colocar el siguiente valor nuevo en su posicion y no gastar espacio
                i--;//se decrementa para continuar en la posicion debida en el espacio
            }
        }

        static void buscar()//proceso para buscar
        {
            if (vacio())//usamos la misma condicion para verificar si hay valores en la cola
            {
                Console.WriteLine("No hay valores en la cola...");
                
            }
            else//wi hay valores se hace un recorrido en la cola para encontrar el valor solicitados
            {
                for (int x = 0; x < f; x++)
                {
                    if (calificacion == calificaciones[x])
                    {
                        Console.WriteLine("Valor encontrado {0}", calificacion);
                        verificacion = true;//se le asigna a este valor booleano verdadero si se encontro
                    }
                }
                if (verificacion == false)//si no lo encontro con el valor predeterminado en falso mandara el siguiente mensaje
                {
                    Console.WriteLine("El valor buscado en la pila no se encuntra...");
                }
            }
        }

        static void mostrar()//proceso donde imprimimos todos los valores accedidos
        {
            for (int x = 0; x < f; x++)
            {
                Console.WriteLine("{0}", calificaciones[x]);
            }
        }
        //globalizamos e inicializamos las variables y un vector
        static float?[] calificaciones = new float?[30];
        static float calificacion = 0;
        static int opcion = 0;
        static int f = 0, i = -1;
        static bool verificacion = false;

        static void Main(string[] args)
        {
            do
            {//menu
                Console.Clear();
                Console.Write("Elije una opcion:\n1) Ingresar calificacion\n2) Eliminar una calificacion\n3) Buscar una calificacion\n4) Mostrar lista\n5) salida\nEscribe la opcion: ");//menu donde seleccion
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)//segun la variable elije que parte del proceso hara
                {
                    case 1://se captura los datos
                        Console.Write("Calificacion: ");
                        calificacion = float.Parse(Console.ReadLine());
                        insertar();
                        break;
                    case 2:
                        eliminar();//se llama al proceso
                        Console.ReadKey();
                        break;
                    case 3:
                        Console.Write("Valor de la calificacion que quiere buscar: ");//se pregunta el valor por buscar
                        calificacion = float.Parse(Console.ReadLine());
                        buscar();
                        Console.ReadKey();
                        break;
                    case 4:
                        mostrar();//proceso donde se muestras todos los datos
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