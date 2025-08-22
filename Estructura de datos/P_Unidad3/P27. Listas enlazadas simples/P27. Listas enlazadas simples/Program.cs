using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P27.Listas_enlazadas_simples
{
    internal class Program
    {
        class nodo
        {
            //campos de la clase necesarias
            public int dato { get; set; }
            public nodo dir { get; set; }
        }
        //variables basadas en los campos de la clase del nodo 
        static nodo i;
        static nodo f;
        static nodo t;
        //variable globales 
        static int temporal;
        static int edad;
        static int contador;
        static int opc = 0;

        static void insertar()
        {
            if (i == null)//si el nodo esta vacio se añade el primer valor
            {
                i = new nodo();//se llama desde el objeto iniciado 
                i.dato = edad;//se inserta el valor capturado al campo 
                f = i;//se copia el valor en otro nodo
                f.dir = null;//se corta este nodo
                contador++;
            }
            else
            {
                t = new nodo();//se llama desde el objeto iniciado 
                t.dato = edad;//se inserta el valor capturado al campo 

                // Verificar si el dato es menor al primer elemento
                if (t.dato < i.dato)
                {
                    t.dir = i;//la direccion proviene del nodo "i"
                    i = t;//se copia el valor en otro nodo
                }
                else
                {
                    //variables de la clase nodo auxiliares
                    nodo actual = i;
                    nodo anterior = null;

                    // Recorrer la lista hasta encontrar la posición adecuada
                    while (actual != null && t.dato > actual.dato)
                    {
                        anterior = actual;
                        actual = actual.dir;
                    }

                    // Insertar el nodo en la posición adecuada
                    anterior.dir = t;
                    t.dir = actual;
                }
                contador++;
            }
        }
        static void eliminar()
        {
            if (i == null)//si el nodo esta vacio se añade el primer valor
            {
                Console.WriteLine("Lista vacia...");
            }
            else
            {
                if (i == f)//si el nodo "i" tiene un dato entra aqui
                {
                    temporal = i.dato;//se le asigna el valor temporalmente
                    Console.WriteLine("Valor eliminado {0}", temporal);
                    /*i = null; f = null;*/ contador--;
                }
                else
                {
                    temporal = i.dato;
                    Console.WriteLine("Valor eliminado {0}", temporal);
                    t = i;
                    i = i.dir;
                    contador--;
                }
            }
        }
        static void imprimir()
        {
            Console.WriteLine("Lista tamaño de {0} dato(s)", contador);
            t = i;
            while (t != null)//miestras que el nodo no este vacio seguira en el ciclo
            {
                Console.WriteLine(t.dato);
                t = t.dir;
            }
        }

        static void Main(string[] args)
        {
            //Variables de los nodos se les asigna valores nulos
            f = null; i = null;
            do
            {
                Console.Write("1.insercion\n2.eliminacion\n3.Recorrido\n4.Salida\nEleccion: ");//menu
                opc = int.Parse(Console.ReadLine());
                switch (opc)
                {
                    case 1://captura de datos
                        do {
                            Console.Write("Dime la edad que vas a insertar: ");
                            if (int.TryParse(Console.ReadLine(), out edad))
                            {
                                opc = 1;
                                insertar();
                            }
                            else
                            {
                                Console.WriteLine("El valor ingresado no es entero vuelva a intentar...");
                                opc = 0;
                            }
                        } while (opc==0);
                        break;
                    case 2:
                        eliminar();
                        break;
                    case 3:
                        imprimir();
                        break;
                    case 4:
                        Console.WriteLine("Adios...");
                        break;
                    default:
                        Console.WriteLine("Tonto jsjsjs...");
                        break;
                }
            } while (opc != 4);
        }
    }
}