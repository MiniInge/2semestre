using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P28_LES_ordenadas_ascendentemente
{
    internal class Program
    {
        // Clase Nodo que representa un nodo individual en la lista enlazada
        class Nodo
        {
            public string nombre; // Valor del nodo
            public Nodo siguiente; // Referencia al siguiente nodo en la lista

            public Nodo(string nombre)
            {
                this.nombre = nombre;
                this.siguiente = null;
            }
        }

        // Clase ListaEnlazada que administra la lista enlazada
        class ListaEnlazada
        {
            private Nodo i; // Referencia al primer nodo de la lista

            public ListaEnlazada()
            {
                i = null;
            }

            // Método para insertar un nuevo nodo al final de la lista
            public void Insertar(string nombre)
            {
                Nodo t = new Nodo(nombre);//se crea un nuevo nodo

                if (i == null)
                {
                    i = t;//se le asigna el valor del nodo anterior al inicial
                }
                else
                {
                    Nodo actual = i;
                    while (actual.siguiente != null)
                    {
                        actual = actual.siguiente;
                    }
                    actual.siguiente = t;
                }
            }

            // Método para eliminar un nodo de la lista
            public void Eliminar(string nombre)
            {
                if (i == null)
                {
                    Console.WriteLine("La lista está vacía.");
                    return;
                }

                if (i.nombre == nombre)
                {
                    i = i.siguiente;
                    Console.WriteLine("Se eliminó el elemento: " + nombre);
                    return;
                }

                Nodo actual = i;
                Nodo anterior = null;

                while (actual != null && actual.nombre != nombre)
                {
                    anterior = actual;
                    actual = actual.siguiente;
                }

                if (actual == null)
                {
                    Console.WriteLine("El elemento no se encontró en la lista.");
                    return;
                }

                anterior.siguiente = actual.siguiente;
                Console.WriteLine("Se eliminó el elemento: " + nombre);
            }

            // Método para recorrer y mostrar los elementos de la lista
            public void Recorrer()
            {
                if (i == null)
                {
                    Console.WriteLine("La lista está vacía.");
                    return;
                }

                Nodo actual = i;
                while (actual != null)
                {
                    Console.WriteLine(actual.nombre);
                    actual = actual.siguiente;
                }
            }
        }

        static void Main(string[] args)
        {
            ListaEnlazada lista = new ListaEnlazada();//se crea un objeto para manejar los metodos

            int opcion = 0;
            while (opcion != 4)
            {
                Console.WriteLine("MENU DE OPCIONES");
                Console.WriteLine("1. Inserción\n2. Eliminación\n3. Recorrido\n4. Salida");
                Console.WriteLine("Ingrese una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el nombre a insertar: ");
                        string nombreInsertar = Console.ReadLine();
                        lista.Insertar(nombreInsertar);
                        break;
                    case 2:
                        Console.Write("Ingrese el nombre a eliminar: ");
                        string nombreEliminar = Console.ReadLine();
                        lista.Eliminar(nombreEliminar);
                        break;
                    case 3:
                        Console.WriteLine("Elementos en la lista:");
                        lista.Recorrer();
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