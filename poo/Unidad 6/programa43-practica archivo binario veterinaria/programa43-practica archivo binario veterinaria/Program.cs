using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;//libreria necesaria para el manejo de archivos

namespace programa43_practica_archivo_binario_veterinaria
{
    internal class Program
    {
        //clase
        class Veterinaria
        {
            BinaryWriter bw = null; //flujo salida - escritura de datos
            BinaryReader br = null; //flujo entrada - lectura de datos
            //campos
            string nombre;
            string Nombredelamascota;
            string Raza;
            string Color;
            short Edad;
            string Padecimiento;
            short DíasHospitalizado;
            float CostoXDía;

            public void CrearArchivo(string Archivo)//proceso
            {
                int contador = 0;
                char respuesta;//variable local método
                nombre = Archivo;

                try
                {
                    //creación del flujo para escribir datos al archivo
                    bw = new BinaryWriter(new FileStream(Archivo, FileMode.Create, FileAccess.Write));
                    do                    //captura de datos
                    {
                        Console.Write("Nombre de la mascota: ");
                        Nombredelamascota = Console.ReadLine();
                        Console.Write("Raza del perro: ");
                        Raza = Console.ReadLine();
                        Console.Write("Color del perro: ");
                        Color = Console.ReadLine();
                        Console.Write("Edad del perro en meses: ");
                        Edad = short.Parse(Console.ReadLine());
                        Console.Write("Padecimineto del perro: ");
                        Padecimiento = Console.ReadLine();
                        Console.Write("Dias Hospitalizado del perro: ");
                        DíasHospitalizado = short.Parse(Console.ReadLine());
                        Console.Write("Costo del dia: ");
                        CostoXDía = float.Parse(Console.ReadLine());
                        //escribe los datos al archivo en disco
                        bw.Write(Nombredelamascota);
                        bw.Write(Raza);
                        bw.Write(Color);
                        bw.Write(Edad);
                        bw.Write(Padecimiento);
                        bw.Write(DíasHospitalizado);
                        bw.Write(CostoXDía);

                        Console.ReadKey();
                        Console.WriteLine("Deseas Almacenar otro registro (s/n)");
                        respuesta = char.Parse(Console.ReadLine().ToLower());
                        Console.WriteLine("Enter para continuar");
                        Console.Clear();
                        contador++;

                    } while (respuesta == 's' || contador < 3);

                }
                catch (IOException EX)//excepcion
                {
                    Console.WriteLine("\nError : " + EX.Message);
                    Console.WriteLine("\nRuta : " + EX.StackTrace);
                }
                catch (FormatException ex)//excepcion
                {
                    Console.WriteLine("\nError : " + ex.Message);
                    Console.WriteLine("\nRuta : " + ex.StackTrace);
                }
                finally//cierra flujo escritura
                {
                    if (bw != null)
                    {
                        bw.Close();
                        Console.Write("\nPresione <enter> para terminar la Escritura de Datos y regresar al Menu.");
                        Console.ReadKey();
                    }

                }
            }

