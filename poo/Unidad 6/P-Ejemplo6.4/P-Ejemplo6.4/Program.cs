using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace P_Ejemplo6._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Abrir un FileStream en modo Create (crea un nuevo archivo) y crear un BinaryWriter.
            FileStream fileStream = new FileStream("datos.bin", FileMode.Create);
            BinaryWriter binaryWriter = new BinaryWriter(fileStream);

            // Captura del nombre del usuario y escritura en el archivo binario.
            Console.Write("Ingrese su nombre: ");
            string nombre = Console.ReadLine();
            binaryWriter.Write(nombre);

            // Captura de la edad del usuario y escritura en el archivo binario.
            Console.Write("Ingrese su edad: ");
            int edad = Convert.ToInt32(Console.ReadLine());
            binaryWriter.Write(edad);

            // Cerrar el BinaryWriter y el FileStream.
            binaryWriter.Close();
            fileStream.Close();

            // Abrir el archivo binario con un BinaryReader.
            fileStream = new FileStream("datos.bin", FileMode.Open);
            BinaryReader binaryReader = new BinaryReader(fileStream);

            // Leer el nombre y la edad del usuario del archivo.
            string nombreLeido = binaryReader.ReadString();
            int edadLeida = binaryReader.ReadInt32();

            // Mostrar el nombre y la edad del usuario en la consola.
            Console.WriteLine("Nombre: " + nombreLeido);
            Console.WriteLine("Edad: " + edadLeida);

            // Cerrar el BinaryReader y el FileStream.
            binaryReader.Close();
            fileStream.Close();
        }
    }
}