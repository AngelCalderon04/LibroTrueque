using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LibroTrueque
{
    public partial class LibrosNecesitados : Page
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

            string mensaje = Session["MensajeLibrosNecesitados"] as string;
            if (mensaje != null)
            {
                Session.Remove("MensajeLibrosNecesitados");
                lblMensaje.CssClass = "text-success";
                lblMensaje.Text = mensaje;
            }

            CargarLista((int)Session["UsuarioId"]);
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            int usuarioId = (int)Session["UsuarioId"];
            string titulo = txtTitulo.Text.Trim();
            string materia = txtMateria.Text.Trim();
            string grado = txtGrado.Text.Trim();

            if (titulo.Length == 0 || titulo.Length > 150 ||
                materia.Length == 0 || materia.Length > 80 ||
                grado.Length == 0 || grado.Length > 30)
            {
                MostrarError("Completa el título, la materia y el grado.");
                return;
            }

            const string sql = @"
                INSERT INTO LibrosNecesitados (UsuarioId, Titulo, Materia, Grado)
                VALUES (@UsuarioId, @Titulo, @Materia, @Grado)";

            try
            {
                using (var conexion = new SqlConnection(CadenaConexion))
                using (var comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                    comando.Parameters.Add("@Titulo", SqlDbType.NVarChar, 150).Value = titulo;
                    comando.Parameters.Add("@Materia", SqlDbType.NVarChar, 80).Value = materia;
                    comando.Parameters.Add("@Grado", SqlDbType.NVarChar, 30).Value = grado;

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al agregar libro necesitado: {0}", ex);
                MostrarError("No se pudo agregar el libro. Inténtalo de nuevo.");
                return;
            }

            Session["MensajeLibrosNecesitados"] = "Libro agregado a tu lista.";
            Response.Redirect("~/LibrosNecesitados.aspx");
        }

        protected void gvNecesitados_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int libroId;
            if (e.CommandName != "EliminarNecesitado" ||
                !int.TryParse(Convert.ToString(e.CommandArgument), out libroId))
            {
                return;
            }

            int usuarioId = (int)Session["UsuarioId"];

            const string sql = @"
                DELETE FROM LibrosNecesitados
                WHERE Id = @Id AND UsuarioId = @UsuarioId";

            int filasEliminadas;

            try
            {
                using (var conexion = new SqlConnection(CadenaConexion))
                using (var comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.Add("@Id", SqlDbType.Int).Value = libroId;
                    comando.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;

                    conexion.Open();
                    filasEliminadas = comando.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al quitar libro necesitado: {0}", ex);
                MostrarError("No se pudo quitar el libro. Inténtalo de nuevo.");
                return;
            }

            if (filasEliminadas == 0)
            {
                MostrarError("Ese libro ya no está en tu lista.");
                CargarLista(usuarioId);
                return;
            }

            Session["MensajeLibrosNecesitados"] = "Libro quitado de tu lista.";
            Response.Redirect("~/LibrosNecesitados.aspx");
        }

        private void CargarLista(int usuarioId)
        {
            const string sql = @"
                SELECT Id, Titulo, Materia, Grado
                FROM LibrosNecesitados
                WHERE UsuarioId = @UsuarioId
                ORDER BY Id DESC";

            try
            {
                using (var conexion = new SqlConnection(CadenaConexion))
                using (var comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                    conexion.Open();

                    using (var lector = comando.ExecuteReader())
                    {
                        gvNecesitados.DataSource = lector;
                        gvNecesitados.DataBind();
                    }
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al cargar libros necesitados: {0}", ex);
                MostrarError("No se pudo cargar tu lista.");
            }
        }

        private void MostrarError(string mensaje)
        {
            lblMensaje.CssClass = "text-danger";
            lblMensaje.Text = mensaje;
        }
    }
}