            public void LeerArchivo(string archivo)//proceso
            {
                nombre = archivo;
                try
                {
                    if (File.Exists(archivo))//verifica si existe el archivo
                    {
                        //creación flujo para leer datos del archivo
                        br = new BinaryReader(new FileStream(archivo, FileMode.Open, FileAccess.Read));
                        do
                        {
                            //lectura de registros mientras no llegue al EndOfFile
                            Nombredelamascota = br.ReadString();
                            Raza = br.ReadString();
                            Color = br.ReadString();
                            Edad = br.ReadInt16();
                            Padecimiento = br.ReadString();
                            DíasHospitalizado = br.ReadInt16();
                            CostoXDía = br.ReadSingle();
                            //muestra los datos en pantalla
                            Console.WriteLine("El nombre de la mascota: {0}", Nombredelamascota);
                            Console.WriteLine("Raza de la mascota: {0}", Raza);
                            Console.WriteLine("Color de la mascota: {0}", Color);
                            Console.WriteLine("Edad de la mascota en meses: {0}", Edad);
                            Console.WriteLine("Padecimineto de la mascota: {0}", Padecimiento);
                            Console.WriteLine("Dias de Hospitalizacion de la mascota: {0}", DíasHospitalizado);
                            Console.WriteLine("Costo por dia hospitalizacion: {0}", CostoXDía);
                            Console.WriteLine("Pago de liberacion de la mascota: {0:c}", (DíasHospitalizado * CostoXDía));
                            Console.WriteLine("Enter para continuar");
                            Console.ReadKey();
                            Console.Clear();

                        } while (true);
                    }
                    else
                    {
                        Console.WriteLine("\n\nEl Archivo " + archivo + " No Existe en el Disco!!");
                        Console.Write("\nPresione <enter> para Continuar...");
                        Console.ReadKey();
                    }
                }
                catch (EndOfStreamException)
                {
                    Console.WriteLine("\n\nFin del Listado de Mascotas");
                    Console.Write("\nPresione <enter> para Continuar...");
                    Console.ReadKey();
                }
                catch (IOException EX)//excepcion
                {
                    Console.WriteLine("\nError : " + EX.Message);
                    Console.WriteLine("\nRuta : " + EX.StackTrace);
                }
                finally//cierra flujo escritura
                {
                    if (br != null)
                    {
                        br.Close();
                        Console.Write("\nPresione <enter> para terminar la Escritura de Datos y regresar al Menu.");
                        Console.ReadKey();
                    }

                }
            }

            ~Veterinaria()
            {
                Console.WriteLine("\nMemoria Liberada Archivo Binario: " + nombre);
            }
        }

        static void Main(string[] args)
        {
            //declaración variables auxiliares
            string archivo = null;
            char opcion = 'A';
            char respuesta = 's';

            //creación del objeto
            Veterinaria veterinario = new Veterinaria();
            //Menu de Opciones
            do
            {
                try
                {
                    //menu
                    Console.WriteLine("\n*** ARCHIVO BINARIO EMPLEADOS***");
                    Console.WriteLine("a.- Creación de un Archivo.");
                    Console.WriteLine("b.- Lectura de un Archivo.");
                    Console.WriteLine("c.- Salida del Programa.");

                    Console.Write("\nQue opción deseas: ");
                    opcion = char.Parse(Console.ReadLine().ToLower());

                    switch (opcion)
                    {
                        case 'a':
                            //bloque de escritura
                            try
                            {
                                //captura nombre archivo

                                Console.Write("\nAlimenta el Nombre del Archivo a Crear: ");
                                archivo = Console.ReadLine().ToLower();
                                //verifica si esxiste el archivo

                                if (File.Exists(archivo))
                                {
                                    Console.Write("\nEl Archivo Existe!!,Deseas Sobreescribirlo(s / n) ? ");
                                    respuesta = Char.Parse(Console.ReadLine());
                                }
                                if (respuesta == 's')
                                {
                                    veterinario.CrearArchivo(archivo);
                                }
                            }
                            catch (IOException e)//excepcion
                            {
                                Console.WriteLine("\nError : " + e.Message);

                                Console.WriteLine("\nRuta : " + e.StackTrace);
                            }
                            break;
                        case 'b':
                            //bloque de lectura

                            try
                            {
                                //captura nombre archivo

                                Console.Write("\nAlimenta el Nombre del Archivo que deseas Leer: ");
                                archivo = Console.ReadLine();
                                veterinario.LeerArchivo(archivo);
                            }
                            catch (IOException e)//excepcion
                            {
                                Console.WriteLine("\nError : " + e.Message);

                                Console.WriteLine("\nRuta : " + e.StackTrace);
                            }
                            break;
                        case 'c':
                            Console.Write("\nPresione <enter> para Salir del Programa.");
                            Console.ReadKey();
                            break;
                        default:
                            Console.Write("\nEsa Opción No Existe!!, Presione < enter > para Continuar...");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (FormatException ex)//excepcion
                {
                    Console.WriteLine("\nError : " + ex.Message);

                    Console.WriteLine("\nRuta : " + ex.StackTrace);

                    Console.ReadKey();

                }
                Console.Clear();
            }
            while (opcion != 'c');
        }
    }
}
