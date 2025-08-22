using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pilas
{
    internal class Program
    {
        static void incersion(int elemento, ref int Top, int[] pila, bool v)//proceso donde se acumulan los datos
        {
            condicion(ref Top, v);//aqui llamamos a la funcion 
            if (v != false)//utilizamos un booleano para comprobar si aun puede entrar los datos
            {//la condicion la saltara si "v" llega ser false
                pila[Top] = elemento;//insertamos datos
                Top = Top + 1;//incremento de posicion
            }
            else
            {
                Console.WriteLine("Pila condicion");//mensaje de llenado de la pila
            }
        }
        static bool condicion(ref int top, bool v)//funcion donde llamamos unas variables
        {
            if (top < 5)//condicion para ver si aun hay espacio en la pila
            {
                v = true;//si el top es menor devuelve verdadero
            }
            else
            {
                v = false;//si el top es mayor devuelve falso
            }
            return v;
        }

        static void eliminar(ref int top, int[]pila)//metodo para eliminar el dato anterior
        {
            int aux;//como lo indica auxiliar
            if (top == -1)//condicion por si llegas a eliminar todos los datos
            {
                Console.WriteLine("Pila vacia");
            }
            else
            {
                top--;//aqui se hace el decremento para regresarme a la posicion anterior
                aux = pila[top];//aqui lo que hacemos es que al regresar a la posicion anterior se la damos como valor a esta variable
                Console.Write("El valor borrado fue: {0}", aux);//aqui imprimimos la variable que le asignamos
                pila[top] = 0;//ya que seguimos en la misma posicion borramos ese dato asignandole el valor 0
            }
        }

        static void Main(string[] args)
        {
            //inicializacion del vector y las variables
            int[] Pila = new int[5];
            int elemento = 0, Top = 0, op = 0;
            int menu = 1;
            bool v = true;

            do//ciclo del programa
            {
                Console.Clear();
                Console.Write("Opciones:\t1)Insertar\t2)mostrar\t3)salida\t4)eliminar dato\nEscoge una opcion: ");//menu
                op = int.Parse(Console.ReadLine());
                switch (op)
                {
                    case 1:
                        Console.Write("Dame una edad: ");//captura de edad
                        elemento = int.Parse(Console.ReadLine());
                        incersion(elemento, ref Top, Pila, v);//se llama al proceso para insertar los datos
                        Console.WriteLine("Presiona enter para continuar");
                        Console.ReadKey();
                        break;
                    case 2:
                        Console.WriteLine("Los valores insertados son mostrados:");//mostramos datos
                        for (int i = Top - 1; i >= 0; i--)//ciclo para imprimir
                        {
                            Console.WriteLine("{0}", Pila[i]);
                        }
                        Console.WriteLine("Presiona enter para continuar");
                        Console.ReadKey();
                        break;
                    case 3:
                        menu = 0;
                        Console.WriteLine("adios");//opcion de salida con mensaje
                        Console.ReadKey();
                        break;
                        case 4:
                        eliminar(ref Top, Pila);
                        Console.ReadKey();
                        break;
                    default:
                        Console.Write("Opcion no valida ");//opcion donde el usuario se equivoco
                        Console.ReadKey();
                        break;
                }

            } while (menu != 0);
        }
    }
}
