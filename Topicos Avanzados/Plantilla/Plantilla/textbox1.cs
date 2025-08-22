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
    public partial class textbox1 : TextBox
    {
        public textbox1()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.SuspendLayout();
            // 
            // textbox1
            // 
            this.Font = new System.Drawing.Font("Kristen ITC", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Location = new System.Drawing.Point(247, 196);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Multiline = true;
            this.Name = "textBox1";
            this.Size = new System.Drawing.Size(203, 36);
            this.TabIndex = 5;

            this.Controls.Add(this.textBox2);
            this.Size = new System.Drawing.Size(132, 52);
            this.ResumeLayout(false);

        }
    }
}
