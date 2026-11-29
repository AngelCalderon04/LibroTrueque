using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace LibroTrueque
{
    public partial class Registro : Page
    {
        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string correo = txtCorreo.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string contrasena = txtContrasena.Text;

            lblMensaje.CssClass = "text-danger";

            if (nombre.Length == 0 || nombre.Length > 100)
            {
                lblMensaje.Text = "Escribe un nombre de hasta 100 caracteres.";
                return;
            }

            if (!CorreoValido(correo))
            {
                lblMensaje.Text = "Escribe un correo electrónico válido.";
                return;
            }

            int digitos = Regex.Matches(telefono, "[0-9]").Count;
            if (telefono.Length > 25 || digitos < 7 || digitos > 15 ||
                !Regex.IsMatch(telefono, @"^\+?[0-9 ()-]+$"))
            {
                lblMensaje.Text = "Escribe un teléfono válido.";
                return;
            }

            if (string.IsNullOrWhiteSpace(contrasena) ||
                contrasena.Length < 8 || contrasena.Length > 128)
            {
                lblMensaje.Text = "Escribe una contraseña de 8 a 128 caracteres.";
                return;
            }

            string cadena = ConfigurationManager
                .ConnectionStrings["LibroTruequeDB"].ConnectionString;

            const string sql = @"
                INSERT INTO Usuarios (Nombre, Correo, Telefono, ContrasenaHash)
                VALUES (@Nombre, @Correo, @Telefono, @ContrasenaHash)";

            try
            {
                using (var conexion = new SqlConnection(cadena))
                using (var comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = nombre;
                    comando.Parameters.Add("@Correo", SqlDbType.NVarChar, 254).Value = correo;
                    comando.Parameters.Add("@Telefono", SqlDbType.NVarChar, 25).Value = telefono;
                    comando.Parameters.Add("@ContrasenaHash", SqlDbType.NVarChar, 255).Value =
                        GenerarHash(contrasena);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }

                lblMensaje.CssClass = "text-success";
                lblMensaje.Text = "Cuenta creada correctamente.";
                txtNombre.Text = "";
                txtCorreo.Text = "";
                txtTelefono.Text = "";
                txtContrasena.Text = "";
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                lblMensaje.Text = "Ya existe una cuenta con ese correo.";
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al registrar usuario: {0}", ex);
                lblMensaje.Text = "No se pudo guardar la cuenta. Inténtalo de nuevo.";
            }
        }

        private static bool CorreoValido(string correo)
        {
            if (correo.Length == 0 || correo.Length > 254)
            {
                return false;
            }

            try
            {
                return new MailAddress(correo).Address == correo;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static string GenerarHash(string contrasena)
        {
            const int iteraciones = 600000;
            byte[] sal = new byte[16];

            using (var generador = RandomNumberGenerator.Create())
            {
                generador.GetBytes(sal);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                contrasena, sal, iteraciones, HashAlgorithmName.SHA256))
            {
                return iteraciones + ":" + Convert.ToBase64String(sal) + ":" +
                    Convert.ToBase64String(pbkdf2.GetBytes(32));
            }
        }
    }
}