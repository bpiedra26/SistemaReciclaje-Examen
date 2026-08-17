using System;

namespace SistemaReciclaje.CapaVistas
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblBienvenida.Text =
                    "Bienvenido: " +
                    Session["Nombre"].ToString();

                lblPuntos.Text =
                    "Puntos disponibles: " +
                    Session["Puntos"].ToString();
            }
        }
    }
}