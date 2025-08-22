using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P24_Manejando_colas_dobles
{
    internal class Program
    {
        static void insertar()
        {
            //inicializacion 
            int inserta= 0;
            float sueldo = 0;
            do
            {//se captura el daot
                Console.Write("Sueldo que insertara: ");
                sueldo = float.Parse(Console.ReadLine());
                if (fin < 0 || frente < sueldos.Length - 1)//condicion para ver si hay espacio
                {
                    if (centro == 0)//condicion para poner el prime dato en el medio
                    {
                        centro = (sueldos.Length - 1) / 2;
                        sueldos[centro] = sueldo;
                        frente = centro; fin = centro; i = centro; f = centro;//aqui las variables globares le damos el valor del centro para empezar a isertar o eliminar
                    }
                    else
                    {//esta condicion es por si la posicion de en medio ya posee un dato
                        Console.Write("1)Izquierda\n2)Derecha\nLado que va a insertar el valor: ");
                        lado = int.Parse(Console.ReadLine());
                        if (lado == 1)//condicion para ponerlo en la izquierda
                        {
                            if (fin>0) {//condicion para verificar si ese lado se lleno
                                fin--;//se decrementa para que se mueva a la posicion deseada
                                sueldos[fin] = sueldo;//se inserta en la posicion el dato
                            }
                            else//condicion de llenado
                            {
                                Console.WriteLine("No hay espacio de ese lado intentalo insertar del otro lado...");
                            }
                        }
                        else if (lado == 2)//condicion para ponerlo en la derecha
                        {
                            if (frente < sueldos.Length - 1)//condicion para verificar si ese lado se lleno
                            {
                                frente++;//se incrementa para que se mueva a la posicion deseada
                                sueldos[frente] = sueldo;//se inserta en la posicion el dato
                            }
                            else//condicion de llenado
                            {
                                Console.WriteLine("No hay espacio de ese lado intentalo insertar del otro lado...");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Valor incorrecto...");
                        }
                    }
                }
                else//mensaje de llenado por completo
                {
                    Console.WriteLine("Cola llena por completo...");
                    Console.ReadKey();
                    break;
                }
                Console.Write("Desea seguir insertando 1)si  2)no: ");
                inserta = int.Parse(Console.ReadLine());
            } while (inserta != 2);
        }
        static void eliminar()
        {
            int eliminar = 0;//inicializacion de la variable local
            do
            {
                if (f > 0 || i < sueldos.Length - 1)//condicion para verificar si hay datos
                {
                    if (centro != 0)//condicion para eliminar el primer dato que se encuntra en el medio
                    {
                        Console.WriteLine("Valor eliminado {0}", sueldos[centro]);
                        sueldos[centro] = null;//se elimina asignadole el valor null
                        centro = 0;
                    }
                    else
                    {
                        Console.Write("Lado a eliminar 1)izquierda  2)derecha: ");
                        lado = int.Parse(Console.ReadLine());
                        if (lado == 1)//condicion para verificar a que lado quiere eliminar el dato despues del primer dato
                        {
                            f--;//se decrementa para continuar con el siguiente dato
                            Console.WriteLine("Sueldo eliminado: {0}", sueldos[f]);
                            sueldos[f] = null;//se elimina asignadole el valor null
                        }
                        else if (lado == 2)//condicion para verificar a que lado quier eliminar el dato
                        {
                            i++;//se incrementa para continuar con el siguiente dato
                            Console.WriteLine("Sueldo eliminado: {0}", sueldos[i]);
                            sueldos[i] = null;//se elimina asignadole el valor null
                        }
                        else
                        {
                            Console.WriteLine("No hay espacio...");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Cola vacia...");
                }
                Console.Write("Desea otra eliminacion 1)si  2)no: ");
                eliminar=int.Parse(Console.ReadLine());
            } while (eliminar != 2);
        }
        static void mostrar()
        {
            for(int x = 0; x < sueldos.Length - 1; x++)//ciclo para mostrar todos los datos
            {
                Console.Write(" [{0}] ", sueldos[x]);
            }
        }

        //globalizamos e inicializamos las variables y un vector
        static float?[] sueldos = new float?[12];
        static int lado = 0;
        static int centro = 0;
        static int opcion = 0;
        static int f = 0, i = -1, frente = 0, fin = -1;

        static void Main(string[] args)
        {
            do
            {//menu
                Console.Clear();
                Console.Write("Elije una opcion:\n1) Ingresar sueldo\n2) Eliminar una sueldo\n3) Mostrar lista\n4) salida\nEscribe la opcion: ");//menu donde seleccion
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)//segun la variable elije que parte del proceso hara
                {
                    case 1:
                        insertar();
                        break;
                    case 2:
                        eliminar();//se llama al proceso indicado
                        Console.ReadKey();
                        break;
                    case 3:
                        mostrar();//proceso donde se muestras todos ciertos datos o todos
                        Console.ReadKey();
                        break;
                    case 4:
                        Console.WriteLine("Enter para salir...");//mensaje de salida
                        Console.ReadKey();
                        break;
                    default:
                        Console.WriteLine("Opcion no valida...");//mensaje si se equivoco de opcion
                        Console.ReadKey();
                        break;
                }
            } while (opcion != 4);//para romper el ciclo
        }
    }
}