using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Portal_Alebrije
{
    public partial class Splash : Form
    {
        private readonly Timer timer = new Timer { Interval = 20 };
        private float valor = 0f;                     // 0 a 100
        private Rectangle riel;                       // zona de la barra

        public Splash()
        {
            InitializeComponent();
            DoubleBuffered = true;
            ResizeRedraw = true;

            lblPorcentaje.BackColor = Color.Transparent;
            lblPorcentaje.Text = "0%";

            // Barra centrada abajo (ajusta X, Y, ancho y alto a tu gusto)
            riel = new Rectangle(140, ClientSize.Height - 40, 520, 10);

            timer.Tick += Timer_Tick;
            Shown += (s, e) => timer.Start();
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
        private async void Timer_Tick(object sender, EventArgs e)
        {
            valor += 0.25f;                            
            if (valor > 100f) valor = 100f;

            lblPorcentaje.Text = (int)valor + "%";
            Invalidate(Rectangle.Inflate(riel, 4, 4)); 

            if (valor >= 100f)
            {
                timer.Stop();
                await System.Threading.Tasks.Task.Delay(1000);
                DialogResult = DialogResult.OK;
            }
        }
        

    private Image fondo = Properties.Resources.Lugares_turísticos_en_México_según_tu_personalidad_1_1280x720; 

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.Clear(Color.White);

        var matriz = new ColorMatrix { Matrix33 = 0.35f }; 
        using (var atributos = new ImageAttributes())
        {
            atributos.SetColorMatrix(matriz);
            e.Graphics.DrawImage(fondo, ClientRectangle,
                0, 0, fondo.Width, fondo.Height,
                GraphicsUnit.Pixel, atributos);
        }
    }
    protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Riel de la barra
            using (var br = new SolidBrush(Color.FromArgb(90, 255, 255, 255)))
            using (var p = Redondeado(riel, riel.Height))
                g.FillPath(br, p);

            // Relleno con degradado (colores del logo)
            int ancho = (int)(riel.Width * valor / 100f);
            if (ancho > riel.Height)
            {
                var rel = new Rectangle(riel.X, riel.Y, ancho, riel.Height);
                using (var br = new LinearGradientBrush(riel,
                    Color.FromArgb(42, 31, 255), Color.FromArgb(224, 31, 232), 0f))
                using (var p = Redondeado(rel, rel.Height))
                    g.FillPath(br, p);
            }
        }

        private static GraphicsPath Redondeado(Rectangle r, int d)
        {
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}