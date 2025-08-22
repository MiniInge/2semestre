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
    public partial class Boton1 : Button
    {
        public Boton1()
        {
            InitializeComponents();
        }
        private void InitializeComponents()
        {
            this.SuspendLayout();
            // 
            // button1
            // 
            this.BackColor = System.Drawing.Color.Crimson;
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.FlatAppearance.BorderColor = System.Drawing.Color.Crimson;
            this.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Crimson;
            this.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Pink;
            this.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Location = new System.Drawing.Point(63, 284);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "button1";
            this.Size = new System.Drawing.Size(133, 52);
            this.TabIndex = 6;
            this.Text = "button 1";
            this.UseVisualStyleBackColor = false;
            // 
            // Boton1
            // 
            this.Controls.Add(this.button1);
            this.Size = new System.Drawing.Size(132, 52);
            this.ResumeLayout(false);
        }
    }
}
