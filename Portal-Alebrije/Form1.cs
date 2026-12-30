using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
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
            string usuario = SeguridadAdmin.UsuarioActual;
            labelBienvenida.Text = "Bienvenido(a) " +
                (string.IsNullOrWhiteSpace(usuario)
                    ? string.Empty
                    : CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
                        usuario.ToLower(CultureInfo.CurrentCulture)));
            LayoutAdaptativo.Configurar(this);
            LayoutAdaptativo.CentrarGrupoHorizontal(
                this, button1, button3, button4, button5, button6);

            if (!SeguridadAdmin.UsuarioActualEsAdministrador)
            {
                Controls.Add(new Label
                {
                    Text = "Estimado(a) Agente: puedes consultar y modificar registros con autorización de superusuario.",
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Location = new Point(30, 475),
                    Size = new Size(740, 32),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                });
            }

            // Evita el parpadeo al redimensionar
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
            WindowState = FormWindowState.Maximized;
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
            clientes.Show(this);
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Pagos pagos = new Pagos();  
            pagos.Show(this);
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Destinos destinos = new Destinos();
            destinos.Show(this);
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Agentes agentes = new Agentes();
            agentes.Show(this);
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ListaClientes listaClientes = new ListaClientes();
            listaClientes.Show(this);
            this.Hide();
        }
    }

    internal static class LayoutAdaptativo
    {
        private static readonly ConditionalWeakTable<Control, object> ControlesEscalados =
            new ConditionalWeakTable<Control, object>();

        internal static void Configurar(Control contenedor)
        {
            object marca;
            if (contenedor is Form && !ControlesEscalados.TryGetValue(contenedor, out marca))
            {
                ControlesEscalados.Add(contenedor, new object());
                contenedor.Scale(new SizeF(1.25f, 1.25f));
            }

            ConfigurarControles(contenedor);
        }

        internal static void CentrarGrupoHorizontal(Control contenedor, params Control[] controles)
        {
            int anchoInicial = contenedor.ClientSize.Width;
            int[] posicionesIniciales = new int[controles.Length];

            for (int i = 0; i < controles.Length; i++)
            {
                posicionesIniciales[i] = controles[i].Left;
                controles[i].Anchor = AnchorStyles.Top;
            }

            contenedor.Resize += (sender, args) =>
            {
                int desplazamiento = (contenedor.ClientSize.Width - anchoInicial) / 2;
                for (int i = 0; i < controles.Length; i++)
                    controles[i].Left = posicionesIniciales[i] + desplazamiento;
            };
        }

        private static void ConfigurarControles(Control padre)
        {
            int ancho = Math.Max(1, padre.ClientSize.Width);
            int alto = Math.Max(1, padre.ClientSize.Height);

            foreach (Control control in padre.Controls)
            {
                int margenDerecho = ancho - control.Right;
                int margenInferior = alto - control.Bottom;

                if (control is DataGridView)
                {
                    control.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                                     AnchorStyles.Left | AnchorStyles.Right;
                }
                else if (control is Label && string.Equals(
                    control.Text.Trim(), "PORTAL ALEBRIJE", StringComparison.OrdinalIgnoreCase))
                {
                    CentrarEtiqueta(padre, control);
                }
                else if (control is Panel && control.Top <= 5 && control.Width >= ancho * 0.75)
                {
                    control.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                }
                else if (control is TextBox || control is ComboBox || control is DateTimePicker)
                {
                    control.Anchor = control.Left >= ancho * 0.25 && margenDerecho >= 0 &&
                                     margenDerecho <= ancho * 0.30
                        ? AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                        : AnchorStyles.Top | AnchorStyles.Left;
                }
                else if (margenInferior >= 0 && margenInferior <= 25 && control.Top >= alto * 0.60)
                {
                    control.Anchor = control.Left >= ancho * 0.60
                        ? AnchorStyles.Bottom | AnchorStyles.Right
                        : AnchorStyles.Bottom | AnchorStyles.Left;
                }
                else if (margenDerecho >= 0 && margenDerecho <= ancho * 0.15 &&
                         control.Left >= ancho * 0.60)
                {
                    control.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                }

                if (control.HasChildren)
                    ConfigurarControles(control);
            }
        }

        private static void CentrarEtiqueta(Control contenedor, Control etiqueta)
        {
            etiqueta.Anchor = AnchorStyles.Top;
            Action centrar = () =>
                etiqueta.Left = Math.Max(0, (contenedor.ClientSize.Width - etiqueta.Width) / 2);
            centrar();
            contenedor.Resize += (sender, args) => centrar();
        }
    }
}
