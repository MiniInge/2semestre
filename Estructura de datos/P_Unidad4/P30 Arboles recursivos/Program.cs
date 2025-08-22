using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace P30_Arboles_recursivos
{
    class Nodo
    {//campos de la clase de nodo
        public string nombre;
        public Nodo Izquierda;
        public Nodo Derecha;
    }

    class arbolBinario
    {
        public Nodo Raiz;//campo de inicializado de la clase nodo
        public void Insertart(string mascotas)//metodo para insertar los valores
        {
            Raiz = InsertarRecursividad(Raiz, mascotas);//aqui se llama al metodo que va ser recursivo
        }
        private Nodo InsertarRecursividad(Nodo actual, string mascotas)
        {
            if (actual == null)//si el nodo acual esta vacio inserta el primer valor
            {
                actual = new Nodo { nombre = mascotas };//se le asigna aun campo del nodo actual el valor
                return actual;
            }
            else if (mascotas.CompareTo(actual.nombre) <= 0)//se compara si el nuevo valor es menor que el anterior
            {
                actual.Izquierda = InsertarRecursividad(actual.Izquierda, mascotas);
            }
            else if (mascotas.CompareTo(actual.nombre) > 0)
            {
                actual.Derecha = InsertarRecursividad(actual.Derecha, mascotas);//se compara si el nuevo valor es mayor que el anterior
            }
            return actual;//regresa un valor verificar que valor se encuentra en el momento para los if
        }

        public void Eliminar()
        {
            string mascota;//variable local
            Console.Write("Ingrese el nombre que quiere eliminar: ");
            mascota = Console.ReadLine();
            Raiz = EliminarRecursivo(Raiz, mascota);
            if (Raiz == null)//se verifica si el nodo esta vacio
            {
                Console.WriteLine("No hay nodo para eliminar....");
            }
        }

        private Nodo EliminarRecursivo(Nodo actual, string mascotas)
        {
            if (actual == null)//se verifica si el nodo esta vacio
            {
                Console.WriteLine("El valor no se encontro...");
                return actual;
            }
            if (mascotas.CompareTo(actual.nombre) < 0)//si el valor que se buscado es menor comparado con la raiz entrara aqui
            {
                actual.Izquierda = EliminarRecursivo(actual.Izquierda, mascotas);//se asigna valor hasta que le asigne el valor nulo
            }
            else if (mascotas.CompareTo(actual.nombre) > 0)//si el valor que se buscado es mayor comparado con la raiz entrara aqui
            {
                actual.Derecha = EliminarRecursivo(actual.Derecha, mascotas);//se asigna valor hasta que le asigne el valor nulo
            }
            else
            {//tipo 1
                if (actual.Izquierda == null && actual.Derecha == null)//si la raiz no tiene hijos entrara aqui
                {
                    actual = null;
                }
                else if (actual.Izquierda == null)//tipo 2
                {
                    actual = actual.Derecha;//si el lado izquierdo esta vacio se le asigna el lado derecho
                }
                else if (actual.Derecha == null)
                {
                    actual = actual.Izquierda;//si el lado izquierdo esta vacio se le asigna el lado derecho
                }
                else//tipo 3
                {//se llama a un metodo para ir evaluando donde se ubica el valor pequeño pasa sustituirlo en la raiz
                    string minValue = MinValorNodo(actual.Derecha);
                    actual.nombre = minValue;
                    actual.Derecha = EliminarRecursivo(actual.Derecha, minValue);
                }
                Console.WriteLine("Los nodos se han eliminado...");
            }
            return actual;
        }

        private string MinValorNodo(Nodo nodo)//en este metodo si compara el valor mientras que el lado izquierda no sea nulo entrara 
        {
            string minValor = nodo.nombre;
            while (nodo.Izquierda != null)
            {
                minValor = nodo.Izquierda.nombre;
                nodo = nodo.Izquierda;
            }
            return minValor;
        }

        public void RecorrerPreorden(Nodo nodo)//se imprime segun el formato en que se pide 
        {
            if (nodo != null)
            {
                Console.Write("[{0}] ", nodo.nombre);
                RecorrerPreorden(nodo.Izquierda);
                RecorrerPreorden(nodo.Derecha);
            }
        }

        public void RecorrerInorden(Nodo nodo)//se imprime segun el formato en que se pide 
        {
            if (nodo != null)
            {
                RecorrerInorden(nodo.Izquierda);
                Console.Write("[{0}] ", nodo.nombre);
                RecorrerInorden(nodo.Derecha);
            }
        }
        public void RecorrerPostOrden(Nodo nodo)//se imprime segun el formato en que se pide 
        {
            if (nodo != null)
            {
                RecorrerPostOrden(nodo.Izquierda);
                RecorrerPostOrden(nodo.Derecha);
                Console.Write("[{0}]", nodo.nombre);
            }
        }
        public void RecorrrerAmplitud()//se imprime segun el formato en que se pide con formato de colas dinamicas
        {
            if (Raiz == null)
            {
                Console.WriteLine("Esta vacio el arbol...");
            }
            Queue<Nodo> colaD = new Queue<Nodo>();
            colaD.Enqueue(Raiz);//se inserta el valor de la raiz
            Console.WriteLine("Recorrido Por amplitud");

            while (colaD.Count > 0)//mientras que la cola tenga un dato
            {
                Nodo nodo = colaD.Dequeue();//se elimina lo que hay en la cola y se agrega al arbol
                Console.WriteLine("{0} ", nodo.nombre);//se enseña el dato que esta en la raiz
                if (nodo.Izquierda != null)//si en el nodo izquierda no esta vacia se asigna el valor siguiente
                {
                    colaD.Enqueue(nodo.Izquierda);//se le asigna ese valor
                }
                if (nodo.Derecha != null)//si en el nodo izquierda no esta vacia se asigna el valor siguiente
                {
                    colaD.Enqueue(nodo.Derecha);//se le asigna ese valor
                }
            }
        }

        public void MostrarHijos(string mascota)
        {
            MostrarHijosRecursivos(Raiz, mascota);//se llama al metod recursivo
        }

        public void MostrarHijosRecursivos(Nodo nodo, string mascota)
        {
            if (nodo != null)//si el nodo no este vacio entrara
            {
                if (mascota.CompareTo(nodo.nombre) == 0)//se compara el valor pedido con el elemento
                {
                    Console.Write("Hijos de [{0}]: ", mascota);
                    if (nodo.Izquierda != null)//si el lado de ese nodo no es nulo entrara
                    {
                        Console.Write(nodo.Izquierda.nombre + " ");//se imprime el valor
                    }
                    if (nodo.Derecha != null)//si el lado de ese nodo no es nulo entrara
                    {
                        Console.Write(nodo.Derecha.nombre + " ");//se imprime el valor
                    }
                    Console.WriteLine();
                }//si no entra alguno if volvera a repetirse
                MostrarHijosRecursivos(nodo.Izquierda, mascota);
                MostrarHijosRecursivos(nodo.Derecha, mascota);
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //creacion del objeto y variables necesarias
            arbolBinario arbol = new arbolBinario();
            int opc;
            string nombre = " ";

            do
            {
                Console.Clear();
                {//menu
                    Console.WriteLine("1)Crear arbol\n2)Recorrer en Preorden\n3)Recorrer en Inorden\n4)Recorrer en Postorden\n5)Recorrer por amplitud\n6)Eliminar hijos\n7)Mostrar hijos\n8)Salir: ");
                    opc = int.Parse(Console.ReadLine());
                    switch (opc)
                    {
                        case 1:
                            Console.Write("Nombre de la mascota: ");
                            nombre = Console.ReadLine();
                            arbol.Insertart(nombre);//se llama al proceso
                            break;
                        case 2:
                            Console.WriteLine("Recorrido en Preorden:");
                            arbol.RecorrerPreorden(arbol.Raiz);//se llama al proceso
                            break;
                        case 3:
                            Console.WriteLine("Recorrido en Inorden:");
                            arbol.RecorrerInorden(arbol.Raiz);//se llama al proceso
                            break;
                        case 4:
                            Console.WriteLine("Recorrido en Postorden:");
                            arbol.RecorrerPostOrden(arbol.Raiz);//se llama al proceso
                            break;
                        case 5:
                            Console.WriteLine("Recorrido en Amplitud:");
                            arbol.RecorrrerAmplitud();//se llama al proceso
                            break;
                        case 6:
                            arbol.Eliminar();
                            break;
                        case 7:
                            Console.WriteLine("Escribe el nombre del padre que quiere revisar sus hijos: ");
                            nombre = Console.ReadLine();
                            arbol.MostrarHijos(nombre);
                            break;
                        case 8:
                            Console.WriteLine("Adios...");
                            break;
                        default:
                            Console.WriteLine("Opcion no valida vuelvelo a intentar...");
                            break;
                    }
                    Console.ReadKey();
                }
            } while (opc != 8);
        }
    }
}