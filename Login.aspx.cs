using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Web.UI;

namespace LibroTrueque
{
    public partial class Login : Page
    {
        protected void btnEntrar_Click(object sender, EventArgs e)
        {
            string correo = txtCorreo.Text.Trim();
            string contrasena = txtContrasena.Text;

            lblMensaje.CssClass = "text-danger";

            if (correo.Length == 0 || correo.Length > 254 ||
                string.IsNullOrWhiteSpace(contrasena) || contrasena.Length > 128)
            {
                lblMensaje.Text = "Escribe tu correo y tu contraseña.";
                return;
            }

            string cadena = ConfigurationManager
                .ConnectionStrings["LibroTruequeDB"].ConnectionString;

            const string sql = @"
                SELECT Id, ContrasenaHash
                FROM Usuarios
                WHERE Correo = @Correo";

            int usuarioId;
            string hashGuardado;

            try
            {
                using (var conexion = new SqlConnection(cadena))
                using (var comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.Add("@Correo", SqlDbType.NVarChar, 254).Value = correo;
                    conexion.Open();

                    using (var lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            lblMensaje.Text = "Correo o contraseña incorrectos.";
                            return;
                        }

                        usuarioId = lector.GetInt32(0);
                        hashGuardado = lector.GetString(1);
                    }
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al iniciar sesión: {0}", ex);
                lblMensaje.Text = "No se pudo iniciar sesión. Inténtalo de nuevo.";
                return;
            }

            if (!VerificarContrasena(contrasena, hashGuardado))
            {
                lblMensaje.Text = "Correo o contraseña incorrectos.";
                return;
            }

            Session["UsuarioId"] = usuarioId;
            txtContrasena.Text = "";
            lblMensaje.CssClass = "text-success";
            lblMensaje.Text = "Sesión iniciada correctamente.";
        }

        private static bool VerificarContrasena(string contrasena, string hashGuardado)
        {
            string[] partes = hashGuardado.Split(':');

            // Registro guarda el hash como iteraciones:sal:hash.
            if (partes.Length != 3 || partes[0] != "600000")
            {
                return false;
            }

            byte[] sal;
            byte[] hashEsperado;

            try
            {
                sal = Convert.FromBase64String(partes[1]);
                hashEsperado = Convert.FromBase64String(partes[2]);
            }
            catch (FormatException)
            {
                return false;
            }

            if (sal.Length != 16 || hashEsperado.Length != 32)
            {
                return false;
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                contrasena, sal, 600000, HashAlgorithmName.SHA256))
            {
                byte[] hashIngresado = pbkdf2.GetBytes(32);
                int diferencia = 0;

                for (int i = 0; i < hashEsperado.Length; i++)
                {
                    diferencia |= hashEsperado[i] ^ hashIngresado[i];
                }

                return diferencia == 0;
            }
        }
    }
}