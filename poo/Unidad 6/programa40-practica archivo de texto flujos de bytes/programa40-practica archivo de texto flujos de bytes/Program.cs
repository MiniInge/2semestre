using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO; //librería necesaria para manejo de archivos

namespace programa40_practica_archivo_de_texto_flujos_de_bytes
{
    internal class Program
    {
        public class TextoBytes
        {
            //campos de la clase
            FileStream fs = null; //declaración flujo salida – escritura
            FileStream fe = null; //declaración flujo entrada - lectura
            byte[] bBuffer = new byte[81]; //arreglo tipo byte
            char[] cBuffer = new char[81]; //arreglo tipo char
            int nbytes = 0, car; //variables auxiliares 
            string nombre;
            //método 1

            public TextoBytes(string nombre)
            {
                this.nombre = nombre;
            }
            public void CrearArchivo()
            {
                try
                {
                    // Crea un flujo hacia el archivo texto.txt
                    fs = new FileStream("nombre", FileMode.Create, FileAccess.Write);
                    Console.WriteLine("Escriba el texto que desea almacenar en el archivo, al finalizar presione<enter>:");
                    while ((car = Console.Read()) != '\n' && (nbytes < bBuffer.Length))
                    {
                        bBuffer[nbytes] = (byte)car; //convierte en byte el carácter leído
                        nbytes++; //incrementa contar de bytes
                    }
                    // Escribe la línea de texto en el archivo.
                    fs.Write(bBuffer, 0, nbytes);
                }
                catch (IOException es)
                {
                    Console.WriteLine("Mensaje del Error: " + es.Message);
                    Console.WriteLine("Ruta del Error: " + es.StackTrace);
                }
                finally
                {
                    if (fs != null) fs.Close(); //cierra el flujo de escritura
                    Console.WriteLine("Se cerro la nota");// escribir un mensaje adecuado para el finally.
                }
            }//fin método creararchivo

            //continuación programa archivo texto bytes
            //método 2
            public void LeerArchivo()
            {
                try
                {
                    // Crea un flujo desde el archivo texto.txt
                    fe = new FileStream("nombre", FileMode.Open, FileAccess.Read);
                    // Lee del archivo una línea de texto
                    nbytes = fe.Read(bBuffer, 0, 81);
                    // Crea un objeto string con el texto leído
                    Array.Copy(bBuffer, cBuffer, bBuffer.Length);
                    String str = new String(cBuffer, 0, nbytes);
                    // Muestra el texto leído en pantalla
                    Console.WriteLine("\nCONTENIDO DEL ARCHIVO EN DISCO:");
                    Console.WriteLine(str);
                }
                catch (IOException le)
                {
                    Console.WriteLine("Mensaje del Error: " + le.Message);
                    Console.WriteLine("Ruta del Error: " + le.StackTrace);
                }
                finally
                {
                    if (fe != null) fe.Close(); //cierra el flujo de lectura
                    Console.WriteLine("Se cerro la nota");// escribir mensaje adecuado para el finally.
                }
            }// fin método leerarchivo
             //DESTRUCTOR DE LA CLASE
            ~TextoBytes()
            {
                Console.WriteLine("La carpeta notas se ah cerrado ");
            }
        }// fin clase textobytes

        static void Main(string[] args)
        {
            //declaracion de variable
            char opcion = ' ';
            string archivo = "";
            string nombre = "";

            TextoBytes text = new TextoBytes(archivo);

            do
            {
                try
                {
                    Console.WriteLine("a)Escribir un archivo\nb)Leer un archivo\nc)Salir del programa");
                    opcion = char.Parse(Console.ReadLine().ToLower());
                    switch (opcion)
                    {
                        case 'a':
                            Console.Write("Nombre del archivo:");
                            archivo = Console.ReadLine();
                            text.CrearArchivo();
                            break;
                        case 'b':
                            Console.Write("Dime el nombre del archivo que quiere abrir:");
                            nombre = Console.ReadLine();
                            if (nombre == archivo)
                            {
                                text.LeerArchivo();
                            }
                            break;
                        case 'c':
                            Console.Write("Enter para salir ");
                            break;
                        default:
                            Console.Write("opcion no valida ");
                            break;
                    }
                    Console.Write("Enter para continuar ");
                    Console.ReadKey();
                    Console.Clear();
                }
                catch (FormatException ex)
                {
                    Console.WriteLine("Mensaje del Error: " + ex.Message);
                    Console.WriteLine("Ruta del Error: " + ex.StackTrace);
                }

            } while (opcion != 'c');

            Console.ReadKey();
        }
    }
}
