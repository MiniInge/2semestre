using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace PRACTICA1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Form formulario = new Form();//Creamos una nueva instancia de la clase Form 

            formulario.Text = "Prueba";//Establecemos el texto del formulario como "Prueba".
            //Establecemos el ancho y el alto del formulario
            formulario.Width = 600;
            formulario.Height = 600;

            Button boton= new Button();//llamamos a la clase donde se encuentra el boton

            boton.Text = "Click";//Establecemos el texto del botón como "Click".

            boton.Location = new System.Drawing.Point(100, 200);//Establecemos la ubicación del botón en (100, 200)

            //Agregamos el botón al conjunto de controles del formulario utilizando el método Add
            formulario.Controls.Add(boton);

            Application.Run(formulario);
            //pasando el formulario como argumento, para iniciar la aplicación y mostrar el formulario.
        }
    }
}
