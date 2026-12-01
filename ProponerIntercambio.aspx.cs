using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LibroTrueque
{
    public partial class ProponerIntercambio : Page
    {
        private string CadenaConexion
        {
            get
            {
                return ConfigurationManager
                    .ConnectionStrings["LibroTruequeDB"].ConnectionString;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (IsPostBack)
            {
                return;
            }

            int libroSolicitadoId;
            if (!int.TryParse(Request.QueryString["libro"], out libroSolicitadoId) ||
                libroSolicitadoId <= 0)
            {
                lblMensaje.Text = "Elige un libro desde el catálogo.";
                return;
            }

            CargarFormulario(libroSolicitadoId, (int)Session["UsuarioId"]);
        }

        private void CargarFormulario(int libroSolicitadoId, int usuarioId)
        {
            const string consultarSolicitado = @"
                SELECT Titulo
                FROM Libros
                WHERE Id = @LibroId
                  AND Disponible = 1
                  AND UsuarioId <> @UsuarioId";

            const string consultarPropios = @"
                SELECT Id, Titulo + N' — ' + Grado AS Descripcion
                FROM Libros
                WHERE UsuarioId = @UsuarioId AND Disponible = 1
                ORDER BY Titulo, Id";

            try
            {
                using (var conexion = new SqlConnection(CadenaConexion))
                {
                    conexion.Open();

                    using (var comando = new SqlCommand(consultarSolicitado, conexion))
                    {
                        comando.Parameters.Add("@LibroId", SqlDbType.Int).Value =
                            libroSolicitadoId;
                        comando.Parameters.Add("@UsuarioId", SqlDbType.Int).Value =
                            usuarioId;

                        string titulo = comando.ExecuteScalar() as string;
                        if (titulo == null)
                        {
                            lblMensaje.Text = "Ese libro no está disponible para solicitar.";
                            return;
                        }

                        litTitulo.Text = titulo;
                    }

                    using (var comando = new SqlCommand(consultarPropios, conexion))
                    {
                        comando.Parameters.Add("@UsuarioId", SqlDbType.Int).Value =
                            usuarioId;

                        using (var lector = comando.ExecuteReader())
                        {
                            ddlLibroOfrecido.DataSource = lector;
                            ddlLibroOfrecido.DataTextField = "Descripcion";
                            ddlLibroOfrecido.DataValueField = "Id";
                            ddlLibroOfrecido.DataBind();
                        }
                    }

                    bool tieneLibros = ddlLibroOfrecido.Items.Count > 0;
                    ddlLibroOfrecido.Items.Insert(0, new ListItem("Selecciona un libro", ""));
                    pnlLibro.Visible = true;
                    ddlLibroOfrecido.Enabled = tieneLibros;
                    btnEnviar.Enabled = tieneLibros;

                    if (!tieneLibros)
                    {
                        lblMensaje.Text = "Agrega un libro en Mis libros para poder ofrecerlo.";
                    }
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al cargar la propuesta: {0}", ex);
                lblMensaje.Text = "No se pudo cargar la propuesta. Inténtalo de nuevo.";
            }
        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            lblMensaje.CssClass = "text-danger";

            int solicitadoId;
            int ofrecidoId;
            if (!int.TryParse(Request.QueryString["libro"], out solicitadoId) ||
                !int.TryParse(ddlLibroOfrecido.SelectedValue, out ofrecidoId) ||
                solicitadoId <= 0 || ofrecidoId <= 0)
            {
                lblMensaje.Text = "Selecciona el libro que quieres ofrecer.";
                return;
            }

            int usuarioId = (int)Session["UsuarioId"];

            const string sql = @"
                INSERT INTO Intercambios
                    (LibroSolicitadoId, LibroOfrecidoId, SolicitanteId, Estado)
                SELECT solicitado.Id, ofrecido.Id, @UsuarioId, N'Pendiente'
                FROM Libros AS solicitado
                CROSS JOIN Libros AS ofrecido
                WHERE solicitado.Id = @SolicitadoId
                  AND solicitado.Disponible = 1
                  AND solicitado.UsuarioId <> @UsuarioId
                  AND ofrecido.Id = @OfrecidoId
                  AND ofrecido.Disponible = 1
                  AND ofrecido.UsuarioId = @UsuarioId
                  AND NOT EXISTS (
                      SELECT 1
                      FROM Intercambios WITH (UPDLOCK, HOLDLOCK)
                      WHERE LibroSolicitadoId = @SolicitadoId
                        AND LibroOfrecidoId = @OfrecidoId
                        AND SolicitanteId = @UsuarioId
                        AND Estado = N'Pendiente'
                  )";

            try
            {
                using (var conexion = new SqlConnection(CadenaConexion))
                using (var comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.Add("@SolicitadoId", SqlDbType.Int).Value = solicitadoId;
                    comando.Parameters.Add("@OfrecidoId", SqlDbType.Int).Value = ofrecidoId;
                    comando.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                    conexion.Open();

                    if (comando.ExecuteNonQuery() == 0)
                    {
                        lblMensaje.Text = "Revisa que ambos libros sigan disponibles "
                            + "y que no hayas enviado ya esta propuesta.";
                        return;
                    }
                }

                ddlLibroOfrecido.Enabled = false;
                btnEnviar.Enabled = false;
                lblMensaje.CssClass = "text-success";
                lblMensaje.Text = "Propuesta enviada. Quedó pendiente de respuesta.";
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al enviar la propuesta: {0}", ex);
                lblMensaje.Text = "No se pudo enviar la propuesta. Inténtalo de nuevo.";
            }
        }
    }
}