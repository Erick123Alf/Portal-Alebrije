using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient; // NUEVO
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Portal_Alebrije
{
    public partial class Agentes : Form
    {
        public Agentes()
        {
            InitializeComponent();

            // NUEVO
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
            cmbEstatus.Items.Clear();
            cmbEstatus.Items.AddRange(new object[] { "Activo", "Inactivo" });
            cmbEstatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstatus.SelectedIndex = 0;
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

            // Definir los colores del degradado (Azul -> Blanco)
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

        // NUEVO: palomita verde
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Ejecutar(@"INSERT INTO Agentes (IdAgente, Nombres, Apellidos, Telefono, Estatus)
                       VALUES (@Id, @Nombres, @Apellidos, @Telefono, @Estatus)",
                     true, "Agente guardado.");
        }

        // NUEVO: disquete
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Ejecutar(@"UPDATE Agentes SET Nombres = @Nombres, Apellidos = @Apellidos,
                       Telefono = @Telefono, Estatus = @Estatus WHERE IdAgente = @Id",
                     true, "Agente actualizado.");
        }

        // NUEVO: eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Seguro que quieres eliminar este agente?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            Ejecutar("DELETE FROM Agentes WHERE IdAgente = @Id", false, "Agente eliminado.");
        }

        // NUEVO
        private void Ejecutar(string sql, bool validarTodo, string mensaje)
        {
            if (!int.TryParse(txtIdAgente.Text, out int id))
            {
                MessageBox.Show("El ID de agente debe ser un número.");
                return;
            }

            if (validarTodo &&
                (string.IsNullOrWhiteSpace(txtNombres.Text) ||
                 string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                 string.IsNullOrWhiteSpace(txtTelefono.Text)))
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            try
            {
                int filas;
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand(sql, conexion))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@Nombres", SqlDbType.NVarChar, 80).Value = txtNombres.Text.Trim();
                    cmd.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 80).Value = txtApellidos.Text.Trim();
                    cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 20).Value = txtTelefono.Text.Trim();
                    cmd.Parameters.Add("@Estatus", SqlDbType.NVarChar, 10).Value = cmbEstatus.Text;

                    conexion.Open();
                    filas = cmd.ExecuteNonQuery();
                }

                if (filas == 0)
                {
                    MessageBox.Show("No existe un agente con ese ID.");
                    return;
                }

                MessageBox.Show(mensaje);
                LimpiarCampos();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("Ya existe un agente con ese ID.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error en la base de datos: " + ex.Message);
            }
        }

        // NUEVO
        private void LimpiarCampos()
        {
            txtNombres.Clear();
            txtApellidos.Clear();
            txtIdAgente.Clear();
            txtTelefono.Clear();
            cmbEstatus.SelectedIndex = 0;
            txtNombres.Focus();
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
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}