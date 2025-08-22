using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace programa41_práctica_archivo_de_texto_flujos_de_caracteres
{
    internal class Program
    {
        public class TextoCaracteres
        {
            //campos de la clase
            StreamWriter sw = null; //declaración flujo de escritura
            StreamReader sr = null; //declaración flujo de lectura
            
            string str; //variable auxiliar
            //método 1
            public TextoCaracteres(string str)
            {
                this.str = str;
            }

            public void CrearArchivo()
            {
                try
                {
                    // Crea flujo de escritura hacia el archivo doc.txt, si el archivo existe sobreescribe su contenido.
                    sw = new StreamWriter("doc.txt");
                    Console.WriteLine("Escriba las líneas de texto para almacenar en el archivo.\n" + "Finalice cada línea pulsando la tecla<enter>.\n" +"Para finalizar la escritura pulse sólo la tecla <ENTER>.\n");
                    // Lee una línea de la entrada estándar
                    str = Console.ReadLine();
                    // Mientras la cadena str no esté vacía escribe en el archivo
                    while (str.Length != 0)
                    {
                        // Escribe la línea leída en el archivo
                        sw.WriteLine(str);
                        // Lee la línea siguiente de la entrada estándar
                        str = Console.ReadLine();
                    }
                }
                catch (IOException es)//excepcion
                {
                    Console.WriteLine("Mensaje del Error: " + es.Message);
                    Console.WriteLine("Ruta del Error: " + es.StackTrace);
                }
                finally
                {
                    // Cierra el flujo de escritura
                    if (sw != null) sw.Close();
                    Console.WriteLine("El archivo se guardado y cerrado");//escribir mensaje adecuado para el finally
                }
            }//fin método creararchivo
             //continuación clase archivo de texto flujo de caracteres
             //método 2
            public void LeerArchivo()
            {
                try
                {
                    // Crea flujo de lectura desde el archivo doc.txt
                    sr = new StreamReader("doc.txt");
                    // Lee del archivo una línea de texto
                    str = sr.ReadLine();
                    // Mientras la cadena str no esté vacía lee en el archivo
                    while (str != null)
                    {
                        // Muestra la línea leída y lee la línea siguiente del archivo
                        Console.WriteLine(str);
                        str = sr.ReadLine();
                    }
                }
                catch (IOException le)//excepcion
                {
                    Console.WriteLine("Mensaje del Error: " + le.Message);
                    Console.WriteLine("Ruta del Error: " + le.StackTrace);
                }
                finally
                {
                    if (sr != null) sr.Close(); // Cierra el flujo de lectura
                    Console.WriteLine("El archivo se ah cerrado");//escribir mensaje adecuado para el finally
                }
            }//fin método leerarchivo
            ~TextoCaracteres()
            {
                Console.WriteLine("la memoria se ha liberado");
            }//DESTRUCTOR DE LA CLASE
        }//fin clase textocaracteres

        static void Main(string[] args)
        {
            //declaracion de variable
            char opcion = ' ';
            string archivo = "";
            string nombre = "";

            TextoCaracteres text = new TextoCaracteres(nombre);//objeto

            do
            {
                try
                {
                    Console.WriteLine("a)Escribir un archivo\nb)Leer un archivo\nc)Salir del programa");//menu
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
                catch (FormatException ex)//excepcion
                {
                    Console.WriteLine("Mensaje del Error: " + ex.Message);
                    Console.WriteLine("Ruta del Error: " + ex.StackTrace);
                }

            } while (opcion != 'c');

            Console.ReadKey();
        }
    }
}
