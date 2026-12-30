using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Portal_Alebrije
{
    public partial class Reportes : Form
    {
        private static readonly Color Azul = Color.FromArgb(59, 91, 255);
        private static readonly Color AzulSeleccion = Color.FromArgb(79, 64, 230);
        private static readonly Color AzulAlterno = Color.FromArgb(240, 243, 255);
        private static readonly Color Texto = Color.FromArgb(34, 38, 58);

        private static readonly Font FuenteCelda = new Font("Segoe UI", 9.5f);
        private static readonly Font FuenteEncabezado =
            new Font("Segoe UI", 9.5f, FontStyle.Bold);

        public Reportes()
        {
            InitializeComponent();
            ConfigurarTabla();

            dtpInicio.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpFin.Value = DateTime.Today;

            label2.Text = "Vencimiento desde";
            label3.Text = "Hasta";
            label2.AutoSize = true;
            label3.AutoSize = true;
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label3.TextAlign = ContentAlignment.MiddleCenter;

            lblMensaje.Text = "Selecciona el periodo del reporte.";
            lblMensaje.ForeColor = Texto;

            btnBuscarPago.Click -= btnBuscarPago_Click;
            btnBuscarPago.Click += btnBuscarPago_Click;

            Load += (s, e) =>
            {
                CargarReporte(false);
                AlinearVentana();
            };
            Resize += (s, e) => AlinearVentana();

            button7.Click += (s, e) => Application.Exit();
            button8.Click += (s, e) =>
            {
                WindowState = WindowState == FormWindowState.Maximized
                    ? FormWindowState.Normal
                    : FormWindowState.Maximized;
            };
            button9.Click += (s, e) => WindowState = FormWindowState.Minimized;
            button1.Click += button1_Click;

            WindowState = FormWindowState.Maximized;
            AlinearVentana();
        }

        private void AlinearVentana()
        {
            if (ClientSize.Width <= 1 || ClientSize.Height <= 1)
                return;

            panel2.Bounds = new Rectangle(0, 0, ClientSize.Width, 48);
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            label6.AutoSize = true;
            label6.Location = new Point(
                Math.Max(0, (panel2.ClientSize.Width - label6.Width) / 2),
                6);

            int margen = Math.Max(24, ClientSize.Width / 30);
            int panelDerecho = ClientSize.Width / 7;
            if (panelDerecho < 150) panelDerecho = 150;
            if (panelDerecho > 210) panelDerecho = 210;
            int separacion = Math.Max(12, margen / 2);
            int tablaIzquierda = margen;
            int tablaDerecha = panelDerecho + separacion;
            int tablaAncho = Math.Max(300, ClientSize.Width - tablaIzquierda - tablaDerecha);

            int barraSuperior = panel2.Bottom + 34;
            int barraInferior = Math.Max(110, ClientSize.Height / 6);

            dgvReporte.Bounds = new Rectangle(
                tablaIzquierda,
                barraSuperior,
                tablaAncho,
                Math.Max(220, ClientSize.Height - barraSuperior - barraInferior));
            dgvReporte.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                                AnchorStyles.Left | AnchorStyles.Right;

            int derechoIzquierda = dgvReporte.Right + separacion;
            int derechoAncho = Math.Min(panelDerecho,
                ClientSize.Width - derechoIzquierda - margen);
            if (derechoAncho < 120)
                derechoAncho = 120;

            dtpInicio.Size = new Size(derechoAncho, 26);
            dtpInicio.Location = new Point(derechoIzquierda, barraSuperior + 34);
            dtpInicio.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            dtpFin.Size = dtpInicio.Size;
            dtpFin.Location = new Point(derechoIzquierda, dtpInicio.Bottom + 45);
            dtpFin.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            AlinearEtiquetasFechas();

            panel1.Size = new Size(Math.Min(150, derechoAncho), Math.Min(150, derechoAncho));
            panel1.Location = new Point(
                derechoIzquierda + (derechoAncho - panel1.Width) / 2,
                dtpFin.Bottom + 32);
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            int botonesBase = ClientSize.Height - 82;
            int accionesAncho = 190;
            int accionesIzquierda = ClientSize.Width - margen - accionesAncho;

            button1.Bounds = new Rectangle(margen, botonesBase, 64, 58);
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btnBuscarPago.Bounds = new Rectangle(
                accionesIzquierda, botonesBase, 64, 58);
            btnBuscarPago.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            button2.Bounds = new Rectangle(
                accionesIzquierda + 74, botonesBase, 64, 58);
            button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            lblMensaje.Bounds = new Rectangle(
                button1.Right + 18,
                botonesBase + 18,
                Math.Max(200, accionesIzquierda - button1.Right - 36),
                32);
            lblMensaje.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            button9.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button7.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            button9.Location = new Point(panel2.ClientSize.Width - 145, 0);
            button8.Location = new Point(panel2.ClientSize.Width - 97, 0);
            button7.Location = new Point(panel2.ClientSize.Width - 49, 0);

            Invalidate();
        }

        private GraphicsPath RoundedRect(Rectangle rectangulo, int radio)
        {
            int diametro = radio * 2;
            var path = new GraphicsPath();

            path.AddArc(rectangulo.X, rectangulo.Y, diametro, diametro, 180, 90);
            path.AddArc(rectangulo.Right - diametro, rectangulo.Y, diametro, diametro, 270, 90);
            path.AddArc(
                rectangulo.Right - diametro,
                rectangulo.Bottom - diametro,
                diametro,
                diametro,
                0,
                90);
            path.AddArc(rectangulo.X, rectangulo.Bottom - diametro, diametro, diametro, 90, 90);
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

            using (var brush = new LinearGradientBrush(
                ClientRectangle,
                ColorTranslator.FromHtml("#3B5BFF"),
                Color.White,
                LinearGradientMode.ForwardDiagonal))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
        }

        private void ConfigurarTabla()
        {
            dgvReporte.ReadOnly = true;
            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.AllowUserToDeleteRows = false;
            dgvReporte.MultiSelect = false;
            dgvReporte.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporte.RowHeadersVisible = false;
            dgvReporte.EnableHeadersVisualStyles = false;
            dgvReporte.BackgroundColor = Color.White;
            dgvReporte.BorderStyle = BorderStyle.None;
            dgvReporte.GridColor = Color.FromArgb(226, 230, 242);
            dgvReporte.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvReporte.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvReporte.ColumnHeadersHeight = 38;
            dgvReporte.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvReporte.RowTemplate.Height = 34;

            dgvReporte.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Azul,
                ForeColor = Color.White,
                Font = FuenteEncabezado,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 6, 0),
                SelectionBackColor = Azul,
                SelectionForeColor = Color.White
            };

            dgvReporte.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Texto,
                Font = FuenteCelda,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 6, 0),
                SelectionBackColor = AzulSeleccion,
                SelectionForeColor = Color.White
            };

            dgvReporte.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = AzulAlterno,
                ForeColor = Texto,
                Font = FuenteCelda,
                Padding = new Padding(8, 0, 6, 0),
                SelectionBackColor = AzulSeleccion,
                SelectionForeColor = Color.White
            };

            dgvReporte.CellFormatting += dgvReporte_CellFormatting;
        }

        private void CargarReporte(bool mostrarResultado)
        {
            DateTime inicio = dtpInicio.Value.Date;
            DateTime fin = dtpFin.Value.Date;

            if (inicio > fin)
            {
                dgvReporte.DataSource = null;
                lblMensaje.ForeColor = Color.Firebrick;
                lblMensaje.Text = "La fecha inicial no puede ser posterior a la fecha final.";
                return;
            }

            const string sql =
                @"SELECT IdPago,
                         IdViajero AS Viajero,
                         IdAgente AS Agente,
                         Concepto,
                         Mes,
                         Anio AS [Año],
                         Monto,
                         FechaVencimiento AS Vence,
                         Estatus,
                         MetodoPago AS [Método],
                         Observaciones
                  FROM Pagos
                  WHERE FechaVencimiento >= @Inicio
                    AND FechaVencimiento < DATEADD(day, 1, @Fin)
                  ORDER BY FechaVencimiento, IdPago";

            try
            {
                var tabla = new DataTable();

                using (SqlConnection conexion = Conexion.ObtenerConexion())
                using (var adaptador = new SqlDataAdapter(sql, conexion))
                {
                    adaptador.SelectCommand.Parameters.Add("@Inicio", SqlDbType.Date).Value = inicio;
                    adaptador.SelectCommand.Parameters.Add("@Fin", SqlDbType.Date).Value = fin;
                    adaptador.Fill(tabla);
                }

                dgvReporte.DataSource = tabla;
                AjustarColumnas();

                if (!mostrarResultado)
                    return;

                if (tabla.Rows.Count == 0)
                {
                    lblMensaje.ForeColor = Color.Firebrick;
                    lblMensaje.Text = "No se encontraron pagos para ese periodo.";
                    return;
                }

                decimal total = Convert.ToDecimal(tabla.Compute("SUM(Monto)", string.Empty));
                string sustantivo = tabla.Rows.Count == 1 ? "pago" : "pagos";

                lblMensaje.ForeColor = Color.FromArgb(18, 138, 78);
                lblMensaje.Text = "Se encontraron " + tabla.Rows.Count + " " + sustantivo
                    + ". Total: " + total.ToString("N2");
            }
            catch (SqlException)
            {
                dgvReporte.DataSource = null;
                lblMensaje.ForeColor = Color.Firebrick;
                lblMensaje.Text = "No se pudo generar el reporte. Inténtalo más tarde.";
            }
        }

        private void AjustarColumnas()
        {
            if (dgvReporte.Columns.Contains("Monto"))
            {
                dgvReporte.Columns["Monto"].DefaultCellStyle.Format = "N2";
                dgvReporte.Columns["Monto"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }

            if (dgvReporte.Columns.Contains("Vence"))
            {
                dgvReporte.Columns["Vence"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvReporte.Columns["Vence"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            CentrarColumna("IdPago");
            CentrarColumna("Agente");
            CentrarColumna("Mes");
            CentrarColumna("Año");
            CentrarColumna("Estatus");
            CentrarColumna("Método");

            AsignarPeso("IdPago", 46);
            AsignarPeso("Viajero", 70);
            AsignarPeso("Agente", 52);
            AsignarPeso("Concepto", 90);
            AsignarPeso("Mes", 78);
            AsignarPeso("Año", 52);
            AsignarPeso("Monto", 72);
            AsignarPeso("Vence", 88);
            AsignarPeso("Estatus", 78);
            AsignarPeso("Método", 78);
            AsignarPeso("Observaciones", 140);
        }

        private void CentrarColumna(string nombre)
        {
            if (dgvReporte.Columns.Contains(nombre))
            {
                dgvReporte.Columns[nombre].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void AsignarPeso(string nombre, float peso)
        {
            if (dgvReporte.Columns.Contains(nombre))
                dgvReporte.Columns[nombre].FillWeight = peso;
        }

        private void dgvReporte_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                dgvReporte.Columns[e.ColumnIndex].Name != "Estatus" ||
                e.Value == null)
            {
                return;
            }

            switch (Convert.ToString(e.Value))
            {
                case "Pagado":
                    e.CellStyle.ForeColor = Color.FromArgb(18, 138, 78);
                    break;
                case "Pendiente":
                    e.CellStyle.ForeColor = Color.FromArgb(176, 104, 0);
                    break;
                case "Vencido":
                    e.CellStyle.ForeColor = Color.FromArgb(186, 38, 48);
                    break;
                default:
                    return;
            }

            e.CellStyle.Font = FuenteEncabezado;
            e.CellStyle.SelectionForeColor = Color.White;
        }

        private void AlinearEtiquetasFechas()
        {
            label2.Left = dtpInicio.Left + (dtpInicio.Width - label2.Width) / 2;
            label2.Top = dtpInicio.Top - label2.Height - 5;

            label3.Left = dtpFin.Left + (dtpFin.Width - label3.Width) / 2;
            label3.Top = dtpFin.Top - label3.Height - 5;
        }

        private void btnBuscarPago_Click(object sender, EventArgs e)
        {
            CargarReporte(true);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Owner != null)
            {
                Owner.Show();
                Close();
            }
            else
            {
                new Form1().Show();
                Hide();
            }
        }
    }
}
