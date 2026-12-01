using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LibroTrueque
{
    public partial class MisIntercambios : Page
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

            if (!IsPostBack)
            {
                CargarIntercambios((int)Session["UsuarioId"]);
            }
        }

        private void CargarIntercambios(int usuarioId)
        {
            const string sql = @"
                SELECT i.Id, i.Estado,
                       ofrecido.Titulo AS LibroOfrecido,
                       solicitado.Titulo AS LibroSolicitado,
                       CASE WHEN i.SolicitanteId = @UsuarioId
                            THEN destinatario.Nombre
                            ELSE solicitante.Nombre END AS OtraPersona,
                       CASE WHEN i.Estado = N'Aceptado'
                            THEN CASE WHEN i.SolicitanteId = @UsuarioId
                                      THEN destinatario.Telefono
                                      ELSE solicitante.Telefono END
                       END AS Telefono,
                       CAST(CASE WHEN i.Estado = N'Pendiente'
                                      AND solicitado.UsuarioId = @UsuarioId
                                 THEN 1 ELSE 0 END AS BIT) AS PuedeResponder,
                       CAST(CASE WHEN i.SolicitanteId = @UsuarioId
                                 THEN 1 ELSE 0 END AS BIT) AS Enviado
                FROM Intercambios AS i
                INNER JOIN Libros AS solicitado ON solicitado.Id = i.LibroSolicitadoId
                INNER JOIN Libros AS ofrecido ON ofrecido.Id = i.LibroOfrecidoId
                INNER JOIN Usuarios AS solicitante ON solicitante.Id = i.SolicitanteId
                INNER JOIN Usuarios AS destinatario ON destinatario.Id = solicitado.UsuarioId
                WHERE i.SolicitanteId = @UsuarioId
                   OR solicitado.UsuarioId = @UsuarioId
                ORDER BY i.Fecha DESC, i.Id DESC";

            try
            {
                using (var conexion = new SqlConnection(CadenaConexion))
                using (var comando = new SqlCommand(sql, conexion))
                using (var datos = new DataTable())
                {
                    comando.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                    conexion.Open();

                    using (var lector = comando.ExecuteReader())
                    {
                        datos.Load(lector);
                    }

                    gvRecibidos.DataSource = new DataView(datos, "Enviado = false", "", DataViewRowState.CurrentRows);
                    gvRecibidos.DataBind();

                    gvEnviados.DataSource = new DataView(datos, "Enviado = true", "", DataViewRowState.CurrentRows);
                    gvEnviados.DataBind();
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al cargar intercambios: {0}", ex);
                MostrarMensaje("No se pudieron cargar los intercambios.");
            }
        }

        protected void gvRecibidos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            bool aceptar = e.CommandName == "AceptarPropuesta";
            if (!aceptar && e.CommandName != "RechazarPropuesta")
            {
                return;
            }

            int intercambioId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out intercambioId))
            {
                return;
            }

            int usuarioId = (int)Session["UsuarioId"];

            try
            {
                bool actualizado = ResponderPropuesta(intercambioId, usuarioId, aceptar);

                if (actualizado)
                {
                    MostrarMensaje(aceptar
                        ? "Propuesta aceptada. Ya puedes ver el teléfono de la otra persona."
                        : "Propuesta rechazada.", true);
                }
                else
                {
                    MostrarMensaje("La propuesta ya fue respondida o uno de los libros dejó de estar disponible.");
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al responder propuesta: {0}", ex);
                MostrarMensaje("No se pudo responder la propuesta. Inténtalo de nuevo.");
            }

            CargarIntercambios(usuarioId);
        }

        private bool ResponderPropuesta(int intercambioId, int usuarioId, bool aceptar)
        {
            const string actualizarPropuesta = @"
                UPDATE i
                SET Estado = @Estado
                OUTPUT INSERTED.LibroSolicitadoId, INSERTED.LibroOfrecidoId
                FROM Intercambios AS i
                INNER JOIN Libros AS solicitado ON solicitado.Id = i.LibroSolicitadoId
                INNER JOIN Libros AS ofrecido ON ofrecido.Id = i.LibroOfrecidoId
                WHERE i.Id = @IntercambioId
                  AND i.Estado = N'Pendiente'
                  AND solicitado.UsuarioId = @UsuarioId
                  AND (@Aceptar = 0 OR (solicitado.Disponible = 1 AND ofrecido.Disponible = 1))";

            const string actualizarLibros = @"
                UPDATE Libros
                SET Disponible = 0
                WHERE Id IN (@SolicitadoId, @OfrecidoId)
                  AND Disponible = 1";

            using (var conexion = new SqlConnection(CadenaConexion))
            {
                conexion.Open();

                using (var transaccion = conexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    int solicitadoId = 0;
                    int ofrecidoId = 0;

                    using (var comando = new SqlCommand(actualizarPropuesta, conexion, transaccion))
                    {
                        comando.Parameters.Add("@IntercambioId", SqlDbType.Int).Value = intercambioId;
                        comando.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                        comando.Parameters.Add("@Aceptar", SqlDbType.Bit).Value = aceptar;
                        comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 10).Value =
                            aceptar ? "Aceptado" : "Rechazado";

                        using (var lector = comando.ExecuteReader())
                        {
                            if (lector.Read())
                            {
                                solicitadoId = lector.GetInt32(0);
                                ofrecidoId = lector.GetInt32(1);
                            }
                        }
                    }

                    if (solicitadoId == 0)
                    {
                        transaccion.Rollback();
                        return false;
                    }

                    if (aceptar)
                    {
                        using (var comando = new SqlCommand(actualizarLibros, conexion, transaccion))
                        {
                            comando.Parameters.Add("@SolicitadoId", SqlDbType.Int).Value = solicitadoId;
                            comando.Parameters.Add("@OfrecidoId", SqlDbType.Int).Value = ofrecidoId;

                            if (comando.ExecuteNonQuery() != 2)
                            {
                                transaccion.Rollback();
                                return false;
                            }
                        }
                    }

                    transaccion.Commit();
                    return true;
                }
            }
        }

        private void MostrarMensaje(string texto, bool exito = false)
        {
            lblMensaje.CssClass = exito ? "text-success" : "text-danger";
            lblMensaje.Text = texto;
        }
    }
}