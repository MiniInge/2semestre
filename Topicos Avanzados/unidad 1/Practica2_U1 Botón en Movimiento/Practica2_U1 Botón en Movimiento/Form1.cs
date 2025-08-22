using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;//uso de esta libreria
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practica2_U1_Botón_en_Movimiento
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Random random = new Random();//objeto llamar la clase random

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Location = GetRandomLocation(); // Mover el botón a una ubicación aleatoria
        }
        private Point GetRandomLocation()
        {
            //calcula la diferencia entre el ancho del área de cliente y el ancho del botón.
            //Esto proporciona el espacio máximo disponible en el
            //eje X y Y dentro del formulario sin que se salga del borde
            int maxX = ClientSize.Width - button1.Width;//ancho
            int maxY = ClientSize.Height - button1.Height;//largo
            // Calcular una nueva ubicación aleatoria dentro del área del formulario
            return new Point(random.Next(maxX), random.Next(maxY));//y eso devuelve nuevas coordenadas
        }
    }
}