using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Ejemplo6._1_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Crear o abrir un archivo
            string fileName = "info.txt";
            StreamWriter writer = new StreamWriter(fileName);
            writer.WriteLine("Escribir información en el archivo");
            writer.Close();

            // Leer desde el archivo
            StreamReader reader = new StreamReader(fileName);
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
            reader.Close();

            Console.ReadKey();
        }
    }
}
