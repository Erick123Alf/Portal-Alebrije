using System;
using System.Data;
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

            AjustarRiel();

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
            AjustarRiel();
        }

        private void AjustarRiel()
        {
            int diametro = Math.Max(panl.Width, panl.Height) + 40;
            int centroX = panl.Left + panl.Width / 2;
            int centroY = panl.Top + panl.Height / 2;
            riel = new Rectangle(centroX - diametro / 2, centroY - diametro / 2,
                diametro, diametro);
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

            Rectangle circulo = Rectangle.Inflate(riel, -6, -6);
            using (var fondo = new Pen(Color.FromArgb(110, 255, 255, 255), 12))
                g.DrawArc(fondo, circulo, 0, 360);

            float barrido = 360f * valor / 100f;
            if (barrido > 0)
            {
                using (var degradado = new LinearGradientBrush(riel,
                    Color.FromArgb(42, 31, 255), Color.FromArgb(224, 31, 232), 0f))
                using (var progreso = new Pen(degradado, 12))
                {
                    progreso.StartCap = LineCap.Round;
                    progreso.EndCap = LineCap.Round;
                    g.DrawArc(progreso, circulo, -90, barrido);
                }
            }
        }

    }

    internal sealed class Politicas : Form
    {
        public Politicas()
        {
            Text = "Políticas de uso y privacidad";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = true;
            ClientSize = new Size(720, 570);
            BackColor = Color.White;

            var titulo = new Label
            {
                Text = "Políticas de uso y privacidad",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(59, 91, 255),
                Location = new Point(28, 22),
                Size = new Size(664, 38)
            };

            var contenido = new RichTextBox
            {
                Location = new Point(28, 75),
                Size = new Size(664, 390),
                ReadOnly = true,
                DetectUrls = false,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10),
                ScrollBars = RichTextBoxScrollBars.Vertical,
                Text =
                    "USO DE LA APLICACIÓN\n\n" +
                    "Portal Alebrije está destinado a gestionar clientes, viajes, agentes y pagos de la agencia. " +
                    "Úsalo únicamente para fines autorizados, comprueba los datos antes de guardarlos o eliminarlos " +
                    "y no compartas información ni exportaciones con personas no autorizadas.\n\n" +
                    "DATOS Y PRIVACIDAD\n\n" +
                    "La aplicación puede tratar identificadores y nombres de viajeros, destino y fecha del viaje, " +
                    "datos de contacto de agentes y datos de pagos, como importe, estado, método y observaciones. " +
                    "La base de datos configurada por el programa es LocalDB en este equipo. Los informes PDF y " +
                    "las hojas Excel se guardan en la ubicación que el usuario seleccione.\n\n" +
                    "Protege tu sesión de Windows y los archivos exportados. No introduzcas números completos de " +
                    "tarjeta, códigos de seguridad ni otros datos financieros que no sean necesarios. Para ejercer " +
                    "derechos sobre los datos, contacta con la entidad responsable de la agencia.\n\n" +
                    "AVISO PARA LA AGENCIA\n\n" +
                    "Antes de usar el sistema con datos reales, la entidad responsable debe completar y comunicar " +
                    "su identidad y contacto, la finalidad y base jurídica del tratamiento, los plazos de conservación " +
                    "y el procedimiento para ejercer los derechos aplicables. Este aviso de la aplicación no sustituye " +
                    "la política de privacidad oficial de la agencia."
            };

            var aviso = new Label
            {
                Text = "Al continuar confirmas que has leído este aviso.",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(80, 80, 80),
                Location = new Point(28, 480),
                Size = new Size(460, 28),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var continuar = new Button
            {
                Text = "Continuar",
                DialogResult = DialogResult.OK,
                BackColor = Color.FromArgb(59, 91, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(552, 510),
                Size = new Size(140, 38)
            };
            continuar.FlatAppearance.BorderSize = 0;

            Controls.Add(titulo);
            Controls.Add(contenido);
            Controls.Add(aviso);
            Controls.Add(continuar);
            AcceptButton = continuar;
        }
    }

    internal sealed class AccesoAdministrador : Form
    {
        private readonly bool primerInicio;
        private readonly TextBox txtUsuario = new TextBox();
        private readonly TextBox txtClave = new TextBox { UseSystemPasswordChar = true };
        private readonly TextBox txtConfirmar = new TextBox { UseSystemPasswordChar = true };
        private readonly Label lblConfirmar;
        private readonly Label lblEstado;

        internal AccesoAdministrador()
        {
            primerInicio = SeguridadAdmin.ContarCuentas() == 0;
            Text = "Acceso al portal";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(460, 420);
            BackColor = Color.White;

            var titulo = new Label
            {
                Text = primerInicio ? "Crear superusuario" : "Acceso al portal",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(59, 91, 255),
                Location = new Point(24, 20),
                Size = new Size(412, 38)
            };
            var informacion = new Label
            {
                Text = primerInicio
                    ? "Primer inicio: crea una cuenta con al menos 12 caracteres de contraseña."
                    : "Inicia sesión con tu cuenta de usuario.",
                Font = new Font("Segoe UI", 9),
                Location = new Point(26, 65),
                Size = new Size(410, 36)
            };

            Controls.Add(titulo);
            Controls.Add(informacion);
            Controls.Add(CrearEtiqueta("Usuario", 28, 112));
            txtUsuario.Location = new Point(28, 135);
            txtUsuario.Size = new Size(404, 27);
            txtUsuario.MaxLength = 50;
            Controls.Add(txtUsuario);

            Controls.Add(CrearEtiqueta("Contraseña", 28, 174));
            txtClave.Location = new Point(28, 197);
            txtClave.Size = new Size(404, 27);
            txtClave.MaxLength = 128;
            Controls.Add(txtClave);

            lblConfirmar = CrearEtiqueta("Repite la contraseña", 28, 236);
            lblConfirmar.Visible = primerInicio;
            txtConfirmar.Location = new Point(28, 259);
            txtConfirmar.Size = new Size(404, 27);
            txtConfirmar.MaxLength = 128;
            txtConfirmar.Visible = primerInicio;
            Controls.Add(lblConfirmar);
            Controls.Add(txtConfirmar);

            lblEstado = new Label
            {
                ForeColor = Color.Firebrick,
                Font = new Font("Segoe UI", 9),
                Location = new Point(28, 302),
                Size = new Size(404, 42)
            };
            Controls.Add(lblEstado);

            var continuar = CrearBoton(primerInicio ? "Crear superusuario" : "Entrar", 292, 360, 140);
            continuar.Click += Continuar_Click;
            Controls.Add(continuar);

            var crearCuenta = CrearBoton("Administrar cuentas", 28, 360, 220);
            crearCuenta.Visible = !primerInicio;
            crearCuenta.Click += CrearCuenta_Click;
            Controls.Add(crearCuenta);

            AcceptButton = continuar;
        }

        private void Continuar_Click(object sender, EventArgs e)
        {
            if (primerInicio)
            {
                if (!string.Equals(txtClave.Text, txtConfirmar.Text, StringComparison.Ordinal))
                {
                    lblEstado.Text = "Las contraseñas no coinciden.";
                    return;
                }

                try
                {
                    if (!SeguridadAdmin.CrearPrimerSuperusuario(txtUsuario.Text, txtClave.Text))
                    {
                        lblEstado.Text = "Ya existe una cuenta. Reinicia la aplicación e inicia sesión.";
                        return;
                    }
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (ArgumentException ex)
                {
                    lblEstado.Text = ex.Message;
                }
                catch (Exception)
                {
                    lblEstado.Text = "No se pudo crear el superusuario.";
                }
                return;
            }

            try
            {
                if (!SeguridadAdmin.IniciarSesion(txtUsuario.Text, txtClave.Text))
                {
                    lblEstado.Text = "Credenciales no válidas, cuenta bloqueada o sin permiso.";
                    txtClave.Clear();
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception)
            {
                lblEstado.Text = "No se pudo validar el acceso.";
            }
        }

        private void CrearCuenta_Click(object sender, EventArgs e)
        {
            if (!AutorizacionSuperusuario.Solicitar(this, "gestionar las cuentas")) return;

            using (var gestionar = new GestionCuentas())
                gestionar.ShowDialog(this);
        }

        private static Label CrearEtiqueta(string texto, int x, int y)
        {
            return new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(x, y),
                Size = new Size(404, 20)
            };
        }

        private static Button CrearBoton(string texto, int x, int y, int ancho)
        {
            var boton = new Button
            {
                Text = texto,
                Location = new Point(x, y),
                Size = new Size(ancho, 38),
                BackColor = Color.FromArgb(59, 91, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            boton.FlatAppearance.BorderSize = 0;
            return boton;
        }
    }

    internal sealed class CrearAdministrador : Form
    {
        private readonly TextBox txtSuperusuario = new TextBox();
        private readonly TextBox txtClaveSuperusuario = new TextBox { UseSystemPasswordChar = true };
        private readonly TextBox txtUsuario = new TextBox();
        private readonly TextBox txtClave = new TextBox { UseSystemPasswordChar = true };
        private readonly TextBox txtConfirmar = new TextBox { UseSystemPasswordChar = true };
        private readonly ComboBox cmbRol = new ComboBox();
        private readonly Label lblEstado = new Label();

        internal CrearAdministrador()
        {
            Text = "Crear cuenta";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(500, 530);
            BackColor = Color.White;

            Controls.Add(CrearEtiqueta("Autorización de superusuario", 24, 20));
            AgregarCampo("Usuario superusuario", txtSuperusuario, 24, 45, 50);
            AgregarCampo("Contraseña superusuario", txtClaveSuperusuario, 24, 92, 128);
            Controls.Add(CrearEtiqueta("Nueva cuenta", 24, 145));
            AgregarCampo("Usuario", txtUsuario, 24, 170, 50);
            AgregarCampo("Contraseña (mínimo 12 caracteres)", txtClave, 24, 217, 128);
            AgregarCampo("Repite la contraseña", txtConfirmar, 24, 264, 128);

            Controls.Add(CrearEtiqueta("Derechos", 24, 318));
            cmbRol.Location = new Point(24, 340);
            cmbRol.Size = new Size(300, 26);
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.Items.AddRange(new object[] { "Administrador", "Superusuario", "Solo agente" });
            cmbRol.SelectedIndex = 0;
            Controls.Add(cmbRol);

            lblEstado = new Label
            {
                ForeColor = Color.Firebrick,
                Location = new Point(24, 355),
                Size = new Size(452, 60)
            };
            Controls.Add(lblEstado);

            var crear = new Button
            {
                Text = "Crear cuenta",
                Location = new Point(336, 462),
                Size = new Size(140, 38),
                BackColor = Color.FromArgb(59, 91, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            crear.FlatAppearance.BorderSize = 0;
            crear.Click += Crear_Click;
            Controls.Add(crear);
            AcceptButton = crear;
        }

        private void Crear_Click(object sender, EventArgs e)
        {
            if (!string.Equals(txtClave.Text, txtConfirmar.Text, StringComparison.Ordinal))
            {
                lblEstado.Text = "Las contraseñas nuevas no coinciden.";
                return;
            }

            try
            {
                if (!SeguridadAdmin.ValidarSuperusuario(txtSuperusuario.Text, txtClaveSuperusuario.Text))
                {
                    lblEstado.Text = "No se pudo validar la autorización de superusuario.";
                    txtClaveSuperusuario.Clear();
                    return;
                }

                bool superusuario = cmbRol.SelectedIndex == 1;
                bool administrador = cmbRol.SelectedIndex != 2;
                SeguridadAdmin.CrearAdministrador(txtUsuario.Text, txtClave.Text, administrador, superusuario);
                MessageBox.Show(this, "Cuenta creada.", "Administración",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                lblEstado.Text = ex.Message;
            }
            catch (Exception)
            {
                lblEstado.Text = "No se pudo crear la cuenta. Comprueba que el usuario no exista.";
            }
        }

        private void AgregarCampo(string etiqueta, TextBox caja, int x, int y, int maxLength)
        {
            Controls.Add(CrearEtiqueta(etiqueta, x, y));
            caja.Location = new Point(x, y + 22);
            caja.Size = new Size(452, 26);
            caja.MaxLength = maxLength;
            Controls.Add(caja);
        }

        private static Label CrearEtiqueta(string texto, int x, int y)
        {
            return new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(x, y),
                Size = new Size(452, 20)
            };
        }
    }

    internal sealed class GestionCuentas : Form
    {
        private readonly DataGridView tabla = new DataGridView();
        private readonly ComboBox cmbDerechos = new ComboBox();
        private readonly CheckBox chkActivo = new CheckBox();
        private readonly Label lblEstado = new Label();

        internal GestionCuentas()
        {
            Text = "Administrar cuentas";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(720, 540);
            BackColor = Color.White;

            tabla.Location = new Point(20, 20);
            tabla.Size = new Size(680, 270);
            tabla.ReadOnly = true;
            tabla.AllowUserToAddRows = false;
            tabla.AllowUserToDeleteRows = false;
            tabla.MultiSelect = false;
            tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabla.RowHeadersVisible = false;
            tabla.SelectionChanged += (s, e) => CargarDerechosSeleccionados();
            Controls.Add(tabla);

            Controls.Add(new Label
            {
                Text = "Derechos de la cuenta seleccionada",
                Location = new Point(20, 300),
                Size = new Size(250, 22),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            cmbDerechos.Location = new Point(20, 326);
            cmbDerechos.Size = new Size(190, 26);
            cmbDerechos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDerechos.Items.AddRange(new object[] { "Administrador", "Superusuario", "Solo agente" });
            Controls.Add(cmbDerechos);

            chkActivo.Text = "Cuenta activa";
            chkActivo.Location = new Point(230, 326);
            chkActivo.Size = new Size(150, 26);
            Controls.Add(chkActivo);

            var guardarDerechos = CrearBoton("Guardar derechos", 410, 320, 180);
            guardarDerechos.Click += GuardarDerechos_Click;
            Controls.Add(guardarDerechos);

            var crear = CrearBoton("Crear cuenta", 20, 380, 165);
            crear.Click += Crear_Click;
            var cambiar = CrearBoton("Cambiar contraseña", 198, 380, 175);
            cambiar.Click += Cambiar_Click;
            var eliminar = CrearBoton("Eliminar cuenta", 386, 380, 145);
            eliminar.Click += Eliminar_Click;
            var cerrar = CrearBoton("Cerrar", 555, 380, 145);
            cerrar.Click += (s, e) => Close();
            Controls.Add(crear);
            Controls.Add(cambiar);
            Controls.Add(eliminar);
            Controls.Add(cerrar);

            lblEstado = new Label
            {
                Location = new Point(20, 430),
                Size = new Size(680, 80),
                ForeColor = Color.FromArgb(80, 80, 80),
                Text = "Los cambios de cuenta requieren autorización de superusuario."
            };
            Controls.Add(lblEstado);

            Recargar();
        }

        private void CargarDerechosSeleccionados()
        {
            if (!tabla.Columns.Contains("IsSuperUser") || !tabla.Columns.Contains("IsAdmin") ||
                tabla.CurrentRow == null ||
                tabla.CurrentRow.Cells["IsSuperUser"].Value == null)
                return;

            bool superusuario = Convert.ToBoolean(tabla.CurrentRow.Cells["IsSuperUser"].Value);
            bool administrador = Convert.ToBoolean(tabla.CurrentRow.Cells["IsAdmin"].Value);
            cmbDerechos.SelectedIndex = superusuario ? 1 : administrador ? 0 : 2;
            chkActivo.Checked = Convert.ToBoolean(
                tabla.CurrentRow.Cells["IsEnabled"].Value);
        }

        private void GuardarDerechos_Click(object sender, EventArgs e)
        {
            int userId;
            string usuario;
            if (!ObtenerSeleccion(out userId, out usuario)) return;
            if (cmbDerechos.SelectedIndex < 0)
            {
                MostrarEstado("Selecciona los derechos que tendrá la cuenta.", false);
                return;
            }
            if (!AutorizacionSuperusuario.Solicitar(this, "modificar los derechos de " + usuario)) return;

            try
            {
                bool superusuario = cmbDerechos.SelectedIndex == 1;
                bool administrador = cmbDerechos.SelectedIndex != 2;
                if (!SeguridadAdmin.CambiarDerechos(
                    userId, administrador, superusuario, chkActivo.Checked))
                {
                    MostrarEstado("La cuenta ya no existe.", false);
                    return;
                }
                Recargar();
                MostrarEstado("Derechos de la cuenta actualizados.", true);
            }
            catch (InvalidOperationException ex)
            {
                MostrarEstado(ex.Message, false);
            }
            catch (Exception)
            {
                MostrarEstado("No se pudieron modificar los derechos de la cuenta.", false);
            }
        }

        private void Crear_Click(object sender, EventArgs e)
        {
            using (var crear = new CrearAdministrador())
            {
                if (crear.ShowDialog(this) == DialogResult.OK)
                {
                    Recargar();
                    MostrarEstado("Cuenta creada.", true);
                }
            }
        }

        private void Cambiar_Click(object sender, EventArgs e)
        {
            int userId;
            string usuario;
            if (!ObtenerSeleccion(out userId, out usuario)) return;

            using (var cambiar = new CambiarClaveCuenta(usuario))
            {
                if (cambiar.ShowDialog(this) != DialogResult.OK) return;
                if (!AutorizacionSuperusuario.Solicitar(this, "cambiar la contraseña de " + usuario)) return;

                try
                {
                    if (!SeguridadAdmin.CambiarClave(userId, cambiar.NuevaClave))
                    {
                        MostrarEstado("La cuenta ya no existe.", false);
                        return;
                    }
                    MostrarEstado("Contraseña actualizada.", true);
                }
                catch (ArgumentException ex)
                {
                    MostrarEstado(ex.Message, false);
                }
                catch (Exception)
                {
                    MostrarEstado("No se pudo cambiar la contraseña.", false);
                }
            }
        }

        private void Eliminar_Click(object sender, EventArgs e)
        {
            int userId;
            string usuario;
            if (!ObtenerSeleccion(out userId, out usuario)) return;

            if (MessageBox.Show(this, "¿Eliminar la cuenta " + usuario + "?", "Confirmar eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            if (!AutorizacionSuperusuario.Solicitar(this, "eliminar la cuenta " + usuario)) return;

            try
            {
                if (!SeguridadAdmin.EliminarCuenta(userId))
                {
                    MostrarEstado("La cuenta ya no existe.", false);
                    return;
                }
                Recargar();
                MostrarEstado("Cuenta eliminada.", true);
            }
            catch (InvalidOperationException ex)
            {
                MostrarEstado(ex.Message, false);
            }
            catch (Exception)
            {
                MostrarEstado("No se pudo eliminar la cuenta.", false);
            }
        }

        private bool ObtenerSeleccion(out int userId, out string usuario)
        {
            userId = 0;
            usuario = null;
            if (tabla.CurrentRow == null)
            {
                MostrarEstado("Selecciona una cuenta.", false);
                return false;
            }

            userId = Convert.ToInt32(tabla.CurrentRow.Cells["UserId"].Value);
            usuario = Convert.ToString(tabla.CurrentRow.Cells["UserName"].Value);
            return true;
        }

        private void Recargar()
        {
            try
            {
                tabla.DataSource = SeguridadAdmin.ListarCuentas();
                tabla.Columns["UserId"].Visible = false;
                tabla.Columns["UserName"].HeaderText = "Usuario";
                tabla.Columns["IsAdmin"].Visible = false;
                tabla.Columns["IsSuperUser"].Visible = false;
                tabla.Columns["Derechos"].HeaderText = "Derechos";
                tabla.Columns["IsEnabled"].HeaderText = "Activo";
                tabla.Columns["CreatedUtc"].HeaderText = "Creado (UTC)";
                tabla.Columns["CreatedUtc"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            catch (Exception)
            {
                MostrarEstado("No se pudieron cargar las cuentas.", false);
            }
        }

        private void MostrarEstado(string mensaje, bool exito)
        {
            lblEstado.ForeColor = exito ? Color.Green : Color.Red;
            lblEstado.Text = mensaje;
        }

        private static Button CrearBoton(string texto, int x, int y, int ancho)
        {
            var boton = new Button
            {
                Text = texto,
                Location = new Point(x, y),
                Size = new Size(ancho, 38),
                BackColor = Color.FromArgb(59, 91, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            boton.FlatAppearance.BorderSize = 0;
            return boton;
        }
    }

    internal sealed class CambiarClaveCuenta : Form
    {
        private readonly TextBox txtClave = new TextBox { UseSystemPasswordChar = true, MaxLength = 128 };
        private readonly TextBox txtConfirmar = new TextBox { UseSystemPasswordChar = true, MaxLength = 128 };
        private readonly Label lblEstado = new Label();

        internal string NuevaClave { get { return txtClave.Text; } }

        internal CambiarClaveCuenta(string usuario)
        {
            Text = "Cambiar contraseña";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(440, 300);
            BackColor = Color.White;

            Controls.Add(new Label
            {
                Text = "Nueva contraseña para " + usuario,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(22, 20),
                Size = new Size(396, 28)
            });
            AgregarCampo("Contraseña (mínimo 12 caracteres)", txtClave, 22, 65);
            AgregarCampo("Repite la contraseña", txtConfirmar, 22, 125);

            lblEstado = new Label
            {
                ForeColor = Color.Firebrick,
                Location = new Point(22, 185),
                Size = new Size(396, 36)
            };
            Controls.Add(lblEstado);

            var guardar = new Button
            {
                Text = "Cambiar",
                Location = new Point(278, 235),
                Size = new Size(140, 38),
                BackColor = Color.FromArgb(59, 91, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            guardar.FlatAppearance.BorderSize = 0;
            guardar.Click += Guardar_Click;
            Controls.Add(guardar);
            AcceptButton = guardar;
        }

        private void Guardar_Click(object sender, EventArgs e)
        {
            if (txtClave.Text.Length < 12)
            {
                lblEstado.Text = "La contraseña debe tener al menos 12 caracteres.";
                return;
            }
            if (!string.Equals(txtClave.Text, txtConfirmar.Text, StringComparison.Ordinal))
            {
                lblEstado.Text = "Las contraseñas no coinciden.";
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void AgregarCampo(string texto, TextBox caja, int x, int y)
        {
            Controls.Add(new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(x, y),
                Size = new Size(396, 20)
            });
            caja.Location = new Point(x, y + 23);
            caja.Size = new Size(396, 26);
            Controls.Add(caja);
        }
    }

    internal sealed class AutorizacionSuperusuario : Form
    {
        private readonly TextBox txtUsuario = new TextBox();
        private readonly TextBox txtClave = new TextBox { UseSystemPasswordChar = true };
        private readonly Label lblEstado = new Label();

        private AutorizacionSuperusuario(string accion)
        {
            Text = "Autorización de superusuario";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(420, 290);
            BackColor = Color.White;

            Controls.Add(new Label
            {
                Text = "Para " + accion + ", introduce las credenciales de un superusuario.",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(22, 20),
                Size = new Size(376, 48)
            });
            Controls.Add(CrearEtiqueta("Usuario", 24, 82));
            txtUsuario.Location = new Point(24, 105);
            txtUsuario.Size = new Size(372, 26);
            txtUsuario.MaxLength = 50;
            Controls.Add(txtUsuario);
            Controls.Add(CrearEtiqueta("Contraseña", 24, 145));
            txtClave.Location = new Point(24, 168);
            txtClave.Size = new Size(372, 26);
            txtClave.MaxLength = 128;
            Controls.Add(txtClave);

            lblEstado = new Label
            {
                ForeColor = Color.Firebrick,
                Location = new Point(24, 202),
                Size = new Size(372, 32)
            };
            Controls.Add(lblEstado);

            var autorizar = new Button
            {
                Text = "Autorizar modificacion",
                Location = new Point(246, 244),
                Size = new Size(150, 34),
                BackColor = Color.FromArgb(59, 91, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            autorizar.FlatAppearance.BorderSize = 0;
            autorizar.Click += Autorizar_Click;
            Controls.Add(autorizar);
            AcceptButton = autorizar;
        }

        internal static bool Solicitar(IWin32Window propietario, string accion)
        {
            using (var dialogo = new AutorizacionSuperusuario(accion))
                return dialogo.ShowDialog(propietario) == DialogResult.OK;
        }

        internal static bool SolicitarAlta(IWin32Window propietario, string elemento)
        {
            return SeguridadAdmin.UsuarioActualEsAdministrador ||
                   Solicitar(propietario, "añadir " + elemento);
        }

        internal static bool BloquearAgente(IWin32Window propietario, string accion)
        {
            if (SeguridadAdmin.UsuarioActualEsAdministrador) return false;

            MessageBox.Show(propietario,
                "La cuenta Solo agente solo puede añadir registros con autorización de superusuario; no puede " + accion + ".",
                "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return true;
        }

        private void Autorizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!SeguridadAdmin.ValidarSuperusuario(txtUsuario.Text, txtClave.Text))
                {
                    lblEstado.Text = "Credenciales de superusuario no válidas.";
                    txtClave.Clear();
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception)
            {
                lblEstado.Text = "No se pudo validar la autorización.";
                txtClave.Clear();
            }
        }

        private static Label CrearEtiqueta(string texto, int x, int y)
        {
            return new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(x, y),
                Size = new Size(372, 20)
            };
        }
    }
}