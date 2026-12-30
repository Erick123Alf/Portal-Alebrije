using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using ClosedXML.Excel;
using ExcelDataReader;

namespace Portal_Alebrije
{
    public partial class ListaClientes : Form
    {
        public ListaClientes()
        {
            InitializeComponent();
            LayoutAdaptativo.Configurar(this);
            LayoutAdaptativo.CentrarGrupoHorizontal(this, btnClientes, btnExcel, btnImportar, button2);
            DoubleBuffered = true;
            ResizeRedraw = true;

            btnClientes.Click -= btnClientes_Click; btnClientes.Click += btnClientes_Click;
            btnImportar.Click -= btnImportar_Click; btnImportar.Click += btnImportar_Click;
            btnExcel.Click -= btnExcel_Click; btnExcel.Click += btnExcel_Click;
            WindowState = FormWindowState.Maximized;

        }

        private DataTable ConsultarClientes()
        {
            var tabla = new DataTable("Clientes");
            using (SqlConnection conexion = Conexion.ObtenerConexion())
            using (var adaptador = new SqlDataAdapter(
                @"SELECT IdViajero AS [ID viajero], Nombres, Apellidos, Destino,
                         FechaViaje AS [Fecha viaje]
                  FROM Clientes ORDER BY Apellidos, Nombres", conexion))
            {
                adaptador.Fill(tabla);
            }
            return tabla;
        }

        // ---------- Clientes: ver los registrados ----------
        private void btnClientes_Click(object sender, EventArgs e)
        {
            try
            {
                MostrarTabla(ConsultarClientes());
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudieron consultar los clientes.");
            }
        }

        // ---------- Crear Excel ----------
        private void btnExcel_Click(object sender, EventArgs e)
        {
            using (var guardar = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = "Clientes.xlsx" })
            {
                if (guardar.ShowDialog() != DialogResult.OK) return;

                try
                {
                    DataTable tabla = ConsultarClientes();
                    using (var libro = new XLWorkbook())
                    {
                        var hoja = libro.Worksheets.Add(tabla, "Clientes");
                        hoja.Columns().AdjustToContents();
                        libro.SaveAs(guardar.FileName);
                    }
                    MessageBox.Show("Excel creado correctamente.");
                }
                catch (Exception)
                {
                    MessageBox.Show("No se pudo crear el archivo Excel.");
                }
            }
        }

        // ---------- Importar Excel y mostrarlo en una tabla ----------
        private void btnImportar_Click(object sender, EventArgs e)
        {
            using (var abrir = new OpenFileDialog { Filter = "Excel|*.xls;*.xlsx" })
            {
                if (abrir.ShowDialog() != DialogResult.OK) return;

                try
                {
                    DataSet datos;
                    using (var archivo = File.Open(abrir.FileName, FileMode.Open,
                                                   FileAccess.Read, FileShare.ReadWrite))
                    using (var lector = ExcelReaderFactory.CreateReader(archivo))
                    {
                        // La primera fila del Excel son los titulos de las columnas
                        datos = lector.AsDataSet(new ExcelDataSetConfiguration
                        {
                            ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = true }
                        });
                    }
                    MostrarTabla(datos.Tables[0]);
                }
                catch (Exception)
                {
                    MessageBox.Show("No se pudo importar el archivo seleccionado.");
                }
            }
        }

        private void MostrarTabla(DataTable tabla)
        {
            using (var ventana = new Form
            {
                FormBorderStyle = FormBorderStyle.None,   // sin barra blanca
                ClientSize = new Size(1013, 651),
                StartPosition = FormStartPosition.CenterScreen,
                WindowState = FormWindowState.Maximized
            })
            {
                ventana.Paint += (s, e) =>
                {
                    using (var brush = new LinearGradientBrush(ventana.ClientRectangle,
                        ColorTranslator.FromHtml("#3B5BFF"), Color.White,
                        LinearGradientMode.ForwardDiagonal))
                    {
                        e.Graphics.FillRectangle(brush, ventana.ClientRectangle);
                    }
                };
                ventana.Resize += (s, e) =>
                {
                    ventana.Region = new Region(RoundedRect(
                        new Rectangle(0, 0, ventana.Width, ventana.Height), 20));
                    ventana.Invalidate();
                };
                ventana.Region = new Region(RoundedRect(new Rectangle(0, 0, 1013, 651), 20));

                // Botones _ + X
                Color azul = ColorTranslator.FromHtml("#99B4D1");
                ventana.Controls.Add(CrearBoton("_", 860, 54, azul,
                    () => ventana.WindowState = FormWindowState.Minimized));
                ventana.Controls.Add(CrearBoton("+", 914, 54, azul,
                    () => ventana.WindowState = ventana.WindowState == FormWindowState.Maximized
                        ? FormWindowState.Normal
                        : FormWindowState.Maximized));
                ventana.Controls.Add(CrearBoton("X", 968, 45, Color.FromArgb(192, 0, 0),
                    () => ventana.Close()));

                // Titulos
                ventana.Controls.Add(new Label
                {
                    Text = "PORTAL ALEBRIJE",
                    Font = new Font("Microsoft Sans Serif", 22),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.Transparent,
                    Bounds = new Rectangle(160, 0, 690, 40),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                });
                ventana.Controls.Add(new Label
                {
                    Text = "CLIENTES",
                    Font = new Font("Microsoft Sans Serif", 22),
                    BackColor = Color.Transparent,
                    AutoSize = true,
                    Location = new Point(12, 52)
                });

                // Logo (se toma del picLogo de la ventana Clientes)
                // Primero en esta ventana; si no, en Clientes o en Pagos
                Image logo = ImagenDe(this, "panel1");
                if (logo == null)
                {
                    using (var clientes = new Clientes())
                        logo = ImagenDe(clientes, "panel1");
                }
                if (logo == null)
                {
                    using (var pagos = new Pagos())
                        logo = ImagenDe(pagos, "panel1");
                }
                if (logo != null)
                {
                    ventana.Controls.Add(new PictureBox
                    {
                        Image = logo,
                        SizeMode = PictureBoxSizeMode.Zoom,
                        BackColor = Color.Transparent,
                        Bounds = new Rectangle(890, 50, 110, 110),
                        Anchor = AnchorStyles.Top | AnchorStyles.Right
                    });
                }

                // Boton PDF (usa el mismo icono que el de Pagos)
                Button pdf = CrearBoton("", 925, 55, Color.Transparent, () => CrearPDF(tabla, logo));
                pdf.Bounds = new Rectangle(925, 505, 60, 60);
                pdf.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
                using (var pagos = new Pagos())
                {
                    pdf.BackgroundImage = ImagenDe(pagos, "btnPDF");
                }
                pdf.BackgroundImageLayout = ImageLayout.Zoom;
                if (pdf.BackgroundImage == null) pdf.Text = "PDF";
                ventana.Controls.Add(pdf);

                // Tabla con el mismo formato que la de Pagos
                ventana.Controls.Add(new DataGridView
                {
                    Bounds = new Rectangle(40, 180, 862, 440),
                    Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                             AnchorStyles.Left | AnchorStyles.Right,
                    BorderStyle = BorderStyle.FixedSingle,
                    BackgroundColor = SystemColors.AppWorkspace,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    MultiSelect = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    DataSource = tabla
                });

                // Regresar (usa el mismo icono que button1)
                Button regresar = CrearBoton("", 925, 55, Color.Transparent, () => ventana.Close());
                regresar.Bounds = new Rectangle(925, 575, 55, 50);
                regresar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
                regresar.BackgroundImage = ((Control)button1 as Button)?.Image ?? button1.BackgroundImage;
                regresar.BackgroundImageLayout = ImageLayout.Zoom;
                if (regresar.BackgroundImage == null) regresar.Text = "⟲";
                ventana.Controls.Add(regresar);

                LayoutAdaptativo.Configurar(ventana);
                ventana.ShowDialog(this);
            }
        }

