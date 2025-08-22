namespace SIMULACION_PROG_IDV
{
    partial class INFORMACION
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(INFORMACION));
            this.txtinformacion = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtinformacion
            // 
            this.txtinformacion.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtinformacion.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtinformacion.Font = new System.Drawing.Font("Lucida Sans Unicode", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtinformacion.Location = new System.Drawing.Point(1, 0);
            this.txtinformacion.Multiline = true;
            this.txtinformacion.Name = "txtinformacion";
            this.txtinformacion.ReadOnly = true;
            this.txtinformacion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtinformacion.Size = new System.Drawing.Size(1277, 462);
            this.txtinformacion.TabIndex = 0;
            // 
            // INFORMACION
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1279, 460);
            this.Controls.Add(this.txtinformacion);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "INFORMACION";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "INFORMACIÓN";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtinformacion;
    }
}