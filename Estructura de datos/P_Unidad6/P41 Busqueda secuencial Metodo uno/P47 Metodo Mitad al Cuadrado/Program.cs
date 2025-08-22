using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P47_Metodo_Mitad_al_Cuadrado
{
    internal class Program
    {
        //Declaracion de arreglos globales
        static int[] numEmpleados = new int[9];
        static int[] aux = new int[9];
        static int[] comp = new int[9];
        // Ejemplo de datos
        static int[] datos = { 74, 2, 23, 55, 42, 15, 7, 93, 25, 36 };

        // Crear una tabla hash
        static int tamañoTabla = 10;
        static int[] tablaHash = new int[tamañoTabla];
        static void Main(string[] args)
        {
            LlenadoMatriculaAleatorio();
            MostrarMatriculas();

            AritmeticaModular();

            MBusquedaMitadCuadrado();
            Console.ReadKey();
        }

        static void LlenadoMatriculaAleatorio()//se llenan el arreglo
        {
            Random rnd = new Random();
            for (int i = 0; i < numEmpleados.Length; i++)
            {
                numEmpleados[i] = rnd.Next(2200, 2300);
            }
        }

        static void MostrarMatriculas()//se muestra el arreglo con sus valores
        {
            Console.WriteLine("Mostrando Matriculas:");
            for (int i = 0; i < numEmpleados.Length; i++)
            {
                Console.WriteLine("Matricula {0}: {1}", i + 1, numEmpleados[i]);
            }
        }

        static void AritmeticaModular()
        {
            for (int i = 0; i < numEmpleados.Length; i++)
            {
                int indice = (numEmpleados[i] % aux.Length);//se saca el residuo de la cantidad que se encuentra en la posicion y se le asigna a indice

                // Manejo de colisiones usando exploración lineal
                while (aux[indice] != 0)//si existe un valor en la posicion del arreglo entrara a la condicion
                {
                    indice = (indice + 1) % aux.Length;//si el índice alcanza el final del arreglo, vuelve al principio, permitiendo una búsqueda circular.
                }

                aux[indice] = numEmpleados[i];
                comp[indice] = numEmpleados[i];


            }

        }

        static void MBusquedaMitadCuadrado()
        {
            //int indice = 0, INDICE = 0;
            int buscado = 0;
            //int auxi = 0;
            //string com = "";

            //int posicion = -1;





            // Aplicar hashing al cuadrado y almacenar en la tabla
            foreach (int dato in datos)
            {
                int indiceInicial = HashFuncion(dato, tamañoTabla);
                int indice = indiceInicial;

                // Aplicar hashing al cuadrado
                int cuadrado = 1;
                while (tablaHash[indice] != 0)
                {
                    indice = (indiceInicial + cuadrado * cuadrado) % tamañoTabla;
                    cuadrado++;
                }

                // Almacenar el dato en la tabla
                tablaHash[indice] = dato;
            }

            // Mostrar la tabla hash
            Console.WriteLine("Tabla Hash:");
            for (int i = 0; i < tamañoTabla; i++)
            {
                Console.WriteLine($"Índice {i}: {tablaHash[i]}");
            }

            // Introducir un valor y mostrar su hashing
            //int valorBuscado = 42;
            Console.Write("numero: ");
            buscado = int.Parse(Console.ReadLine());
            int indiceBuscado = ObtenerHashing(buscado, tamañoTabla);
            Console.WriteLine($"Hashing del valor {buscado}: {indiceBuscado}");
        }

        // Función de hash simple para este ejemplo
        static int HashFuncion(int valor, int tamañoTabla)
        {
            return valor % tamañoTabla;
        }

        // Función para obtener el hashing de un valor específico
        static int ObtenerHashing(int valor, int tamañoTabla)
        {
            int indiceInicial = HashFuncion(valor, tamañoTabla);
            int indice = indiceInicial;

            // Aplicar hashing al cuadrado
            int cuadrado = 1;
            while (tablaHash[indice] != valor)
            {
                indice = (indiceInicial + cuadrado * cuadrado) % tamañoTabla;
                cuadrado++;

                // Si hemos recorrido toda la tabla y no hemos encontrado el valor, salir del bucle
                if (cuadrado * cuadrado > tamañoTabla)
                {
                    Console.WriteLine($"El valor {valor} no está presente en la tabla hash.");
                    return -0; // o algún otro valor que indique que el valor no fue encontrado
                }
            }

            return indice;
        }
    }
}
