using System.Data.SqlClient;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace Portal_Alebrije
{
    public static class Conexion
    {
        private const string Cadena = @"Server=(localdb)\MSSQLLocalDB;Database=PortalDB;Integrated Security=true";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(Cadena);
        }



        public static void ProbarConexion()
        {
            using (SqlConnection conexion = ObtenerConexion())
            {
                try
                {
                    conexion.Open();
                    MessageBox.Show("Conexión exitosa a la base de datos.");
                }
                catch (SqlException)
                {
                    MessageBox.Show("No se pudo conectar con la base de datos.");
                }
            }

        }
    }

internal static class SeguridadAdmin
{
    private const int Iteraciones = 200000;
    private const int LongitudHash = 32;
    private const int MaxIntentos = 5;
    private static readonly byte[] SalDummy = new byte[16];

    internal static string UsuarioActual { get; private set; }

    internal static void PrepararAlmacen()
    {
        const string sql = @"
IF OBJECT_ID(N'dbo.PortalAdminUsers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PortalAdminUsers
    (
        UserId int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserName nvarchar(50) NOT NULL UNIQUE,
        PasswordSalt varbinary(16) NOT NULL,
        PasswordHash varbinary(32) NOT NULL,
        IsAdmin bit NOT NULL CONSTRAINT DF_PortalAdminUsers_IsAdmin DEFAULT (1),
        IsSuperUser bit NOT NULL,
        IsEnabled bit NOT NULL CONSTRAINT DF_PortalAdminUsers_IsEnabled DEFAULT (1),
        FailedAttempts int NOT NULL CONSTRAINT DF_PortalAdminUsers_FailedAttempts DEFAULT (0),
        LockoutUntilUtc datetime2 NULL,
        CreatedUtc datetime2 NOT NULL CONSTRAINT DF_PortalAdminUsers_CreatedUtc DEFAULT (SYSUTCDATETIME())
    );
END";

        using (SqlConnection conexion = Conexion.ObtenerConexion())
        using (SqlCommand comando = new SqlCommand(sql, conexion))
        {
            conexion.Open();
            comando.ExecuteNonQuery();
        }

        const string migracion = @"
IF COL_LENGTH(N'dbo.PortalAdminUsers', N'IsAdmin') IS NULL
    ALTER TABLE dbo.PortalAdminUsers
    ADD IsAdmin bit NOT NULL CONSTRAINT DF_PortalAdminUsers_IsAdmin DEFAULT (1)";

        using (SqlConnection conexion = Conexion.ObtenerConexion())
        using (SqlCommand comando = new SqlCommand(migracion, conexion))
        {
            conexion.Open();
            comando.ExecuteNonQuery();
        }
    }

    internal static int ContarCuentas()
    {
        using (SqlConnection conexion = Conexion.ObtenerConexion())
        using (SqlCommand comando = new SqlCommand("SELECT COUNT(*) FROM dbo.PortalAdminUsers", conexion))
        {
            conexion.Open();
            return Convert.ToInt32(comando.ExecuteScalar());
        }
    }

    internal static bool CrearPrimerSuperusuario(string usuario, string clave)
    {
        ValidarCuenta(usuario, clave);
        byte[] sal;
        byte[] hash;
        CrearHash(clave, out sal, out hash);

        using (SqlConnection conexion = Conexion.ObtenerConexion())
        {
            conexion.Open();
            using (SqlTransaction transaccion = conexion.BeginTransaction(IsolationLevel.Serializable))
            {
                using (SqlCommand contar = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.PortalAdminUsers WITH (UPDLOCK, HOLDLOCK)", conexion, transaccion))
                {
                    if (Convert.ToInt32(contar.ExecuteScalar()) != 0)
                    {
                        transaccion.Rollback();
                        return false;
                    }
                }

                InsertarCuenta(conexion, transaccion, usuario, sal, hash, true, true);
                transaccion.Commit();
            }
        }

        UsuarioActual = NormalizarUsuario(usuario);
        UsuarioActualEsAdministrador = true;
        UsuarioActualEsSuperusuario = true;
        return true;
    }

    internal static void CrearAdministrador(string usuario, string clave, bool administrador, bool superusuario)
    {
        ValidarCuenta(usuario, clave);
        if (superusuario && !administrador)
            throw new ArgumentException("Un superusuario también debe ser administrador.");

        byte[] sal;
        byte[] hash;
        CrearHash(clave, out sal, out hash);

        using (SqlConnection conexion = Conexion.ObtenerConexion())
        {
            conexion.Open();
            InsertarCuenta(conexion, null, usuario, sal, hash, administrador, superusuario);
        }
    }

    internal static DataTable ListarCuentas()
    {
        var cuentas = new DataTable();
        using (SqlConnection conexion = Conexion.ObtenerConexion())
        using (var adaptador = new SqlDataAdapter(
            @"SELECT UserId, UserName, IsAdmin, IsSuperUser,
                     CASE WHEN IsSuperUser = 1 THEN N'Superusuario'
                          WHEN IsAdmin = 1 THEN N'Administrador'
                          ELSE N'Solo agente' END AS Derechos,
                     IsEnabled, CreatedUtc
              FROM dbo.PortalAdminUsers ORDER BY UserName", conexion))
        {
            adaptador.Fill(cuentas);
        }
        return cuentas;
    }

    internal static bool CambiarClave(int userId, string nuevaClave)
    {
        if (nuevaClave == null || nuevaClave.Length < 12 || nuevaClave.Length > 128)
            throw new ArgumentException("La contraseña debe tener entre 12 y 128 caracteres.");

        byte[] sal;
        byte[] hash;
        CrearHash(nuevaClave, out sal, out hash);

        const string sql = @"
UPDATE dbo.PortalAdminUsers
SET PasswordSalt = @Salt, PasswordHash = @Hash,
    FailedAttempts = 0, LockoutUntilUtc = NULL
WHERE UserId = @Id";

        using (SqlConnection conexion = Conexion.ObtenerConexion())
        using (SqlCommand comando = new SqlCommand(sql, conexion))
        {
            comando.Parameters.Add("@Salt", SqlDbType.VarBinary, 16).Value = sal;
            comando.Parameters.Add("@Hash", SqlDbType.VarBinary, LongitudHash).Value = hash;
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = userId;
            conexion.Open();
            return comando.ExecuteNonQuery() == 1;
        }
    }

    internal static bool CambiarDerechos(int userId, bool administrador, bool superusuario, bool habilitado)
    {
        if (superusuario && !administrador)
            throw new ArgumentException("Un superusuario también debe ser administrador.");

        using (SqlConnection conexion = Conexion.ObtenerConexion())
        {
            conexion.Open();
            using (SqlTransaction transaccion = conexion.BeginTransaction(IsolationLevel.Serializable))
            {
                bool administradorActual;
                bool superusuarioActual;
                bool habilitadoActual;
                using (SqlCommand consultar = new SqlCommand(
                    @"SELECT IsAdmin, IsSuperUser, IsEnabled
                      FROM dbo.PortalAdminUsers WITH (UPDLOCK, HOLDLOCK)
                      WHERE UserId = @Id", conexion, transaccion))
                {
                    consultar.Parameters.Add("@Id", SqlDbType.Int).Value = userId;
                    using (SqlDataReader lector = consultar.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            transaccion.Rollback();
                            return false;
                        }
                        administradorActual = lector.GetBoolean(0);
                        superusuarioActual = lector.GetBoolean(1);
                        habilitadoActual = lector.GetBoolean(2);
                    }
                }

                if (administradorActual && habilitadoActual && (!administrador || !habilitado))
                {
                    using (SqlCommand contar = new SqlCommand(
                        @"SELECT COUNT(*) FROM dbo.PortalAdminUsers WITH (UPDLOCK, HOLDLOCK)
                          WHERE IsAdmin = 1 AND IsEnabled = 1", conexion, transaccion))
                    {
                        if (Convert.ToInt32(contar.ExecuteScalar()) <= 1)
                            throw new InvalidOperationException(
                                "No se pueden retirar los derechos del último administrador activo.");
                    }
                }

                if (superusuarioActual && habilitadoActual && (!superusuario || !habilitado))
                {
                    using (SqlCommand contar = new SqlCommand(
                        @"SELECT COUNT(*) FROM dbo.PortalAdminUsers WITH (UPDLOCK, HOLDLOCK)
                          WHERE IsSuperUser = 1 AND IsEnabled = 1", conexion, transaccion))
                    {
                        if (Convert.ToInt32(contar.ExecuteScalar()) <= 1)
                            throw new InvalidOperationException(
                                "No se pueden retirar los derechos del último superusuario activo.");
                    }
                }

                using (SqlCommand actualizar = new SqlCommand(
                    @"UPDATE dbo.PortalAdminUsers
                      SET IsAdmin = @Admin, IsSuperUser = @SuperUser, IsEnabled = @Enabled
                      WHERE UserId = @Id", conexion, transaccion))
                {
                    actualizar.Parameters.Add("@Admin", SqlDbType.Bit).Value = administrador;
                    actualizar.Parameters.Add("@SuperUser", SqlDbType.Bit).Value = superusuario;
                    actualizar.Parameters.Add("@Enabled", SqlDbType.Bit).Value = habilitado;
                    actualizar.Parameters.Add("@Id", SqlDbType.Int).Value = userId;
                    bool actualizado = actualizar.ExecuteNonQuery() == 1;
                    transaccion.Commit();
                    return actualizado;
                }
            }
        }
    }

    internal static bool EliminarCuenta(int userId)
    {
        using (SqlConnection conexion = Conexion.ObtenerConexion())
        {
            conexion.Open();
            using (SqlTransaction transaccion = conexion.BeginTransaction(IsolationLevel.Serializable))
            {
                bool esSuperusuario;
                using (SqlCommand consultar = new SqlCommand(
                    "SELECT IsSuperUser FROM dbo.PortalAdminUsers WITH (UPDLOCK, HOLDLOCK) WHERE UserId = @Id",
                    conexion, transaccion))
                {
                    consultar.Parameters.Add("@Id", SqlDbType.Int).Value = userId;
                    object resultado = consultar.ExecuteScalar();
                    if (resultado == null || resultado == DBNull.Value)
                    {
                        transaccion.Rollback();
                        return false;
                    }
                    esSuperusuario = Convert.ToBoolean(resultado);
                }

                if (esSuperusuario)
                {
                    using (SqlCommand contar = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.PortalAdminUsers WITH (UPDLOCK, HOLDLOCK) WHERE IsSuperUser = 1 AND IsEnabled = 1",
                        conexion, transaccion))
                    {
                        if (Convert.ToInt32(contar.ExecuteScalar()) <= 1)
                            throw new InvalidOperationException("No se puede eliminar el último superusuario activo.");
                    }
                }

                using (SqlCommand eliminar = new SqlCommand(
                    "DELETE FROM dbo.PortalAdminUsers WHERE UserId = @Id", conexion, transaccion))
                {
                    eliminar.Parameters.Add("@Id", SqlDbType.Int).Value = userId;
                    bool eliminado = eliminar.ExecuteNonQuery() == 1;
                    transaccion.Commit();
                    return eliminado;
                }
            }
        }
    }

    internal static bool IniciarSesion(string usuario, string clave)
    {
        bool esAdministrador;
        bool esSuperusuario;
        if (!ValidarCredenciales(usuario, clave, false, out esAdministrador, out esSuperusuario))
            return false;

        UsuarioActual = NormalizarUsuario(usuario);
        UsuarioActualEsAdministrador = esAdministrador;
        UsuarioActualEsSuperusuario = esSuperusuario;
        return true;
    }

    internal static bool UsuarioActualEsAdministrador { get; private set; }
    internal static bool UsuarioActualEsSuperusuario { get; private set; }

    internal static bool ValidarSuperusuario(string usuario, string clave)
    {
        bool esAdministrador;
        bool esSuperusuario;
        return ValidarCredenciales(usuario, clave, true, out esAdministrador, out esSuperusuario);
    }

    private static bool ValidarCredenciales(string usuario, string clave, bool exigirSuperusuario,
        out bool esAdministrador, out bool esSuperusuario)
    {
        esAdministrador = false;
        esSuperusuario = false;
        if (string.IsNullOrWhiteSpace(usuario) || clave == null)
            return false;

        int id = 0;
        byte[] sal = null;
        byte[] hashGuardado = null;
        bool habilitado = false;
        DateTime? bloqueadoHasta = null;

        using (SqlConnection conexion = Conexion.ObtenerConexion())
        using (SqlCommand comando = new SqlCommand(
            @"SELECT UserId, PasswordSalt, PasswordHash, IsAdmin, IsSuperUser, IsEnabled, LockoutUntilUtc
              FROM dbo.PortalAdminUsers WHERE UserName = @UserName", conexion))
        {
            comando.Parameters.Add("@UserName", SqlDbType.NVarChar, 50).Value = NormalizarUsuario(usuario);
            conexion.Open();
            using (SqlDataReader lector = comando.ExecuteReader())
            {
                if (lector.Read())
                {
                    id = lector.GetInt32(0);
                    sal = (byte[])lector[1];
                    hashGuardado = (byte[])lector[2];
                    esAdministrador = lector.GetBoolean(3);
                    esSuperusuario = lector.GetBoolean(4);
                    habilitado = lector.GetBoolean(5);
                    if (!lector.IsDBNull(6))
                        bloqueadoHasta = lector.GetDateTime(6);
                }
            }

            if (id == 0)
            {
                DerivarHash(clave, SalDummy);
                return false;
            }

            byte[] hashPropuesto = DerivarHash(clave, sal);
            bool claveCorrecta = CompararConstante(hashGuardado, hashPropuesto);
            if (!habilitado || (bloqueadoHasta.HasValue && bloqueadoHasta.Value > DateTime.UtcNow))
                return false;

            if (!claveCorrecta)
            {
                RegistrarIntentoFallido(conexion, id);
                return false;
            }

            if (exigirSuperusuario && !esSuperusuario)
                return false;

            if (esSuperusuario && !esAdministrador)
                return false;

            using (SqlCommand restablecer = new SqlCommand(
                "UPDATE dbo.PortalAdminUsers SET FailedAttempts = 0, LockoutUntilUtc = NULL WHERE UserId = @Id", conexion))
            {
                restablecer.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                restablecer.ExecuteNonQuery();
            }
        }

        return true;
    }

    private static void RegistrarIntentoFallido(SqlConnection conexion, int id)
    {
        const string sql = @"
UPDATE dbo.PortalAdminUsers
SET FailedAttempts = CASE WHEN FailedAttempts >= @MaxPrevios THEN 0 ELSE FailedAttempts + 1 END,
    LockoutUntilUtc = CASE WHEN FailedAttempts >= @MaxPrevios
                           THEN DATEADD(MINUTE, 15, SYSUTCDATETIME())
                           ELSE LockoutUntilUtc END
WHERE UserId = @Id";

        using (SqlCommand comando = new SqlCommand(sql, conexion))
        {
            comando.Parameters.Add("@MaxPrevios", SqlDbType.Int).Value = MaxIntentos - 1;
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            comando.ExecuteNonQuery();
        }
    }

    private static void InsertarCuenta(SqlConnection conexion, SqlTransaction transaccion,
        string usuario, byte[] sal, byte[] hash, bool administrador, bool superusuario)
    {
        const string sql = @"
INSERT INTO dbo.PortalAdminUsers (UserName, PasswordSalt, PasswordHash, IsAdmin, IsSuperUser)
VALUES (@UserName, @Salt, @Hash, @IsAdmin, @IsSuperUser)";

        using (SqlCommand comando = new SqlCommand(sql, conexion, transaccion))
        {
            comando.Parameters.Add("@UserName", SqlDbType.NVarChar, 50).Value = NormalizarUsuario(usuario);
            comando.Parameters.Add("@Salt", SqlDbType.VarBinary, 16).Value = sal;
            comando.Parameters.Add("@Hash", SqlDbType.VarBinary, LongitudHash).Value = hash;
            comando.Parameters.Add("@IsAdmin", SqlDbType.Bit).Value = administrador;
            comando.Parameters.Add("@IsSuperUser", SqlDbType.Bit).Value = superusuario;
            comando.ExecuteNonQuery();
        }
    }

    private static void ValidarCuenta(string usuario, string clave)
    {
        if (string.IsNullOrWhiteSpace(usuario) || usuario.Trim().Length > 50)
            throw new ArgumentException("El nombre de usuario debe tener entre 1 y 50 caracteres.");
        if (clave == null || clave.Length < 12 || clave.Length > 128)
            throw new ArgumentException("La contraseña debe tener entre 12 y 128 caracteres.");
    }

    private static string NormalizarUsuario(string usuario)
    {
        return usuario.Trim().ToUpperInvariant();
    }

    private static void CrearHash(string clave, out byte[] sal, out byte[] hash)
    {
        sal = new byte[16];
        using (RandomNumberGenerator generador = RandomNumberGenerator.Create())
            generador.GetBytes(sal);
        hash = DerivarHash(clave, sal);
    }

    private static byte[] DerivarHash(string clave, byte[] sal)
    {
        using (var derivador = new Rfc2898DeriveBytes(
            clave, sal, Iteraciones, HashAlgorithmName.SHA256))
            return derivador.GetBytes(LongitudHash);
    }

    private static bool CompararConstante(byte[] esperado, byte[] recibido)
    {
        if (esperado == null || recibido == null || esperado.Length != recibido.Length)
            return false;

        int diferencia = 0;
        for (int i = 0; i < esperado.Length; i++)
            diferencia |= esperado[i] ^ recibido[i];
        return diferencia == 0;
    }
}
}