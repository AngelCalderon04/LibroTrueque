using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LibroTrueque
{
    public partial class MisLibros : Page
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

            int usuarioId = (int)Session["UsuarioId"];

            switch (Request.QueryString["resultado"])
            {
                case "guardado":
                    MostrarMensaje("Libro guardado correctamente.", true);
                    break;
                case "editado":
                    MostrarMensaje("Libro actualizado correctamente.", true);
                    break;
                case "eliminado":
                    MostrarMensaje("Libro eliminado correctamente.", true);
                    break;
            }

            try
            {
                CargarLibros(usuarioId);

                int libroId;
                if (int.TryParse(Request.QueryString["editar"], out libroId))
                {
                    CargarLibroParaEditar(libroId, usuarioId);
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al cargar Mis libros: {0}", ex);
                MostrarMensaje("No se pudieron cargar los libros.");
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            int usuarioId = (int)Session["UsuarioId"];
            string titulo = txtTitulo.Text.Trim();
            string materia = txtMateria.Text.Trim();
            string grado = txtGrado.Text.Trim();
            string editorial = txtEditorial.Text.Trim();
            string estado = ddlEstado.SelectedValue;

            if (titulo.Length == 0 || titulo.Length > 150 ||
                materia.Length == 0 || materia.Length > 80 ||
                grado.Length == 0 || grado.Length > 30 ||
                editorial.Length == 0 || editorial.Length > 100)
            {
                MostrarMensaje("Completa el título, la materia, el grado y la editorial.");
                return;
            }

            if (estado != "Nuevo" && estado != "Bueno" && estado != "Usado")
            {
                MostrarMensaje("Selecciona el estado físico del libro.");
                return;
            }

            // El ID se conserva en el formulario después de cargar un libro propio.
            int? libroId = ViewState["LibroId"] as int?;

            const string insertar = @"
                INSERT INTO Libros (UsuarioId, Titulo, Materia, Grado, Editorial, EstadoFisico)
                VALUES (@UsuarioId, @Titulo, @Materia, @Grado, @Editorial, @EstadoFisico)";

            const string actualizar = @"
                UPDATE Libros
                SET Titulo = @Titulo, Materia = @Materia, Grado = @Grado,
                    Editorial = @Editorial, EstadoFisico = @EstadoFisico
                WHERE Id = @Id AND UsuarioId = @UsuarioId AND Disponible = 1";

            try
            {
                using (var conexion = new SqlConnection(CadenaConexion))
                using (var comando = new SqlCommand(
                    libroId.HasValue ? actualizar : insertar, conexion))
                {
                    comando.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                    comando.Parameters.Add("@Titulo", SqlDbType.NVarChar, 150).Value = titulo;
                    comando.Parameters.Add("@Materia", SqlDbType.NVarChar, 80).Value = materia;
                    comando.Parameters.Add("@Grado", SqlDbType.NVarChar, 30).Value = grado;
                    comando.Parameters.Add("@Editorial", SqlDbType.NVarChar, 100).Value = editorial;
                    comando.Parameters.Add("@EstadoFisico", SqlDbType.NVarChar, 10).Value = estado;

                    if (libroId.HasValue)
                    {
                        comando.Parameters.Add("@Id", SqlDbType.Int).Value = libroId.Value;
                    }

                    conexion.Open();

                    if (comando.ExecuteNonQuery() == 0)
                    {
                        MostrarMensaje("Ese libro ya no está disponible para editar.");
                        return;
                    }
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al guardar el libro: {0}", ex);
                MostrarMensaje("No se pudo guardar el libro.");
                return;
            }

            string resultado = libroId.HasValue ? "editado" : "guardado";
            Response.Redirect("~/MisLibros.aspx?resultado=" + resultado);
        }

        protected void gvLibros_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int libroId;
            if (e.CommandName != "EliminarLibro" ||
                !int.TryParse(Convert.ToString(e.CommandArgument), out libroId))
            {
                return;
            }

            int usuarioId = (int)Session["UsuarioId"];
            const string sql = @"
                DELETE FROM Libros
                WHERE Id = @Id AND UsuarioId = @UsuarioId AND Disponible = 1";

            try
            {
                using (var conexion = new SqlConnection(CadenaConexion))
                using (var comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.Add("@Id", SqlDbType.Int).Value = libroId;
                    comando.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                    conexion.Open();

                    if (comando.ExecuteNonQuery() == 0)
                    {
                        MostrarMensaje("Ese libro ya no está disponible para eliminar.");
                        return;
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MostrarMensaje("Este libro está vinculado a un intercambio y se conserva en el historial.");
                return;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al eliminar el libro: {0}", ex);
                MostrarMensaje("No se pudo eliminar el libro.");
                return;
            }

            Response.Redirect("~/MisLibros.aspx?resultado=eliminado");
        }

        private void CargarLibroParaEditar(int libroId, int usuarioId)
        {
            const string sql = @"
                SELECT Titulo, Materia, Grado, Editorial, EstadoFisico
                FROM Libros
                WHERE Id = @Id AND UsuarioId = @UsuarioId AND Disponible = 1";

            using (var conexion = new SqlConnection(CadenaConexion))
            using (var comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = libroId;
                comando.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                conexion.Open();

                using (var lector = comando.ExecuteReader())
                {
                    if (!lector.Read())
                    {
                        MostrarMensaje("Ese libro no está disponible para editar.");
                        return;
                    }

                    txtTitulo.Text = lector.GetString(0);
                    txtMateria.Text = lector.GetString(1);
                    txtGrado.Text = lector.GetString(2);
                    txtEditorial.Text = lector.GetString(3);
                    ddlEstado.SelectedValue = lector.GetString(4);
                }
            }

            ViewState["LibroId"] = libroId;
            litModo.Text = "Editar libro";
            btnGuardar.Text = "Guardar cambios";
            lnkCancelar.Visible = true;
        }

        private void CargarLibros(int usuarioId)
        {
            const string sql = @"
                SELECT Id, Titulo, Materia, Grado, Editorial, EstadoFisico,
                    CASE WHEN Disponible = 1 THEN N'Disponible'
                         ELSE N'Intercambiado' END AS Disponibilidad
                FROM Libros
                WHERE UsuarioId = @UsuarioId
                ORDER BY Id DESC";

            using (var conexion = new SqlConnection(CadenaConexion))
            using (var comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                conexion.Open();

                using (var lector = comando.ExecuteReader())
                {
                    gvLibros.DataSource = lector;
                    gvLibros.DataBind();
                }
            }
        }

        private void MostrarMensaje(string mensaje, bool exito = false)
        {
            lblMensaje.CssClass = exito ? "text-success" : "text-danger";
            lblMensaje.Text = mensaje;
        }
    }
}