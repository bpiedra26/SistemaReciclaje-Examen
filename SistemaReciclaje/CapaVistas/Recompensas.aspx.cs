using SistemaReciclaje.Logica;
using SistemaReciclaje.Modelo;
using System;

namespace SistemaReciclaje.CapaVistas
{
    public partial class Recompensas : System.Web.UI.Page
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
                CargarRecompensas();
                MostrarPuntos();
            }
        }

        private void CargarRecompensas()
        {
            var recompensas =
                LogicaRecompensa.ListarRecompensas();

            GridView1.DataSource = recompensas;
            GridView1.DataBind();

            ddlRecompensas.DataSource = recompensas;
            ddlRecompensas.DataTextField = "Nombre";
            ddlRecompensas.DataValueField = "RecompensaID";
            ddlRecompensas.DataBind();
        }

        private void MostrarPuntos()
        {
            lblPuntos.Text =
                "Puntos disponibles: " +
                Session["Puntos"].ToString();
        }

        protected void btnCanjear_Click(
            object sender,
            EventArgs e)
        {
            int usuarioID =
                Convert.ToInt32(
                    Session["UsuarioID"]
                );

            int recompensaID =
                Convert.ToInt32(
                    ddlRecompensas.SelectedValue
                );

            int resultado =
                LogicaRecompensa.CanjearRecompensa(
                    usuarioID,
                    recompensaID
                );

            if (resultado == 1)
            {
                CLSUsuario usuario =
                    LogicaUsuario.ConsultarUsuario(
                        usuarioID
                    );

                if (usuario != null)
                {
                    Session["Puntos"] =
                        usuario.Puntos;
                }

                lblMensaje.Text =
                    "Recompensa canjeada correctamente.";

                MostrarPuntos();
            }
            else
            {
                lblMensaje.Text =
                    "No tiene suficientes puntos para esta recompensa.";
            }
        }
    }
}