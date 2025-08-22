using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P19_Pilas_con_metodos
{
    internal class Program
    {
        static void almacen(float?[]valores,float numero,bool x,ref int top)
        {
            comprobacion(x,ref top);
            if (x!=false)//condicion para salir
            {
                valores[top] = numero;//acumlacion en el vector
                top++;
                Console.WriteLine("Valor se inserto con exito a la pila...");
            }
            else
            {
                Console.Write("Pila llena ");
            }
        }

        static void impresion(float?[] valores, ref int top,float? mayor,float? menor)
        {

            Console.WriteLine("Impresion de los datos:");
            for(int i = top-1; i >= 0; i--)//impresion de datos insertados
            {
                Console.WriteLine(valores[i]);
            }
            Console.WriteLine();
            Console.WriteLine("suma del vector {0}", valores.Sum());//aqui con una funcion sumamos los valores del vector
            
            Console.WriteLine();
            //funciones para encontrar el maximo y el minimo
            mayor = valores.Max();
            menor = valores.Min();
            Console.WriteLine();
            Console.WriteLine("Valor mayor: {0} valor menor: {1}",mayor,menor);
        }

        static void eliminar(float?[] valores, float numero, bool x, ref int top)
        {
            float aux;//como lo indica auxiliar
            if (top == -1)//condicion por si llegas a eliminar todos los datos
            {
                Console.WriteLine("Pila vacia");
            }
            else
            {
                top--;//aqui se hace el decremento para regresarme a la posicion anterior
                aux = valores[top].Value;//aqui lo que hacemos es que al regresar a la posicion anterior se la damos como valor a esta variable
                Console.Write("El valor borrado fue: {0}", aux);//aqui imprimimos la variable que le asignamos
                valores[top] = null;//ya que seguimos en la misma posicion borramos ese dato asignandole el valor 0
            }
        }

        static void comprobacion( bool x,ref int top)
        {
            if (top < 7)//condicion para ver si cumple con la condicion del otro metodo
            {
                x= true;
            }
            else
            {
                x=false;
            }
        }

        static void Main(string[] args)
        {
            //vectores que acepta valores nulos y la inicializacion de variables
            float?[] valores = new float?[7];
            float numero = 0, mayor = 0, menor = 0;
            int menu = 1;
            int top = 0;
            bool x = true;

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
                        numero = float.Parse(Console.ReadLine());
                        almacen(valores, numero, x, ref top);
                        Console.ReadKey();
                        break;
                    case 2:
                        //llamamos a los metodos para imprimir los datos
                        impresion(valores, ref top,mayor,menor);
                        Console.ReadKey();
                        break;
                    case 3:
                        Console.WriteLine("Vuelva Pronto...");//mensaje de despedida
                        Console.ReadKey();
                        break;
                    case 4:
                        eliminar(valores, numero, x, ref top);//llamamos a su metodo correspondiente
                        Console.ReadKey();
                        break;
                    default:
                        Console.WriteLine("Te equivocaste, vuelvelo a intentar...");
                        Console.ReadKey();
                        break;
                }
            } while (menu!=3);
        }
    }
}