using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P20.Pilas_estaticas_con_numeros
{
    internal class Program
    {
        static void almacen()
        {
            //comprobacion(x, ref top);
            if (comprobacion())//condicion para salir
            {
                int variable = 0;

                if (x == int.TryParse(numero, out variable))
                {
                    valores[top] = variable;//acumulacion en el vector
                    top++;
                    Console.WriteLine("El valor si es entero...");
                    Console.WriteLine("Valor se inserto con exito a la pila...");
                }
                else
                {
                    Console.WriteLine("Valor no valido...");
                }
            }
            else
            {
                Console.Write("Pila llena ");
            }
        }

        static void impresion()
        {
            Console.WriteLine("Impresion de los datos:");
            for (int i = top - 1; i >= 0; i--)//impresion de datos insertados
            {
                Console.WriteLine(valores[i]);
            }
        }

        static void eliminar()
        {
            float aux;//como lo indica auxiliar
            if (top == 0)//condicion por si llegas a eliminar todos los datos
            {
                Console.WriteLine("Pila vacia");
            }
            else
            {
                top--;//aqui se hace el decremento para regresarme a la posicion anterior
                aux = valores[top];//aqui lo que hacemos es que al regresar a la posicion anterior se la damos como valor a esta variable
                Console.Write("El valor borrado fue: {0}", aux);//aqui imprimimos la variable que le asignamos
                valores[top] = 0;//ya que seguimos en la misma posicion borramos ese dato asignandole el valor 0
            }
        }

        static bool comprobacion()
        {
            if (top < 100)//condicion para ver si cumple con la condicion del otro metodo
            {
                return x = true;
            }
            else
            {
                return x = false;
            }
        }

        //vectores que acepta valores nulos y la inicializacion de variables
        static int[] valores = new int[100];
        static string numero = " ";
        static int menu = 1;
        static int top = 0;
        static bool x = true;
        static void Main(string[] args)
        {
            do
            {
                Console.Clear();
                //Menu
                Console.Write("Elije una opcion:\n1)Insertar valor\n2)imprimir valores\n3)salir\n4)eliminar valor\neleccion: ");
                menu = int.Parse(Console.ReadLine());
                switch (menu)
                {
                    case 1:
                        //captura de datos
                        Console.Write("Dame un numero: ");
                        numero = Console.ReadLine();
                        almacen();
                        Console.ReadKey();
                        break;
                    case 2:
                        //llamamos a los metodos para imprimir los datos
                        impresion();
                        Console.ReadKey();
                        break;
                    case 3:
                        Console.WriteLine("Vuelva Pronto...");//mensaje de despedida
                        Console.ReadKey();
                        break;
                    case 4:
                        eliminar();//llamamos a su metodo correspondiente
                        Console.ReadKey();
                        break;
                    default:
                        Console.WriteLine("Te equivocaste, vuelvelo a intentar...");
                        Console.ReadKey();
                        break;
                }

            } while (menu != 3);
        }
    }
}