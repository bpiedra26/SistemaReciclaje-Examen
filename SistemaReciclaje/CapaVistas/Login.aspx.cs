using SistemaReciclaje.Logica;
using SistemaReciclaje.Modelo;
using System;

namespace SistemaReciclaje.CapaVistas
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            if (txtCorreo.Text == "" || txtClave.Text == "")
            {
                lblMensaje.Text =
                    "Debe ingresar el correo y la clave.";

                return;
            }

            CLSUsuario usuario =
                LogicaUsuario.ValidarLogin(
                    txtCorreo.Text.Trim(),
                    txtClave.Text.Trim()
                );

            if (usuario != null)
            {
                Session["UsuarioID"] = usuario.UsuarioID;
                Session["Nombre"] = usuario.Nombre;
                Session["Puntos"] = usuario.Puntos;

                Response.Redirect("Default.aspx");
            }
            else
            {
                lblMensaje.Text =
                    "Correo o clave incorrectos.";
            }
        }
    }
}