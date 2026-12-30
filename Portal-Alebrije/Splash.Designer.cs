namespace Portal_Alebrije
{
    partial class Splash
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
            this.components = new System.ComponentModel.Container();
            this.pnlFondoBarra = new System.Windows.Forms.Panel();
            this.lblPorcentaje = new System.Windows.Forms.Label();
            this.tmrCarga = new System.Windows.Forms.Timer(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panl = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlFondoBarra.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFondoBarra
            // 
            this.pnlFondoBarra.BackColor = System.Drawing.Color.Transparent;
            this.pnlFondoBarra.Controls.Add(this.lblPorcentaje);
            this.pnlFondoBarra.Location = new System.Drawing.Point(346, 387);
            this.pnlFondoBarra.Name = "pnlFondoBarra";
            this.pnlFondoBarra.Size = new System.Drawing.Size(106, 36);
            this.pnlFondoBarra.TabIndex = 18;
            // 
            // lblPorcentaje
            // 
            this.lblPorcentaje.AutoSize = true;
            this.lblPorcentaje.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPorcentaje.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblPorcentaje.Location = new System.Drawing.Point(43, 9);
            this.lblPorcentaje.Name = "lblPorcentaje";
            this.lblPorcentaje.Size = new System.Drawing.Size(31, 18);
            this.lblPorcentaje.TabIndex = 0;
            this.lblPorcentaje.Text = "0%";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::Portal_Alebrije.Properties.Resources.alfrick_logo_transparente1;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 84);
            this.pictureBox1.TabIndex = 19;
            this.pictureBox1.TabStop = false;
            // 
            // panl
            // 
            this.panl.BackColor = System.Drawing.Color.Transparent;
            this.panl.BackgroundImage = global::Portal_Alebrije.Properties.Resources.portal_alebrijes;
            this.panl.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panl.Location = new System.Drawing.Point(269, 92);
            this.panl.Name = "panl";
            this.panl.Size = new System.Drawing.Size(243, 236);
            this.panl.TabIndex = 17;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(611, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 13);
            this.label1.TabIndex = 20;
            this.label1.Text = "Desarrollado por Alfrick Tecnologias";
            // 
            // Splash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Portal_Alebrije.Properties.Resources.Lugares_turísticos_en_México_según_tu_personalidad_1_1280x720;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pnlFondoBarra);
            this.Controls.Add(this.panl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Splash";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Splash";
            this.pnlFondoBarra.ResumeLayout(false);
            this.pnlFondoBarra.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panl;
        private System.Windows.Forms.Panel pnlFondoBarra;
        private System.Windows.Forms.Label lblPorcentaje;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer tmrCarga;
        private System.Windows.Forms.Label label1;
    }
}