using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace programa12_practica_Unidad_1
{
    internal class Program
    {
        static double valor_area()
        {
            double lado = 0;
            double area = 0;
            // sacamos el valor de un cubo por tipo de funcion
            Console.Write("Dame el valor de uno de sus lados: ");
            lado = double.Parse(Console.ReadLine());
            area = Math.Pow(lado, 2);
            return area;
        }

        static void valor_cubo(ref double cubo)
        {
            // sacamos el valor de un cubo por tipo de procedimiento
            double area = 0;
            area = Math.Pow(cubo, 2);
            Console.WriteLine("El valor del area del cubo es de: {0}", area);
            Console.Write("Enter para seguir");
        }

        static void ciclo_do(ref int numero)
        {
            int cantidad = 50;
            // lista descendente del do-while
            do
            {
                cantidad = cantidad - numero;
                Console.WriteLine(cantidad);

            } while (cantidad >= 3);
            Console.Write("Enter para seguir");
        }
        static void ciclo_whi(ref int numero)
        {
            int cantidad = 50;
            // lista descendente del while
            while (cantidad >= 3)
            {
                cantidad = cantidad - numero;
                Console.WriteLine(cantidad);

            }
            Console.Write("Enter para seguir");
        }
        static void ciclo_for(ref int numero)
        {
            int cantidad = 50;
            // lista descendente del for
            for (int i = 0; cantidad >= 3; i++)
            {
                cantidad = cantidad - numero;
                Console.WriteLine(cantidad);
            }
            Console.Write("Enter para seguir");
        }

        static void arreglo_bidimensionanl(ref int filas, ref int columnas)
        {
            float suma = 0;
            double promedio = 0;
            float datos = 0;

            Random aleatorio = new Random();
            // iniciar la matriz
            int[,] matriz = new int[filas, columnas];

            // captura de datos de numero aleatorios
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    matriz[i, j] = aleatorio.Next(1, 9);
                }

            }

            // impresion de datos
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    datos = matriz[i, j];

                    Console.Write("{0}" + "\t", datos);

                }
                Console.WriteLine("\n");
            }
            // sumando los numeros
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    suma = suma + matriz[i, j];
                }
            }
            promedio = suma / 16;
            Console.WriteLine("la suma es de: {0}", suma);
            Console.WriteLine("el promedio es de: {0}", promedio);
            Console.Write("Enter para seguir");
        }

        static void Main(string[] args)
        {
            //Declaracion de variable
            double resultado = 0;
            double cubo = 0;
            int opcion = 0;
            int numero = 3;
            int renglon = 4;
            int columna = 4;
            //inicio del ciclo
            Console.WriteLine("Menú Practica Unidad 1");
            do
            {
                //menu
                Console.Write("1.Calcular el área de un cubo\t2.Desplegar sucesion de 3 entre 1 al 50\t3.Generar un arreglo bidimensional\t4.Salir ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.Write("1.Desea por el metodo de función\t2.Desea por el metodo de procedimiento ");
                        opcion = int.Parse(Console.ReadLine());
                        if (opcion == 1)
                        {
                            //metodo por funcion
                            resultado = valor_area();
                            Console.WriteLine("Valor del area del cubo es de: {0}", resultado);
                            Console.Write("Enter para seguir");
                        }
                        else
                        {
                            //metodo por procedimiento
                            Console.Write("Dame el valor de uno de sus lados: ");
                            cubo = double.Parse(Console.ReadLine());
                            valor_cubo(ref cubo);

                        }
                        break;
                    case 2:
                        Console.Write("¿Por cuál método quieres que se capture?\t1.do-while\t2.while\t3.for ");
                        opcion = int.Parse(Console.ReadLine());
                        //metodos hechos por procedimiento
                        if (opcion == 1)
                        {
                            ciclo_do(ref numero);
                            Console.Write("Enter para seguir");
                        }
                        else if (opcion == 2)
                        {
                            ciclo_whi(ref numero);
                            Console.Write("Enter para seguir");
                        }
                        else
                        {
                            ciclo_for(ref numero);
                            Console.Write("Enter para seguir");
                        }
                        break;
                    case 3:
                        //metodo hecho por procedimineto
                        arreglo_bidimensionanl(ref renglon, ref columna);
                        break;
                    default:
                        Console.WriteLine("Gracias por su atencion");
                        break;
                }
                if (opcion == 4)
                {
                    opcion = 1;
                }
                else
                {
                    opcion = 0;
                    Console.ReadKey();
                }
                    Console.Clear();
            } while (opcion == 0);

        }
    }
}
