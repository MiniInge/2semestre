using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Ejemplo6._3._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Abrir el archivo para lectura
            StreamReader archivo = new StreamReader("ejemplo.txt");

            // Leer el contenido completo del archivo y guardarlo en una variable
            string contenido = archivo.ReadToEnd();

            // Mostrar el contenido en la consola
            Console.WriteLine(contenido);

            // Cerrar el archivo
            archivo.Close();

            Console.ReadKey();
        }
    }
}
