using SistemaReciclaje.Logica;
using System;

namespace SistemaReciclaje.CapaVistas
{
    public partial class Estadisticas :
        System.Web.UI.Page
    {
        protected void Page_Load(
            object sender,
            EventArgs e)
        {
            if (Session["UsuarioID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarEstadisticas();
            }
        }

        private void CargarEstadisticas()
        {
            GridView1.DataSource =
                LogicaEstadistica.ObtenerEstadisticas();

            GridView1.DataBind();

            if (GridView1.Rows.Count == 0)
            {
                lblMensaje.Text =
                    "No hay reciclajes registrados.";
            }
            else
            {
                lblMensaje.Text = "";
            }
        }
    }
}