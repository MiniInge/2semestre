using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Plantilla;

namespace P1
{
    public partial class Form1 : Form
    {
      
        public Form1()
        {
            InitializeComponent();
        }
        //Prueba1.5 terminada este codigo que se aprecia es para saber como usar correctamente los componentes de mi libreria-API
        //que eh creado junto con mi hermano

        private void Form1_Load(object sender, EventArgs e)
        {
            //boton21.Click += new EventHandler(CustomButton_Click);
            boton021.Click += new EventHandler(CustomButton_Click1);
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);

            if (e.Control is Plantilla.Boton2 customButton)
            {
                //customButton.Click -= customButton.Button_Click;
                customButton.Click += CustomButton_Click; // Agregar un nuevo manejador de eventos
            }
            if (e.Control is Plantilla.Boton02 customButton2)
            {
                customButton2.Click += CustomButton_Click1; // Agregar un nuevo manejador de eventos
            }
            
        }

        public void CustomButton_Click(object sender, EventArgs e)
        {
            // Nueva funcionalidad: Imprimir un mensaje en la consola
            label1.Text = "Hablo desde el proyecto nuevo";
        }
        public void CustomButton_Click1(object sender, EventArgs e)
        {
            // Nueva funcionalidad: Imprimir un mensaje en la consola
            float txt1 = float.Parse(textbox11.Text);
            float txt2 = float.Parse(textbox12.Text);
            float resultado=txt1 + txt2;
            label1.Text = resultado.ToString();
        }

    }
}

