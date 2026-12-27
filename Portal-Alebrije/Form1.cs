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

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Evita el parpadeo al redimensionar
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
        }

        private GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Region = new Region(RoundedRect(new Rectangle(0, 0, Width, Height), 20));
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

     

        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Clientes clientes = new Clientes();
            clientes.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Pagos pagos = new Pagos();  
            pagos.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Destinos destinos = new Destinos();
            destinos.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Agentes agentes = new Agentes();
            agentes.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ListaClientes listaClientes = new ListaClientes();
            listaClientes.Show();
            this.Hide();
        }
    }
}