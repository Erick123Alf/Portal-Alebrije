using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace Portal_Alebrije
{
    public partial class Pagos : Form
    {
        private const string TextoViajero = "N° Viajero";
        private const string TextoAnio = "Ingrese Año...";
        private static readonly Color Azul = Color.FromArgb(59, 91, 255);
        private static readonly Color AzulSeleccion = Color.FromArgb(79, 64, 230);
        private static readonly Font FuenteCelda = new Font("Segoe UI", 9.5f);
        private static readonly Font FuenteEncabezado = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        private int filaImpresion;

        public Pagos()
        {
            InitializeComponent();
            LayoutAdaptativo.Configurar(this);
            DoubleBuffered = true;
            ResizeRedraw = true;

            LlenarCombo(cmbMes, "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio",
                        "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre");
            LlenarCombo(cmbEstatus, "Pendiente", "Pagado", "Vencido");
            LlenarCombo(cmbMetPago, "Efectivo", "Tarjeta", "Transferencia");

            Marcador(txtViajero, TextoViajero);
            Marcador(txtAnio, TextoAnio);
            Marcador(txtMonto, "$");

            dgvPagos.ReadOnly = true;
            dgvPagos.AllowUserToAddRows = false;
            dgvPagos.MultiSelect = false;
            dgvPagos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPagos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            EstilizarTabla();

            // Label de mensajes: entre Observaciones y la tabla
            lblMensaje.Parent = this;
            lblMensaje.Dock = DockStyle.None;
            lblMensaje.AutoSize = true;
            lblMensaje.Visible = true;
            lblMensaje.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblMensaje.BackColor = Color.Transparent;
            lblMensaje.BringToFront();
            lblMensaje.Text = "Listo.";

            AlinearMensaje();
            Resize += (s, e) => AlinearMensaje();

            // Conecta el botón existente del diseñador
            btnBuscar.Click -= btnBuscar_Click; btnBuscar.Click += btnBuscar_Click;
            btnGuardar.Click -= btnGuardar_Click; btnGuardar.Click += btnGuardar_Click;
            btnPagar.Click -= btnPagar_Click; btnPagar.Click += btnPagar_Click;
            btnEliminar.Click -= btnEliminar_Click; btnEliminar.Click += btnEliminar_Click;
            btnPDF.Click -= btnPDF_Click; btnPDF.Click += btnPDF_Click;

            if (!SeguridadAdmin.UsuarioActualEsAdministrador)
            {
                btnPagar.Visible = false;
                btnEliminar.Visible = false;
            }

            Load += (s, e) => CargarPagos("");
            WindowState = FormWindowState.Maximized;
        }

        private static void LlenarCombo(ComboBox combo, params string[] opciones)
        {
            combo.Items.Clear();
            combo.Items.AddRange(opciones);
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.SelectedIndex = 0;
        }

        private static void Marcador(TextBox caja, string texto)
        {
            caja.Text = texto;
            caja.Enter += (s, e) => { if (caja.Text == texto) caja.Clear(); };
            caja.Leave += (s, e) => { if (caja.Text.Trim() == "") caja.Text = texto; };
        }

        private void AlinearMensaje()
        {
            if (dgvPagos == null || lblMensaje == null)
                return;

            lblMensaje.Location = new Point(
                dgvPagos.Left,
                Math.Max(0, dgvPagos.Top - lblMensaje.Height - 8));
            lblMensaje.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        }

        // Verde si el movimiento salio bien, rojo si no
        private void Mostrar(string texto, bool exito = false)
        {
            lblMensaje.ForeColor = exito ? Color.Green : Color.Red;
            lblMensaje.Text = texto;
        }

        private string Viajero()
        {
            string valor = txtViajero.Text.Trim();
            return valor == TextoViajero ? "" : valor;
        }

        // ---------- Estilo de la tabla ----------
        private void EstilizarTabla()
        {
            typeof(DataGridView).InvokeMember("DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.SetProperty,
                null, dgvPagos, new object[] { true });

            dgvPagos.BorderStyle = BorderStyle.None;
            dgvPagos.BackgroundColor = Color.White;
            dgvPagos.GridColor = Color.FromArgb(226, 230, 242);
            dgvPagos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPagos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvPagos.RowHeadersVisible = false;
            dgvPagos.EnableHeadersVisualStyles = false;
            dgvPagos.AllowUserToResizeRows = false;
            dgvPagos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPagos.ColumnHeadersHeight = 38;
            dgvPagos.RowTemplate.Height = 34;

            dgvPagos.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Azul,
                ForeColor = Color.White,
                Font = FuenteEncabezado,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 8, 0),
                SelectionBackColor = Azul,
                SelectionForeColor = Color.White
            };

            dgvPagos.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(34, 38, 58),
                Font = FuenteCelda,
                SelectionBackColor = AzulSeleccion,
                SelectionForeColor = Color.White,
                Padding = new Padding(10, 0, 8, 0),
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };

            dgvPagos.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(240, 243, 255),
                ForeColor = Color.FromArgb(34, 38, 58),
                Font = FuenteCelda,
                SelectionBackColor = AzulSeleccion,
                SelectionForeColor = Color.White,
                Padding = new Padding(10, 0, 8, 0)
            };

            dgvPagos.DataBindingComplete += (s, e) => AjustarColumnas();
            dgvPagos.CellFormatting += ColorearEstatus;
        }

        private void AjustarColumnas()
        {
            void Centrar(string columna)
            {
                if (dgvPagos.Columns.Contains(columna))
                    dgvPagos.Columns[columna].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            void Peso(string columna, float peso)
            {
                if (dgvPagos.Columns.Contains(columna))
                    dgvPagos.Columns[columna].FillWeight = peso;
            }

            Centrar("IdPago");
            Centrar("Agente");
            Centrar("Mes");
            Centrar("Año");
            Centrar("Estatus");
            Centrar("Método");

            if (dgvPagos.Columns.Contains("Monto"))
            {
                dgvPagos.Columns["Monto"].DefaultCellStyle.Format = "N2";
                dgvPagos.Columns["Monto"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvPagos.Columns.Contains("Vence"))
                dgvPagos.Columns["Vence"].DefaultCellStyle.Format = "dd/MM/yyyy";

            Peso("IdPago", 46);
            Peso("Viajero", 70);
            Peso("Agente", 52);
            Peso("Concepto", 90);
            Peso("Mes", 78);
            Peso("Año", 52);
            Peso("Monto", 72);
            Peso("Vence", 88);
            Peso("Estatus", 78);
            Peso("Método", 78);
            Peso("Observaciones", 140);
        }

        private void ColorearEstatus(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvPagos.Columns[e.ColumnIndex].Name != "Estatus" || e.Value == null)
                return;

            Color color;
            switch (Convert.ToString(e.Value))
            {
                case "Pagado": color = Color.FromArgb(18, 138, 78); break;
                case "Pendiente": color = Color.FromArgb(176, 104, 0); break;
                case "Vencido": color = Color.FromArgb(186, 38, 48); break;
                default: return;
            }

            e.CellStyle.ForeColor = color;
            e.CellStyle.Font = FuenteEncabezado;
            e.CellStyle.SelectionForeColor = Color.White;
        }

        // ---------- Mostrar pagos ----------
        private void CargarPagos(string viajero)
        {
            const string sql =
                @"SELECT IdPago, IdViajero AS Viajero, IdAgente AS Agente, Concepto, Mes, Anio AS [Año], Monto,
                         FechaVencimiento AS Vence, Estatus, MetodoPago AS [Método], Observaciones
                  FROM Pagos
                  WHERE @Id = '' OR IdViajero = @Id
                  ORDER BY IdPago DESC";
            try
            {
                var tabla = new DataTable();
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                using (var adaptador = new SqlDataAdapter(sql, conexion))
                {
                    adaptador.SelectCommand.Parameters.Add("@Id", SqlDbType.VarChar, 20).Value = viajero;
                    adaptador.Fill(tabla);
                }
                dgvPagos.DataSource = tabla;
            }
            catch (SqlException)
            {
                Mostrar("No se pudieron cargar los pagos.");
            }
        }

        // ---------- Buscar (icono del viajero) ----------
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Mostrar("");
            CargarPagos(Viajero());
            if (lblMensaje.Text == "")
                Mostrar("Pagos encontrados: " + dgvPagos.Rows.Count, true);
        }

        // ---------- Guardar (disquete) ----------
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            if (Viajero() == "" || string.IsNullOrWhiteSpace(txtConcepto.Text) ||
                !int.TryParse(txtAnio.Text, out int anio) || anio < 2000 || anio > 2100 ||
                !decimal.TryParse(txtMonto.Text.Replace("$", "").Trim(), out decimal monto) || monto <= 0)
            {
                Mostrar("Revisa el viajero, el concepto, el año y el monto.");
                return;
            }

            object agente = DBNull.Value;
            if (txtIdAgente.Text.Trim() != "")
            {
                if (!int.TryParse(txtIdAgente.Text, out int idAgente))
                {
                    Mostrar("El ID de agente debe ser un número.");
                    return;
                }
                agente = idAgente;
            }

            if (!AutorizacionSuperusuario.SolicitarAlta(this, "un pago")) return;

            const string sql =
                @"INSERT INTO Pagos (IdViajero, Concepto, Mes, Anio, Monto, FechaVencimiento,
                                     Estatus, MetodoPago, Observaciones, IdAgente)
                  VALUES (@Id, @Concepto, @Mes, @Anio, @Monto, @Vence, @Estatus, @Metodo, @Obs, @Agente)";
            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                using (var cmd = new SqlCommand(sql, conexion))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.VarChar, 20).Value = Viajero();
                    cmd.Parameters.Add("@Concepto", SqlDbType.NVarChar, 100).Value = txtConcepto.Text.Trim();
                    cmd.Parameters.Add("@Mes", SqlDbType.NVarChar, 12).Value = cmbMes.Text;
                    cmd.Parameters.Add("@Anio", SqlDbType.Int).Value = anio;
                    cmd.Parameters.Add("@Monto", SqlDbType.Decimal).Value = monto;
                    cmd.Parameters["@Monto"].Precision = 10;
                    cmd.Parameters["@Monto"].Scale = 2;
                    cmd.Parameters.Add("@Vence", SqlDbType.Date).Value = dtpVencimiento.Value.Date;
                    cmd.Parameters.Add("@Estatus", SqlDbType.NVarChar, 10).Value = cmbEstatus.Text;
                    cmd.Parameters.Add("@Metodo", SqlDbType.NVarChar, 20).Value = cmbMetPago.Text;
                    cmd.Parameters.Add("@Obs", SqlDbType.NVarChar, 300).Value = txtObservaciones.Text.Trim();
                    cmd.Parameters.Add("@Agente", SqlDbType.Int).Value = agente;
                    conexion.Open();
                    cmd.ExecuteNonQuery();
                }

                txtConcepto.Clear();
                txtMonto.Text = "$";
                txtObservaciones.Clear();
                CargarPagos(Viajero());

                string nombre = string.Join("_", Viajero().Split(Path.GetInvalidFileNameChars()));
                string ruta = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "Pagos_" + nombre + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf");

                if (GenerarPDF(ruta))
                    Mostrar("Pago registrado. PDF guardado en Documentos: " + Path.GetFileName(ruta), true);
                else
                    Mostrar("Pago registrado, pero " + lblMensaje.Text);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                Mostrar("El viajero o el agente no están registrados.");
            }
            catch (SqlException)
            {
                Mostrar("No se pudo guardar el pago.");
            }
        }

        // ---------- Marcar como pagado (icono del dinero) ----------
        private void btnPagar_Click(object sender, EventArgs e)
        {
            if (AutorizacionSuperusuario.BloquearAgente(this, "modificar información")) return;

            if (dgvPagos.CurrentRow == null)
            {
                Mostrar("Selecciona un pago de la tabla.");
                return;
            }

            int idPago = Convert.ToInt32(dgvPagos.CurrentRow.Cells["IdPago"].Value);
            if (MessageBox.Show("¿Marcar el pago " + idPago + " como PAGADO con " + cmbMetPago.Text + "?",
                    "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                using (var cmd = new SqlCommand(
                    "UPDATE Pagos SET Estatus = 'Pagado', MetodoPago = @Metodo WHERE IdPago = @IdPago",
                    conexion))
                {
                    cmd.Parameters.Add("@Metodo", SqlDbType.NVarChar, 20).Value = cmbMetPago.Text;
                    cmd.Parameters.Add("@IdPago", SqlDbType.Int).Value = idPago;
                    conexion.Open();
                    cmd.ExecuteNonQuery();
                }
                CargarPagos(Viajero());
                Mostrar("Pago " + idPago + " marcado como PAGADO.", true);
            }
            catch (SqlException)
            {
                Mostrar("No se pudo actualizar el pago.");
            }
        }

        // ---------- Eliminar pago ----------
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (AutorizacionSuperusuario.BloquearAgente(this, "eliminar información")) return;

            if (dgvPagos.CurrentRow == null)
            {
                Mostrar("Selecciona un pago de la tabla.");
                return;
            }

            int idPago = Convert.ToInt32(dgvPagos.CurrentRow.Cells["IdPago"].Value);

            if (MessageBox.Show("¿Seguro que quieres eliminar el pago " + idPago + "?",
                    "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            if (!AutorizacionSuperusuario.Solicitar(this, "eliminar este pago")) return;

            // Si la tabla queda vacía, el siguiente IdPago vuelve a 0.
            // Si aún hay pagos, el consecutivo sigue después del IdPago más alto que quede.
            const string sql = @"
DELETE FROM Pagos WHERE IdPago = @IdPago;
DECLARE @max int = (SELECT MAX(IdPago) FROM Pagos);
DECLARE @sql nvarchar(200);
IF @max IS NULL
    DBCC CHECKIDENT (N'Pagos', RESEED, -1);
ELSE
BEGIN
    SET @sql = N'DBCC CHECKIDENT (N''Pagos'', RESEED, ' + CAST(@max AS nvarchar(11)) + N')';
    EXEC (@sql);
END
SELECT COUNT(*) FROM Pagos;";

            try
            {
                int quedan;
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                using (var cmd = new SqlCommand(sql, conexion))
                {
                    cmd.Parameters.Add("@IdPago", SqlDbType.Int).Value = idPago;
                    conexion.Open();
                    quedan = Convert.ToInt32(cmd.ExecuteScalar());
                }

                CargarPagos(Viajero());
                Mostrar(quedan == 0
                    ? "Pago eliminado. El siguiente registro empezará en 0."
                    : "Pago eliminado.", true);
            }
            catch (SqlException)
            {
                Mostrar("No se pudo eliminar el pago.");
            }
        }

        // ---------- Exportar a PDF (usa "Microsoft Print to PDF" de Windows) ----------
        private void btnPDF_Click(object sender, EventArgs e)
        {
            if (dgvPagos.Rows.Count == 0)
            {
                Mostrar("No hay pagos para exportar.");
                return;
            }

            using (var guardar = new SaveFileDialog { Filter = "PDF|*.pdf", FileName = "Pagos.pdf" })
            {
                if (guardar.ShowDialog() != DialogResult.OK) return;

                if (GenerarPDF(guardar.FileName))
                    Mostrar("PDF generado: " + Path.GetFileName(guardar.FileName), true);
            }
        }

        private bool GenerarPDF(string ruta)
        {
            using (var documento = new PrintDocument())
            {
                documento.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                if (!documento.PrinterSettings.IsValid)
                {
                    Mostrar("No está instalado 'Microsoft Print to PDF'.");
                    return false;
                }
                documento.PrinterSettings.PrintToFile = true;
                documento.PrinterSettings.PrintFileName = ruta;
                documento.DefaultPageSettings.Landscape = true;
                documento.PrintController = new StandardPrintController();
                documento.BeginPrint += (s, a) => filaImpresion = 0;
                documento.PrintPage += ImprimirPagina;

                try
                {
                    documento.Print();
                    return true;
                }
                catch (Exception)
                {
                    Mostrar("No se pudo generar el PDF.");
                    return false;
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

        private void ImprimirPagina(object sender, PrintPageEventArgs e)
        {
            string[] columnas =
            {
                "Viajero", "Agente", "Concepto", "Mes", "Año",
                "Monto", "Vence", "Estatus", "Método"
            };
            float[] pesos = { 0.13f, 0.08f, 0.22f, 0.08f, 0.07f, 0.10f, 0.11f, 0.10f, 0.11f };
            float[] anchos = new float[columnas.Length];
            const float altoEncabezado = 32f;
            const float altoFila = 30f;
            float y = e.MarginBounds.Top;

            for (int i = 0; i < anchos.Length; i++)
                anchos[i] = e.MarginBounds.Width * pesos[i];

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

                e.Graphics.DrawString("Viajes Alebrije - Pagos", titulo, texto,
                    e.MarginBounds.Left, y);
                DibujarLogo(e.Graphics, e.MarginBounds);
                y += 80;

                e.Graphics.FillRectangle(azul, e.MarginBounds.Left, y,
                    e.MarginBounds.Width, altoEncabezado);

                float x = e.MarginBounds.Left;
                for (int i = 0; i < columnas.Length; i++)
                {
                    e.Graphics.DrawString(columnas[i], encabezado, blanco,
                        new RectangleF(x + 7, y, anchos[i] - 14, altoEncabezado), formato);
                    x += anchos[i];
                }

                y += altoEncabezado;

                while (filaImpresion < dgvPagos.Rows.Count && y + altoFila <= e.MarginBounds.Bottom)
                {
                    if (filaImpresion % 2 == 1)
                        e.Graphics.FillRectangle(alterna, e.MarginBounds.Left, y,
                            e.MarginBounds.Width, altoFila);

                    x = e.MarginBounds.Left;
                    for (int i = 0; i < columnas.Length; i++)
                    {
                        object valor = dgvPagos.Rows[filaImpresion].Cells[columnas[i]].Value;
                        string contenido = valor is DateTime fecha
                            ? fecha.ToString("dd/MM/yyyy")
                            : Convert.ToString(valor);

                        e.Graphics.DrawString(contenido, normal, texto,
                            new RectangleF(x + 7, y, anchos[i] - 14, altoFila), formato);
                        x += anchos[i];
                    }

                    y += altoFila;
                    e.Graphics.DrawLine(linea, e.MarginBounds.Left, y,
                        e.MarginBounds.Right, y);
                    filaImpresion++;
                }
            }

            e.HasMorePages = filaImpresion < dgvPagos.Rows.Count;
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

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (var brush = new LinearGradientBrush(ClientRectangle,
                ColorTranslator.FromHtml("#3B5BFF"), Color.White,
                LinearGradientMode.ForwardDiagonal))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
        }

        // ---------- Botones de la ventana ----------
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

            new Form1().Show();
            Close();
        }
    }
}