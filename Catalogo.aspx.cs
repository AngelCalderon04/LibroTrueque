using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace LibroTrueque
{
    public partial class Catalogo : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarCatalogo();
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarCatalogo();
        }

        private void CargarCatalogo()
        {
            int usuarioId = (int)Session["UsuarioId"];
            string titulo = txtTitulo.Text.Trim();
            string grado = txtGrado.Text.Trim();

            lblMensaje.Text = "";

            if (titulo.Length > 150 || grado.Length > 30)
            {
                lblMensaje.Text = "El título admite hasta 150 caracteres y el grado hasta 30.";
                return;
            }

            string cadena = ConfigurationManager
                .ConnectionStrings["LibroTruequeDB"].ConnectionString;

            const string sql = @"
                SELECT Id, Titulo, Materia, Grado, Editorial, EstadoFisico
                FROM Libros
                WHERE Disponible = 1
                  AND UsuarioId <> @UsuarioId
                  AND (@Titulo = N'' OR CHARINDEX(@Titulo, Titulo) > 0)
                  AND (@Grado = N'' OR CHARINDEX(@Grado, Grado) > 0)
                ORDER BY Titulo, Id";

            try
            {
                using (var conexion = new SqlConnection(cadena))
                using (var comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                    comando.Parameters.Add("@Titulo", SqlDbType.NVarChar, 150).Value = titulo;
                    comando.Parameters.Add("@Grado", SqlDbType.NVarChar, 30).Value = grado;

                    conexion.Open();

                    using (var lector = comando.ExecuteReader())
                    {
                        gvCatalogo.DataSource = lector;
                        gvCatalogo.DataBind();
                    }
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al cargar el catálogo: {0}", ex);
                lblMensaje.Text = "No se pudo cargar el catálogo. Inténtalo de nuevo.";
            }
        }
    }
}