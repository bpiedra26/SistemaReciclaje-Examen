using SistemaReciclaje.Logica;
using SistemaReciclaje.Modelo;
using System;

namespace SistemaReciclaje.CapaVistas
{
    public partial class Reciclajes : System.Web.UI.Page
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
                lblUsuario.Text =
                    "Usuario: " + Session["Nombre"].ToString();

                CargarMateriales();
                CargarReciclajes();
            }
        }

        private void CargarMateriales()
        {
            ddlMateriales.DataSource =
                LogicaMaterial.ListarMateriales();

            ddlMateriales.DataTextField = "Nombre";
            ddlMateriales.DataValueField = "MaterialID";

            ddlMateriales.DataBind();
        }

        private void CargarReciclajes()
        {
            GridView1.DataSource =
                LogicaReciclaje.ListarReciclajes();

            GridView1.DataBind();
        }

        protected void btnRegistrar_Click(
            object sender,
            EventArgs e)
        {
            double cantidad;

            if (!double.TryParse(
                    txtCantidadKg.Text,
                    out cantidad) ||
                cantidad <= 0)
            {
                lblMensaje.Text =
                    "Debe ingresar una cantidad válida.";

                return;
            }

            CLSReciclaje reciclaje =
                new CLSReciclaje();

            reciclaje.UsuarioID =
                Convert.ToInt32(
                    Session["UsuarioID"]);

            reciclaje.MaterialID =
                Convert.ToInt32(
                    ddlMateriales.SelectedValue);

            reciclaje.CantidadKg = cantidad;
            reciclaje.Fecha = DateTime.Today;

            LogicaReciclaje
                .AgregarReciclaje(reciclaje);

            CLSUsuario usuario =
                LogicaUsuario.ConsultarUsuario(
                    reciclaje.UsuarioID);

            if (usuario != null)
            {
                Session["Puntos"] =
                    usuario.Puntos;
            }

            lblMensaje.Text =
                "Reciclaje registrado correctamente. " +
                "Puntos actuales: " +
                Session["Puntos"].ToString();

            txtCantidadKg.Text = "";

            CargarReciclajes();
        }
    }
}