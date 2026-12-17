using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Portal_Alebrije
{
    public partial class Clientes : Form
    {
        public Clientes()
        {
            InitializeComponent();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Definir los colores del logotipo (Azul -> Magenta)[cite: 1]
            Color colorInicio = ColorTranslator.FromHtml("#3B5BFF"); // Azul
            Color colorFin = ColorTranslator.FromHtml("#FFFFFF");    // Blanco

            // Crear el pincel de degradado en diagonal (45 grados)
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                colorInicio,
                colorFin,
                LinearGradientMode.ForwardDiagonal))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
    }
}
