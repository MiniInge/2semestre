using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

namespace Elbotonmovible
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            timer1.Enabled = true;
            timer2.Enabled = true;
        }

        private Random random = new Random();

        //para el primer boton
        public int movx = 0;
        public int movy = 0;
        public string movix = "derecha";
        public string moviy = "abajo";

        //segundo boton
        public int movx2 = 100;
        public int movy2 = 100;
        public string movix2 = "derecha";
        public string moviy2 = "arriba";

        //par
        public void velocidad()
        {
            movimiento();
            if (movix == "derecha")//si se mueve a este sentido aumenta el movimiento
            {
                movx = movx + 10;
            }
            else//si no, disminuye
            {
                movx = movx - 10;
            }
            if (moviy == "abajo")
            {
                movy = movy + 10;
            }
            else
            {
                movy = movy - 10;
            }
        }
        int count = 0;
        public void movimiento()
        {         
            if (button1.Right >= ClientSize.Width)//si el boton llego al limite indica que mueva a la direccion contraria
            {
                movix = "izquierda";
                //se agregan estos datos
                label1.Text = "Ing.Sandoval Marquez Oscar Sebastian";
                label2.Text = "Ing.Sandoval Marquez Oscar Sebastian";
                label3.Text = "Ing.Sandoval Marquez Oscar Sebastian";
                label4.Text = "Ing.Sandoval Marquez Oscar Sebastian";
                label5.Text = "Ing.Sandoval Marquez Oscar Sebastian";
            }
            else if (button1.Left <= 0)
            {
                movix = "derecha";
                button1.BackColor = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));//si llega a la izquierda cambia de color el boton
            }

            if (button1.Bottom >= ClientSize.Height)//si el boton llego al limite indica que mueva a la direccion contraria
            {
                moviy = "arriba";

                // Agregar más botones en posiciones aleatorias
                for (int i = 0; i < 5; i++)
                {
                    Button nuevoBoton = new Button();
                    nuevoBoton.Text = "Boton" + count.ToString();
                    nuevoBoton.BackColor = Color.Red;
                    x = random.Next(ClientSize.Width - nuevoBoton.Width);
                    y = random.Next(ClientSize.Height - nuevoBoton.Height);
                    nuevoBoton.Location = new Point(x, y);
                    Controls.Add(nuevoBoton);
                    count++;
                    botones.Add(nuevoBoton);
                }
            }
            else if (button1.Top <= 0)
            {
                moviy = "abajo";
                this.BackColor = Color.GreenYellow;//cuando esta arriba cambia el fondo
            }
        }

        private List<Button> botones = new List<Button>();
        /////////////////////////////////////////////////////////////////impar
        public void velocidad2()
        {
            movimiento2();
            if (movix2 == "derecha")
            {
                movx2 = movx2 + 10;
            }
            else
            {
                movx2 = movx2 - 10;
            }
            if (moviy2 == "abajo")
            {
                movy2 = movy2 + 10;
            }
            else
            {
                movy2 = movy2 - 10;
            }
        }

        public void movimiento2()
        {

            if (button2.Right >= ClientSize.Width)//(ClientSize) analiza la anchura del formulario
            {
                movix2 = "izquierda";

                AColor();
            }
            else if (button2.Left <= 0)
            {
                movix2 = "derecha";
                this.BackColor = Control.DefaultBackColor;
                button1.BackColor = Control.DefaultBackColor;
                button2.BackColor = Control.DefaultBackColor;
            }

            if (button2.Bottom >= ClientSize.Height)//(ClientSize) analiza la altura del formulario
            {
                foreach(var item in botones)
                {
                    Controls.Remove(item);

                }
                botones = new List<Button>();
                moviy2 = "arriba";
            }
            else if (button2.Top <= 0)
            {
                moviy2 = "abajo";
                this.BackColor = Color.Turquoise;//cuando esta arriba cambia el fondo
                label1.Text = " ";
                label2.Text = " ";
                label3.Text = " ";
                label4.Text = " ";
                label5.Text = " ";
            }
        }
        //primer boton
        private void timer1_Tick_1(object sender, EventArgs e)
        {
            velocidad();
            button1.Location = new Point(movx, movy);//actualiza la posicion
            specialmov();
        }
        //segundo boton
        private void timer2_Tick(object sender, EventArgs e)
        {
            velocidad2();
            button2.Location = new Point(movx2, movy2);//actualiza la posicion
        }

        private void AColor()
        {
            for (int i = 0; i < 5; i++)
            {
                this.BackColor = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));
                Thread.Sleep(15); // Espera de 1 segundo entre colores
                this.Refresh(); // Actualiza el formulario para mostrar el nuevo color
            }
        }

        public int x;
        public int y;
        public string X = "derecha";
        public string Y = "abajo";
        private void specialmov()
        {
           

            foreach (Button boton in botones)
            {
                x = random.Next(ClientSize.Width - boton.Width);
                y = random.Next(ClientSize.Height - boton.Height);
                
                boton.Location = new Point(x, y);
                if (boton.Right >= ClientSize.Width)//si el boton llego al limite indica que mueva a la direccion contraria
                {
                    X = "izquierda";

                }
                else if (boton.Left <= 0)
                {
                    X = "derecha";

                }

                if (boton.Bottom >= ClientSize.Height)//si el boton llego al limite indica que mueva a la direccion contraria
                {
                    Y = "arriba";
                }
                else if (boton.Top <= 0)
                {
                    Y = "abajo";

                }

                if (X == "derecha")//si se mueve a este sentido aumenta el movimiento
                {
                    x = x + 10;
                }
                else//si no, disminuye
                {
                    x = x - 10;
                }
                if (Y == "abajo")
                {
                    y = y + 10;
                }
                else
                {
                    y = y - 10;
                }
           }

        }
        //botones nuevos
        private void timer3_Tick(object sender, EventArgs e)
        {
            specialmov();
        }
    }
}