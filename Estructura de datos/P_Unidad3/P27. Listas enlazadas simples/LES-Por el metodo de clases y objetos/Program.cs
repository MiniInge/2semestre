using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LES_Por_el_metodo_de_clases_y_objetos
{
    internal class Program
    {
        class Nodo
        {
            public string nombre { get; set; }// Valor del nodo
            public Nodo siguiente;// Referencia al siguiente nodo en la lista
        }
        //globalizacion de variables
        static string nombre;
        static Nodo inicio;
        static Nodo t;

        class ListaEnlazada
        {
            public void Insertar()
            {
                if (inicio == null || nombre.CompareTo(inicio.nombre) < 0)//vemos si esta vacio
                {
                    t = new Nodo();
                    t.nombre = nombre;
                    t.siguiente = inicio;
                    inicio = t;
                }
                else//aqui entramos si no esta vacio 
                {
                    Nodo actual = inicio;
                    while (actual.siguiente != null && nombre.CompareTo(actual.siguiente.nombre) >= 0)//aqui ordenamos los datos
                    {
                        actual = actual.siguiente;
                    }//asignamos valores
                    t = new Nodo();
                    t.nombre = nombre;
                    t.siguiente = actual.siguiente;
                    actual.siguiente = t;
                }
            }

            public void Eliminar(string nombre)
            {
                if (inicio == null)//mensaje si esta vacia
                {
                    Console.WriteLine("La lista está vacía.");
                    return;
                }

                if (inicio.nombre == nombre)//mensaje de eliminacion si solo hay un dato
                {
                    inicio = inicio.siguiente;
                    Console.WriteLine("Se eliminó el elemento: " + nombre);
                    return;
                }

                Nodo actual = inicio;
                Nodo anterior = null;

                while (actual != null && actual.nombre != nombre)//si busca el dato solicitado
                {
                    anterior = actual;
                    actual = actual.siguiente;
                }

                if (actual == null)
                {
                    Console.WriteLine("El elemento no se encontró en la lista.");
                    return;
                }
                //se cambia la direccion del nodo
                anterior.siguiente = actual.siguiente;
                Console.WriteLine("Se eliminó el elemento: " + nombre);
            }

            public void Recorrer()
            {
                if (inicio == null)//mensaje si esta vacio
                {
                    Console.WriteLine("La lista está vacía.");
                    return;
                }

                Nodo actual = inicio;
                while (actual != null)//mostrar todos los datos
                {
                    Console.WriteLine(actual.nombre);
                    actual = actual.siguiente;
                }
            }
        }

        static void Main(string[] args)
        {
            ListaEnlazada lista = new ListaEnlazada();//objeto donde llamamos los metodos
            //use este objeto para saber si se puede utilizar conocimineto de p.o.o.
            int opcion = 0;
            while (opcion != 4)
            {
                Console.WriteLine("MENU DE OPCIONES");//menu
                Console.WriteLine("1. Inserción\n2. Eliminación\n3. Recorrido\n4. Salida");
                Console.WriteLine("Ingrese una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el nombre a insertar: ");//captura de datos
                        nombre = Console.ReadLine();
                        lista.Insertar();//se llama al metodo
                        break;
                    case 2:
                        Console.Write("Ingrese el nombre a eliminar: ");//se busca el nombre que se quiere eliminar
                        string nombreEliminar = Console.ReadLine();
                        lista.Eliminar(nombreEliminar);//se llama al metodo
                        break;
                    case 3:
                        Console.WriteLine("Elementos en la lista:");
                        lista.Recorrer();//se llama al metodo
                        break;
                    case 4:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Intente nuevamente.");
                        break;
                }
                Console.WriteLine();
            }
        }
    }
}