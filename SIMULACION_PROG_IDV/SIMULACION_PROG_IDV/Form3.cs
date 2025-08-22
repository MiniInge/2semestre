using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SIMULACION_PROG_IDV
{
    public partial class INFORMACION : Form
    {
        public INFORMACION()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
           
            // Leer el archivo y guardar los números en la lista
            try
            {
                using (StreamReader sr = new StreamReader("INFO.txt"))
                {
                    string textoCompleto = sr.ReadToEnd();
                    // Mostrar el texto en el Label
                    txtinformacion.Text = textoCompleto;
                }
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("El archivo con el texto no existe.");
            }

        }
    }
}
