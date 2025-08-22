using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Plantilla
{
    public partial class Boton2 : Button
    {
        public Boton2()
        {
            InitializeComponents();

        }
        private void InitializeComponents()
        {
            this.SuspendLayout();
            // 
            // button2
            // 
            this.BackColor = System.Drawing.Color.Turquoise;
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.FlatAppearance.BorderColor = System.Drawing.Color.Crimson;
            this.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Aquamarine;
            this.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AntiqueWhite;
            this.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.White;
            this.Location = new System.Drawing.Point(0, 0);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "button2";
            this.Size = new System.Drawing.Size(133, 52);
            this.TabIndex = 7;
            this.Text = "Botón de leer texto";
            this.UseVisualStyleBackColor = false;
            // 
            // Boton2
            // 
            this.Controls.Add(this.button2);
            this.Size = new System.Drawing.Size(132, 52);
            this.ResumeLayout(false);
        }
    }
}