        private static Image ImagenDe(Form formulario, string nombre)
        {
            Control[] encontrados = formulario.Controls.Find(nombre, true);
            if (encontrados.Length == 0) return null;

            Control control = encontrados[0];
            return (control as PictureBox)?.Image
                ?? (control as Button)?.Image
                ?? control.BackgroundImage;
        }

        // ---------- PDF de la tabla que se esta mostrando ----------
        private void CrearPDF(DataTable tabla, Image logo)
        {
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
                        float ancho = p.MarginBounds.Width / (float)tabla.Columns.Count;
                        float y = p.MarginBounds.Top;

                        using (var grande = new Font("Arial", 14, FontStyle.Bold))
                        using (var negrita = new Font("Arial", 10, FontStyle.Bold))
                        using (var normal = new Font("Arial", 10))
                        using (var formato = new StringFormat(StringFormatFlags.NoWrap))
                        {
                            formato.Trimming = StringTrimming.EllipsisCharacter;
                            p.Graphics.DrawString("Viajes Alebrije - Clientes", grande, Brushes.Black,
                                p.MarginBounds.Left, y);
                            if (logo != null)
                            {
                                int anchoLogo = logo.Width * 70 / logo.Height;
                                p.Graphics.DrawImage(logo, p.MarginBounds.Right - anchoLogo,
                                    p.MarginBounds.Top, anchoLogo, 70);
                            }
                            y += 80;

                            // Encabezado azul con letras blancas
                            using (var azulEncabezado = new SolidBrush(ColorTranslator.FromHtml("#3B5BFF")))
                                p.Graphics.FillRectangle(azulEncabezado,
                                    p.MarginBounds.Left, y, p.MarginBounds.Width, 26);
                            for (int i = 0; i < tabla.Columns.Count; i++)
                                p.Graphics.DrawString(tabla.Columns[i].ColumnName, negrita, Brushes.White,
                                    new RectangleF(p.MarginBounds.Left + i * ancho + 8, y + 5, ancho - 8, 20), formato);
                            y += 28;

                            while (fila < tabla.Rows.Count && y + 22 <= p.MarginBounds.Bottom)
                            {
                                for (int i = 0; i < tabla.Columns.Count; i++)
                                {
                                    object valor = tabla.Rows[fila][i];
                                    string texto = valor is DateTime fecha
                                        ? fecha.ToString("dd/MM/yyyy")
                                        : Convert.ToString(valor);
                                    p.Graphics.DrawString(texto, normal, Brushes.Black,
                                        new RectangleF(p.MarginBounds.Left + i * ancho + 8, y + 2, ancho - 8, 18), formato);
                                }
                                y += 22;
                                p.Graphics.DrawLine(Pens.LightGray, p.MarginBounds.Left, y,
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

        private static Button CrearBoton(string texto, int x, int ancho, Color fondo, Action accion)
        {
            var boton = new Button
            {
                Text = texto,
                Bounds = new Rectangle(x, 0, ancho, 35),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = fondo,
                Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold)
            };
            boton.FlatAppearance.BorderSize = 0;
            boton.Click += (s, e) => accion();
            return boton;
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

        private void button2_Click(object sender, EventArgs e)
        {
            Reportes reportes = new Reportes();
            reportes.Show(this);
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            UserControl userControl = new UserControl();
            userControl.Show();
            this.Hide();
        }
    }
}