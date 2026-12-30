using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Portal_Alebrije
{
    public partial class Clientes : Form
    {
        public Clientes()
        {
            InitializeComponent();
            LayoutAdaptativo.Configurar(this);
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
            btnPDF.Click -= btnPDF_Click; btnPDF.Click += btnPDF_Click;

            if (!SeguridadAdmin.UsuarioActualEsAdministrador)
            {
                button3.Visible = false;
            }

            WindowState = FormWindowState.Maximized;
        }

        // ---------- Diseño ----------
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

            Color colorInicio = ColorTranslator.FromHtml("#3B5BFF"); // Azul
            Color colorFin = ColorTranslator.FromHtml("#FFFFFF");    // Blanco

            using (var brush = new LinearGradientBrush(
                this.ClientRectangle, colorInicio, colorFin,
                LinearGradientMode.ForwardDiagonal))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        // ---------- Guardar cliente (palomita verde) ----------
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIdViajero.Text) ||
                string.IsNullOrWhiteSpace(txtNombres.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtDestino.Text))
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            if (!AutorizacionSuperusuario.SolicitarAlta(this, "un cliente")) return;

            const string sql =
                @"INSERT INTO Clientes (IdViajero, Nombres, Apellidos, Destino, FechaViaje)
                  VALUES (@Id, @Nombres, @Apellidos, @Destino, @Fecha)";

            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand(sql, conexion))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.VarChar, 20).Value = txtIdViajero.Text.Trim();
                    cmd.Parameters.Add("@Nombres", SqlDbType.NVarChar, 80).Value = txtNombres.Text.Trim();
                    cmd.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 80).Value = txtApellidos.Text.Trim();
                    cmd.Parameters.Add("@Destino", SqlDbType.NVarChar, 100).Value = txtDestino.Text.Trim();
                    cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = dtpFechaViaje.Value.Date;

                    conexion.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Cliente guardado correctamente.");
                LimpiarCampos();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("Ya existe un cliente con ese ID de viajero.");
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo guardar el cliente.");
            }
        }

        // ---------- Eliminar cliente ----------
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (AutorizacionSuperusuario.BloquearAgente(this, "eliminar información")) return;

            string id = txtIdViajero.Text.Trim();
            if (id == "")
            {
                MessageBox.Show("Escribe el ID del viajero que quieres eliminar.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que quieres eliminar al viajero " + id + "?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (respuesta != DialogResult.Yes) return;
            if (!AutorizacionSuperusuario.Solicitar(this, "eliminar este cliente")) return;

            try
            {
                int filas;
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Clientes WHERE IdViajero = @Id", conexion))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.VarChar, 20).Value = id;
                    conexion.Open();
                    filas = cmd.ExecuteNonQuery();
                }

                if (filas == 0)
                {
                    MessageBox.Show("No existe un viajero con ese ID.");
                    return;
                }

                MessageBox.Show("Cliente eliminado.");
                LimpiarCampos();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("No se puede eliminar: el viajero tiene pagos registrados.");
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo eliminar el cliente.");
            }
        }

        // ---------- PDF: con ID exporta ese cliente; vacio exporta todos ----------
        private void btnPDF_Click(object sender, EventArgs e)
        {
            var tabla = new DataTable();
            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                using (var adaptador = new SqlDataAdapter(
                    @"SELECT IdViajero, Nombres, Apellidos, Destino, FechaViaje FROM Clientes
                      WHERE @Id = '' OR IdViajero = @Id ORDER BY Apellidos, Nombres", conexion))
                {
                    adaptador.SelectCommand.Parameters.Add("@Id", SqlDbType.VarChar, 20).Value =
                        txtIdViajero.Text.Trim();
                    adaptador.Fill(tabla);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudieron consultar los clientes.");
                return;
            }

            if (tabla.Rows.Count == 0)
            {
                MessageBox.Show("No hay clientes para exportar.");
                return;
            }

            using (var guardar = new SaveFileDialog { Filter = "PDF|*.pdf", FileName = "Clientes.pdf" })
            {
                if (guardar.ShowDialog() != DialogResult.OK) return;

                using (var documento = new PrintDocument())
                {
                    documento.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                    if (!documento.PrinterSettings.IsValid)
                    {
                        MessageBox.Show("No está instalado 'Microsoft Print to PDF'.");
                        return;
                    }
                    documento.PrinterSettings.PrintToFile = true;
                    documento.PrinterSettings.PrintFileName = guardar.FileName;
                    documento.DefaultPageSettings.Landscape = true;
                    documento.PrintController = new StandardPrintController();

                    int fila = 0;
                    documento.PrintPage += (s, p) =>
                    {
                        string[] titulos = { "ID viajero", "Nombre(s)", "Apellidos", "Destino", "Fecha viaje" };
                        float[] pesos = { 0.14f, 0.19f, 0.21f, 0.28f, 0.18f };
                        float[] anchos = new float[titulos.Length];
                        const float altoEncabezado = 32f;
                        const float altoFila = 30f;
                        float y = p.MarginBounds.Top;

                        for (int i = 0; i < anchos.Length; i++)
                            anchos[i] = p.MarginBounds.Width * pesos[i];

                        using (var titulo = new Font("Segoe UI", 14, FontStyle.Bold))
                        using (var encabezado = new Font("Segoe UI", 9.5f, FontStyle.Bold))
                        using (var normal = new Font("Segoe UI", 9.5f))
                        using (var texto = new SolidBrush(Color.FromArgb(34, 38, 58)))
                        using (var azul = new SolidBrush(Color.FromArgb(59, 91, 255)))
                        using (var blanco = new SolidBrush(Color.White))
                        using (var alterna = new SolidBrush(Color.FromArgb(240, 243, 255)))
                        using (var linea = new Pen(Color.FromArgb(226, 230, 242)))
                        using (var formato = new StringFormat(StringFormatFlags.NoWrap))
                        {
                            formato.Trimming = StringTrimming.EllipsisCharacter;
                            formato.LineAlignment = StringAlignment.Center;

                            p.Graphics.DrawString("Viajes Alebrije - Clientes", titulo, texto,
                                p.MarginBounds.Left, y);
                            DibujarLogo(p.Graphics, p.MarginBounds);
                            y += 80;

                            p.Graphics.FillRectangle(azul, p.MarginBounds.Left, y,
                                p.MarginBounds.Width, altoEncabezado);

                            float x = p.MarginBounds.Left;
                            for (int i = 0; i < titulos.Length; i++)
                            {
                                p.Graphics.DrawString(titulos[i], encabezado, blanco,
                                    new RectangleF(x + 9, y, anchos[i] - 18, altoEncabezado), formato);
                                x += anchos[i];
                            }

                            y += altoEncabezado;

                            while (fila < tabla.Rows.Count && y + altoFila <= p.MarginBounds.Bottom)
                            {
                                if (fila % 2 == 1)
                                    p.Graphics.FillRectangle(alterna, p.MarginBounds.Left, y,
                                        p.MarginBounds.Width, altoFila);

                                x = p.MarginBounds.Left;
                                for (int i = 0; i < titulos.Length; i++)
                                {
                                    object valor = tabla.Rows[fila][i];
                                    string contenido = valor is DateTime fecha
                                        ? fecha.ToString("dd/MM/yyyy")
                                        : Convert.ToString(valor);

                                    p.Graphics.DrawString(contenido, normal, texto,
                                        new RectangleF(x + 9, y, anchos[i] - 18, altoFila), formato);
                                    x += anchos[i];
                                }

                                y += altoFila;
                                p.Graphics.DrawLine(linea, p.MarginBounds.Left, y,
                                    p.MarginBounds.Right, y);
                                fila++;
                            }
                        }

                        p.HasMorePages = fila < tabla.Rows.Count;
                    };

                    try
                    {
                        documento.Print();
                        MessageBox.Show("PDF generado.");
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("No se pudo generar el PDF.");
                    }
                }
            }
        }

        // Logo de la agencia en la esquina superior derecha del PDF
        private void DibujarLogo(Graphics g, Rectangle margen)
        {
            Image logo = panel1.BackgroundImage ?? panel1.BackgroundImage;
            if (logo == null) return;

            const int alto = 70;
            int ancho = logo.Width * alto / logo.Height;
            g.DrawImage(logo, margen.Right - ancho, margen.Top, ancho, alto);
        }

        private void LimpiarCampos()
        {
            txtNombres.Clear();
            txtApellidos.Clear();
            txtIdViajero.Clear();
            txtDestino.Clear();
            dtpFechaViaje.Value = DateTime.Today;
            txtNombres.Focus();
        }

        // ---------- Botones de la ventana ----------
        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.WindowState = this.WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        // ---------- Regresar al menú ----------
        private void button1_Click(object sender, EventArgs e)
        {
            if (Owner != null)
            {
                Owner.Show();
                this.Close();
            }
            else
            {
                new Form1().Show();
                this.Close();
            }
        }
    }
}