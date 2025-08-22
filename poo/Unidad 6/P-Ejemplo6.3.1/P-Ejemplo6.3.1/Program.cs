using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Ejemplo6._3._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Abrir el archivo para lectura
            FileStream archivo = new FileStream("ejemplo.txt", FileMode.Open, FileAccess.Read);

            // Crear un buffer para almacenar los bytes leídos del archivo
            byte[] buffer = new byte[1024];

            // Leer los bytes del archivo y almacenarlos en el buffer
            int bytesRead = archivo.Read(buffer, 0, buffer.Length);

            // Convertir los bytes leídos en una cadena de texto
            string texto = System.Text.Encoding.Default.GetString(buffer);

            // Mostrar el texto en la consola
            Console.WriteLine(texto);

            // Cerrar el archivo
            archivo.Close();

            Console.ReadKey();
        }
    }
}
