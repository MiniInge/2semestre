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
    public partial class Boton3 : Button
    {
        public Boton3()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.SuspendLayout();
            // 
            // button3
            // 
            this.BackColor = System.Drawing.Color.OrangeRed;
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Tomato;
            this.FlatAppearance.MouseOverBackColor = System.Drawing.Color.PeachPuff;
            this.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Location = new System.Drawing.Point(63, 378);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "button3";
            this.Size = new System.Drawing.Size(133, 52);
            this.TabIndex = 7;
            this.Text = "button 3";
            this.UseVisualStyleBackColor = false;
            // 
            // Boton3
            // 
            this.Controls.Add(this.button3);
            this.Size = new System.Drawing.Size(132, 52);
            this.ResumeLayout(false);
        }
    }
}
