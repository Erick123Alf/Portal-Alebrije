using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace Portal_Alebrije
{
    public partial class Pagos : Form
    {
        private const string TextoViajero = "N° Viajero";
        private const string TextoAnio = "Ingrese Año...";
        private int filaImpresion;

        public Pagos()
        {
            InitializeComponent();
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

            // Label de mensajes: entre Observaciones y la tabla
            lblMensaje.Parent = this;
            lblMensaje.Dock = DockStyle.None;
            lblMensaje.AutoSize = true;
            lblMensaje.Visible = true;
            lblMensaje.Location = new Point(36, 214);
            lblMensaje.ForeColor = Color.Black;
            lblMensaje.BackColor = Color.Transparent;
            lblMensaje.BringToFront();
            lblMensaje.Text = "Listo.";

            // Conexion de botones (el -= evita que se ejecuten dos veces)
            btnBuscar.Click -= btnBuscar_Click; btnBuscar.Click += btnBuscar_Click;
            btnGuardar.Click -= btnGuardar_Click; btnGuardar.Click += btnGuardar_Click;
            btnPagar.Click -= btnPagar_Click; btnPagar.Click += btnPagar_Click;
            btnEliminar.Click -= btnEliminar_Click; btnEliminar.Click += btnEliminar_Click;
            btnPDF.Click -= btnPDF_Click; btnPDF.Click += btnPDF_Click;

            Load += (s, e) => CargarPagos("");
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
            catch (SqlException ex)
            {
                Mostrar("No se pudieron cargar los pagos: " + ex.Message);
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

                // Genera el PDF en la carpeta Documentos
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
            catch (SqlException ex)
            {
                Mostrar("No se pudo guardar: " + ex.Message);
            }
        }

        // ---------- Marcar como pagado (icono del dinero) ----------
        private void btnPagar_Click(object sender, EventArgs e)
        {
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
            catch (SqlException ex)
            {
                Mostrar("No se pudo actualizar: " + ex.Message);
            }
        }

        // ---------- Eliminar pago ----------
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPagos.CurrentRow == null)
            {
                Mostrar("Selecciona un pago de la tabla.");
                return;
            }

            int idPago = Convert.ToInt32(dgvPagos.CurrentRow.Cells["IdPago"].Value);

            if (MessageBox.Show("¿Seguro que quieres eliminar el pago " + idPago + "?",
                    "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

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
            catch (SqlException ex)
            {
                Mostrar("No se pudo eliminar: " + ex.Message);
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
                catch (Exception ex)
                {
                    Mostrar("No se pudo generar el PDF: " + ex.Message);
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
            string[] columnas = { "Viajero", "Agente", "Concepto", "Mes", "Año", "Monto", "Vence", "Estatus", "Método" };
            float ancho = e.MarginBounds.Width / (float)columnas.Length;
            float y = e.MarginBounds.Top;

            using (var titulo = new Font("Arial", 14, FontStyle.Bold))
            using (var negrita = new Font("Arial", 9, FontStyle.Bold))
            using (var normal = new Font("Arial", 9))
            using (var formato = new StringFormat(StringFormatFlags.NoWrap))
            {
                formato.Trimming = StringTrimming.EllipsisCharacter;
                e.Graphics.DrawString("Viajes Alebrije - Pagos", titulo, Brushes.Black, e.MarginBounds.Left, y);
                DibujarLogo(e.Graphics, e.MarginBounds);
                y += 80;

                for (int i = 0; i < columnas.Length; i++)
                    e.Graphics.DrawString(columnas[i], negrita, Brushes.Black,
                        new RectangleF(e.MarginBounds.Left + i * ancho, y, ancho, 18), formato);
                y += 22;

                while (filaImpresion < dgvPagos.Rows.Count && y + 18 <= e.MarginBounds.Bottom)
                {
                    for (int i = 0; i < columnas.Length; i++)
                    {
                        object valor = dgvPagos.Rows[filaImpresion].Cells[columnas[i]].Value;
                        string texto = valor is DateTime fecha
                            ? fecha.ToString("dd/MM/yyyy")
                            : Convert.ToString(valor);
                        e.Graphics.DrawString(texto, normal, Brushes.Black,
                            new RectangleF(e.MarginBounds.Left + i * ancho, y, ancho, 18), formato);
                    }
                    y += 18;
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
            new Form1().Show();
            Hide();
        }
    }
}