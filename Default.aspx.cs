using System;
using System.Web.UI;

namespace LibroTrueque
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            Response.Redirect("~/MisLibros.aspx");
        }
    }
}