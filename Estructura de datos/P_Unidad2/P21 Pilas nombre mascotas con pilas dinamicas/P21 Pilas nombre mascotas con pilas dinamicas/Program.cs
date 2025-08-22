using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P21_Pilas_nombre_mascotas_con_pilas_dinamicas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //inicializacion de la pila y las variables necesarias
            Stack<string> nombre = new Stack<string>(40);
            int opcion = 0;
            string nombreP = " ";
            string mascota = " ";

            do
            {
                //menu
                Console.Write("\n1)Insertar mascotas\n2)eliminar mascotas\n3)buscar mascotas\n4)mostrar mascotas\n5)salida\nelije la opcion: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        if (nombre.Count()< 40)//condicion para verificar que aun hay espacio
                        {
                            Console.Write("Nombre de tu perro: ");
                            nombreP = Console.ReadLine();
                            nombre.Push(nombreP);//insertamos valores
                        }
                        else
                        {
                            Console.WriteLine("La pila esta llena...");
                        }
                        Console.WriteLine("Presiona enter para continuar...");
                        Console.ReadKey();
                        break;
                    case 2:
                        if (nombre.Count() >0)//condicion para mostrar la condicion de si se borra el dato o si ya no hay mas datos
                        {
                            Console.WriteLine("\nNombre eliminado {0} con exito...\n", nombre.Pop());
                        }
                        else
                        {
                            Console.WriteLine("Esta vacia la pila...");
                        }
                        Console.WriteLine("Presiona enter para continuar...");
                        Console.ReadKey();
                        break;
                    case 3:
                        Console.Write("Nombre de la mascota que busca: ");
                        mascota = Console.ReadLine();
                        if (nombre.Contains(mascota) == true)//condicion para buscar el valor solicitado
                        {
                            Console.WriteLine("\nBandera Encendida");
                            Console.WriteLine("El nombre fue encontrado: {0}\n", mascota);
                        }
                        else
                        {
                            Console.WriteLine("\nBandera apagada");
                            Console.WriteLine("No se encontro el nombre: {0}\n", mascota);
                        }
                        Console.WriteLine("Presiona enter para continuar...");
                        Console.ReadKey();
                        break;
                    case 4:
                        foreach (string nombres in nombre)//ciclo para imprimir todos los datos del ciclo
                        {
                            Console.WriteLine(nombres);
                        }
                        Console.ReadKey();
                        break;
                    case 5:
                        Console.WriteLine("Hasta luego...");//mensaje de despedida
                        break;
                    default:
                        //mensaje sobre opcion no valida
                        Console.WriteLine("La opcion que insertaste es incorrecta...");
                        Console.WriteLine("Presiona enter para continuar...");
                        Console.ReadKey();
                        break;
                }
                Console.Clear();
            } while (opcion != 5);//condicion para romper el ciclo del programa
        }
    }
}
