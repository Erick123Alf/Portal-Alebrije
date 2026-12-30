using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Portal_Alebrije
{
    public partial class ViajesInternacional : Form
    {
        private readonly Color azul = ColorTranslator.FromHtml("#2B3FD6");
        private readonly Color magenta = ColorTranslator.FromHtml("#E000D0");
        private const string Ayuda = "Buscar destino";

        private TextBox txtBuscar;
        private FlowLayoutPanel tarjetas;
        private Panel ficha;
        private DataTable datos = new DataTable();
        private DataRow elegido;
        private const string tipo = "Internacional";

        public ViajesInternacional()
        {
            InitializeComponent();
            FormBorderStyle = FormBorderStyle.None;
            ClientSize = new Size(800, 450);
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            ResizeRedraw = true;
            CrearControles();
            LayoutAdaptativo.Configurar(this);
            VisibleChanged += (s, e) => { if (Visible) Cargar(); };
            WindowState = FormWindowState.Maximized;
        }

        // ---------- Diseño ----------
        private void CrearControles()
        {
            txtBuscar = new TextBox { Text = Ayuda, ForeColor = Color.Gray, Bounds = new Rectangle(600, 62, 180, 22), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            txtBuscar.Enter += (s, e) => { if (txtBuscar.Text == Ayuda) { txtBuscar.Text = ""; txtBuscar.ForeColor = Color.Black; } };
            txtBuscar.Leave += (s, e) => { if (txtBuscar.Text == "") { txtBuscar.ForeColor = Color.Gray; txtBuscar.Text = Ayuda; } };
            txtBuscar.TextChanged += (s, e) => Pintar();
            Controls.Add(txtBuscar);

            tarjetas = new FlowLayoutPanel { Bounds = new Rectangle(12, 95, 505, 290), AutoScroll = true, BackColor = Color.Transparent, Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            ficha = new Panel { Bounds = new Rectangle(525, 98, 255, 225), BackColor = Color.White, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            Redondear(ficha);
            Controls.Add(tarjetas);
            Controls.Add(ficha);

        }

        private static Label Texto(string texto, int x, int y, float tamano)
        {
            return new Label
            {
                Text = texto,
                Location = new Point(x, y),
                AutoSize = true,
                UseMnemonic = false,
                BackColor = Color.Transparent,
                Font = new Font("Microsoft Sans Serif", tamano)
            };
        }

        private static Button Boton(string texto, int x, int y, int ancho, int alto, Color fondo, EventHandler clic)
        {
            var b = new Button
            {
                Text = texto,
                Bounds = new Rectangle(x, y, ancho, alto),
                BackColor = fondo,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Microsoft Sans Serif", 10)
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += clic;
            return b;
        }

        private static GraphicsPath Curva(Rectangle r, int radio)
        {
            int d = radio * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void Redondear(Control c)
        {
            c.Region = new Region(Curva(new Rectangle(0, 0, c.Width, c.Height), 10));
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Region = new Region(Curva(new Rectangle(0, 0, Width, Height), 20));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var brush = new LinearGradientBrush(ClientRectangle,
                ColorTranslator.FromHtml("#3B5BFF"), Color.White, LinearGradientMode.ForwardDiagonal))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
        }

        // ---------- Botones que ya tienes en el diseñador ----------
        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            WindowState = WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Owner != null)
            {
                Owner.Show();
                Close();
                return;
            }

            new Destinos().Show();
            Close();
        }

        // ---------- Datos ----------
        private void Cargar()
        {
            try
            {
                datos = Consultar(
                    @"SELECT d.IdDestino, d.Nombre, d.Tipo, d.Estado, d.Dias, d.Precio,
                             (SELECT COUNT(*) FROM Clientes c WHERE c.Destino = d.Nombre) AS Viajeros
                      FROM Destinos d ORDER BY d.IdDestino", null);
                Pintar();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudieron cargar los destinos.");
            }
        }

        private static DataTable Consultar(string sql, string nombre)
        {
            var tabla = new DataTable();
            using (SqlConnection conexion = Conexion.ObtenerConexion())
            using (var adaptador = new SqlDataAdapter(sql, conexion))
            {
                if (nombre != null) adaptador.SelectCommand.Parameters.AddWithValue("@Nombre", nombre);
                adaptador.Fill(tabla);
            }
            return tabla;
        }

        // ---------- Tarjetas ----------
        private void Pintar()
        {
            while (tarjetas.Controls.Count > 0) tarjetas.Controls[0].Dispose();

            string buscar = txtBuscar.Text == Ayuda ? "" : txtBuscar.Text.Trim();
            string idAnterior = elegido == null ? "" : Convert.ToString(elegido["IdDestino"]);
            elegido = null;

            foreach (DataRow fila in datos.Rows)
            {
                string nombre = fila["Nombre"].ToString();
                if (fila["Tipo"].ToString() != tipo ||
                    nombre.IndexOf(buscar, StringComparison.CurrentCultureIgnoreCase) < 0) continue;

                if (elegido == null || fila["IdDestino"].ToString() == idAnterior) elegido = fila;
                tarjetas.Controls.Add(CrearTarjeta(fila));
            }

            Panel nueva = new Panel { Size = new Size(235, 100), BackColor = Color.FromArgb(232, 236, 255), Cursor = Cursors.Hand };
            var mas = new Label { Text = "+\nNuevo destino", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Microsoft Sans Serif", 12) };
            mas.Click += (s, e) => NuevoDestino();
            nueva.Controls.Add(mas);
            Redondear(nueva);
            tarjetas.Controls.Add(nueva);

            MostrarFicha();
        }

        private Panel CrearTarjeta(DataRow fila)
        {
            var tarjeta = new Panel { Size = new Size(235, 100), BackColor = Color.White, Cursor = Cursors.Hand };
            string nombre = fila["Nombre"].ToString();
            string icono = nombre == "Cancún" ? "☂" : nombre == "Oaxaca" ? "⛪" : nombre == "Los Cabos" ? "⛵" : "✈";

            var dibujo = Texto(icono, 10, 6, 18);
            dibujo.Font = new Font("Segoe UI Symbol", 18);
            dibujo.ForeColor = azul;
            tarjeta.Controls.Add(dibujo);
            tarjeta.Controls.Add(Texto(nombre, 12, 48, 12));
            tarjeta.Controls.Add(Texto("Desde " + Dinero(fila["Precio"]), 12, 72, 9));

            EventHandler elegir = (s, e) =>
            {
                elegido = fila;
                foreach (Control c in tarjetas.Controls) c.Invalidate();
                MostrarFicha();
            };
            tarjeta.Click += elegir;
            foreach (Control c in tarjeta.Controls) c.Click += elegir;

            // Clic derecho para eliminar
            if (SeguridadAdmin.UsuarioActualEsAdministrador)
            {
                var menu = new ContextMenuStrip();
                menu.Items.Add("Eliminar destino", null, (s, e) => Eliminar(fila));
                tarjeta.ContextMenuStrip = menu;
            }

            tarjeta.Paint += (s, e) =>
            {
                if (elegido != fila) return;
                using (var lapiz = new Pen(magenta, 6))
                using (var borde = Curva(new Rectangle(0, 0, tarjeta.Width - 1, tarjeta.Height - 1), 10))
                    e.Graphics.DrawPath(lapiz, borde);
            };
            Redondear(tarjeta);
            return tarjeta;
        }

        private static string Dinero(object valor)
        {
            return valor == DBNull.Value ? "por definir" : "$" + Convert.ToDecimal(valor).ToString("N0");
        }

        // ---------- Ficha ----------
        private void MostrarFicha()
        {
            while (ficha.Controls.Count > 0) ficha.Controls[0].Dispose();
            if (elegido == null)
            {
                ficha.Controls.Add(Texto("Sin destinos", 14, 14, 12));
                return;
            }

            DataRow fila = elegido;
            string duracion = fila["Dias"] == DBNull.Value
                ? "Duración por definir"
                : fila["Dias"] + " días, " + (Convert.ToInt32(fila["Dias"]) - 1) + " noches";

            ficha.Controls.Add(Texto(fila["Nombre"].ToString(), 12, 14, 15));
            ficha.Controls.Add(Texto(fila["Estado"].ToString(), 14, 44, 10));
            ficha.Controls.Add(Texto(duracion, 14, 76, 10));
            ficha.Controls.Add(Texto(fila["Viajeros"] + " viajeros registrados", 14, 98, 10));
            ficha.Controls.Add(Texto(Dinero(fila["Precio"]) + " por persona", 14, 120, 10));

            Button registrar = Boton("Registrar viajero", 14, 146, 227, 32, azul, (s, e) => Registrar(fila));
            registrar.ForeColor = Color.White;
            ficha.Controls.Add(registrar);
            Button pdf = Boton("Crear PDF", 14, 185, 227, 32, Color.White, (s, e) => CrearPDF(fila));
            pdf.FlatAppearance.BorderSize = 1;
            ficha.Controls.Add(pdf);
        }

        // ---------- Acciones ----------
        private void Registrar(DataRow fila)
        {
            var clientes = new Clientes();
            Control[] caja = clientes.Controls.Find("txtDestino", true);
            if (caja.Length > 0) caja[0].Text = fila["Nombre"].ToString();
            clientes.Show(this);   // al regresar vuelve a Destinos
            Hide();
        }

        private void Regresar()
        {
            if (Owner != null)
                Owner.Show();
            Close();
        }

        private void NuevoDestino()
        {
            using (var v = new Form
            {
                Text = "Nuevo destino " + tipo.ToLower(),
                ClientSize = new Size(500, 350),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            })
            {
                v.Controls.Add(new Label
                {
                    Text = "Nuevo destino " + tipo.ToLower(),
                    Font = new Font("Segoe UI", 18, FontStyle.Bold),
                    ForeColor = Color.FromArgb(59, 91, 255),
                    Location = new Point(24, 20),
                    Size = new Size(452, 38)
                });

                string[] etiquetas = { "Nombre", "Estado o país", "Días", "Precio" };
                var cajas = new TextBox[4];
                for (int i = 0; i < 4; i++)
                {
                    int y = 76 + i * 48;
                    v.Controls.Add(new Label
                    {
                        Text = etiquetas[i],
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        Location = new Point(24, y),
                        Size = new Size(125, 22)
                    });
                    cajas[i] = new TextBox
                    {
                        Bounds = new Rectangle(165, y - 3, 310, 26),
                        Font = new Font("Segoe UI", 10)
                    };
                    v.Controls.Add(cajas[i]);
                }
                var cancelar = new Button
                {
                    Text = "Cancelar",
                    Bounds = new Rectangle(210, 285, 110, 38),
                    DialogResult = DialogResult.Cancel,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.FromArgb(59, 91, 255),
                    BackColor = Color.White
                };
                cancelar.FlatAppearance.BorderColor = Color.FromArgb(59, 91, 255);
                var guardar = new Button
                {
                    Text = "Guardar",
                    Bounds = new Rectangle(340, 285, 135, 38),
                    DialogResult = DialogResult.OK,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(59, 91, 255)
                };
                guardar.FlatAppearance.BorderSize = 0;
                v.Controls.Add(cancelar);
                v.Controls.Add(guardar);
                v.CancelButton = cancelar;
                v.AcceptButton = guardar;
                LayoutAdaptativo.Configurar(v);
                if (v.ShowDialog(this) != DialogResult.OK) return;

                if (cajas[0].Text.Trim() == "" || !int.TryParse(cajas[2].Text, out int dias) || dias < 1 ||
                    !decimal.TryParse(cajas[3].Text, out decimal precio) || precio <= 0)
                {
                    MessageBox.Show("Escribe el nombre, los días y el precio.");
                    return;
                }

                if (!AutorizacionSuperusuario.SolicitarAlta(this, "un destino")) return;

                if (Ejecutar("INSERT INTO Destinos (Nombre, Tipo, Estado, Dias, Precio) VALUES (@Nombre, @Tipo, @Estado, @Dias, @Precio)",
                        new SqlParameter("@Nombre", cajas[0].Text.Trim()), new SqlParameter("@Tipo", tipo),
                        new SqlParameter("@Estado", cajas[1].Text.Trim()), new SqlParameter("@Dias", dias),
                        new SqlParameter("@Precio", precio)))
                    BeginInvoke(new Action(Cargar));
            }
        }

        private void Eliminar(DataRow fila)
        {
            if (AutorizacionSuperusuario.BloquearAgente(this, "eliminar información")) return;

            if (Convert.ToInt32(fila["Viajeros"]) > 0)
            {
                MessageBox.Show("No se puede eliminar: hay viajeros registrados en este destino.");
                return;
            }
            if (MessageBox.Show("¿Eliminar " + fila["Nombre"] + "?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (!AutorizacionSuperusuario.Solicitar(this, "eliminar este destino internacional")) return;

            if (Ejecutar("DELETE FROM Destinos WHERE IdDestino = @Id", new SqlParameter("@Id", fila["IdDestino"])))
                BeginInvoke(new Action(Cargar));
        }

        private static bool Ejecutar(string sql, params SqlParameter[] parametros)
        {
            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                using (var cmd = new SqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddRange(parametros);
                    conexion.Open();
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo completar la operación.");
                return false;
            }
        }

        // Logo = la imagen mas grande (PictureBox o Panel) de la ventana
        private static Image BuscarLogo(Control raiz)
        {
            Image mejor = null;
            int area = 0;
            var pendientes = new System.Collections.Generic.Stack<Control>();
            pendientes.Push(raiz);

            while (pendientes.Count > 0)
            {
                Control c = pendientes.Pop();
                foreach (Control hijo in c.Controls) pendientes.Push(hijo);

                if (!(c is PictureBox || c is Panel)) continue;
                Image imagen = (c as PictureBox)?.Image ?? c.BackgroundImage;
                if (imagen != null && c.Width * c.Height > area)
                {
                    mejor = imagen;
                    area = c.Width * c.Height;
                }
            }
            return mejor;
        }

        // ---------- PDF del destino con sus viajeros ----------
        private void CrearPDF(DataRow fila)
        {
            using (var guardar = new SaveFileDialog { Filter = "PDF|*.pdf", FileName = fila["Nombre"] + ".pdf" })
            {
                if (guardar.ShowDialog() != DialogResult.OK) return;
                try
                {
                    DataTable viajeros = Consultar(
                        "SELECT IdViajero, Nombres, Apellidos, Destino, FechaViaje FROM Clientes WHERE Destino = @Nombre",
                        fila["Nombre"].ToString());

                    Image logo = BuscarLogo(this);

                    using (var doc = new PrintDocument())
                    using (var titulo = new Font("Arial", 14, FontStyle.Bold))
                    using (var normal = new Font("Arial", 10))
                    {
                        doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                        doc.PrinterSettings.PrintToFile = true;
                        doc.PrinterSettings.PrintFileName = guardar.FileName;
                        doc.PrintController = new StandardPrintController();
                        doc.DefaultPageSettings.Landscape = false;   // hoja vertical

                        int i = 0;
                        doc.PrintPage += (s, p) =>
                        {
                            string[] titulos = { "ID viajero", "Nombre(s)", "Apellidos", "Destino", "Fecha viaje" };
                            Rectangle m = p.MarginBounds;
                            float ancho = m.Width / (float)titulos.Length;
                            float y = m.Top;

                            p.Graphics.DrawString("Viajes Alebrije - Viaje internacional", titulo, Brushes.Black, m.Left, y);
                            if (logo != null)
                            {
                                int anchoLogo = logo.Width * 70 / logo.Height;
                                p.Graphics.DrawImage(logo, m.Right - anchoLogo, m.Top, anchoLogo, 70);
                            }
                            y += 80;

                            // Informacion del viaje
                            int dias = fila["Dias"] == DBNull.Value ? 0 : Convert.ToInt32(fila["Dias"]);
                            string[] info =
                            {
                                "Destino: " + fila["Nombre"],
                                "País: " + fila["Estado"],
                                "Duración: " + (dias > 0 ? dias + " días, " + (dias - 1) + " noches" : "por definir"),
                                "Precio por persona: " + Dinero(fila["Precio"]),
                                "Viajeros registrados: " + viajeros.Rows.Count
                            };
                            foreach (string linea in info)
                            {
                                p.Graphics.DrawString(linea, normal, Brushes.Black, m.Left, y);
                                y += 20;
                            }
                            y += 14;

                            using (var fondo = new SolidBrush(ColorTranslator.FromHtml("#3B5BFF")))
                                p.Graphics.FillRectangle(fondo, m.Left, y, m.Width, 26);
                            using (var negrita = new Font("Arial", 10, FontStyle.Bold))
                                for (int k = 0; k < titulos.Length; k++)
                                    p.Graphics.DrawString(titulos[k], negrita, Brushes.White, m.Left + k * ancho + 8, y + 5);
                            y += 28;

                            while (i < viajeros.Rows.Count && y + 22 <= m.Bottom)
                            {
                                DataRow v = viajeros.Rows[i++];
                                for (int k = 0; k < titulos.Length; k++)
                                {
                                    string texto = v[k] is DateTime fecha ? fecha.ToString("dd/MM/yyyy") : v[k].ToString();
                                    p.Graphics.DrawString(texto, normal, Brushes.Black,
                                        new RectangleF(m.Left + k * ancho + 8, y + 2, ancho - 8, 18));
                                }
                                y += 22;
                                p.Graphics.DrawLine(Pens.LightGray, m.Left, y, m.Right, y);
                            }
                            p.HasMorePages = i < viajeros.Rows.Count;
                        };
                        doc.Print();
                    }
                    MessageBox.Show("PDF generado.");
                }
                catch (Exception)
                {
                    MessageBox.Show("No se pudo generar el PDF.");
                }
            }
        }
    }
}