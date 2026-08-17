using SistemaReciclaje.Logica;
using SistemaReciclaje.Modelo;
using System;

namespace SistemaReciclaje.CapaVistas
{
    public partial class Materiales :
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
                CargarMateriales();
            }
        }


        private void CargarMateriales()
        {
            GridView1.DataSource =
                LogicaMaterial.ListarMateriales();

            GridView1.DataBind();
        }


        protected void btnGuardar_Click(
            object sender,
            EventArgs e)
        {
            int puntos;

            if (txtNombre.Text.Trim() == "" ||
                !int.TryParse(
                    txtPuntosPorKg.Text,
                    out puntos) ||
                puntos <= 0)
            {
                lblMensaje.Text =
                    "Debe ingresar un nombre y puntos válidos.";

                return;
            }

            CLSMaterial material =
                new CLSMaterial();

            material.Nombre =
                txtNombre.Text.Trim();

            material.PuntosPorKg =
                puntos;

            LogicaMaterial.AgregarMaterial(material);

            lblMensaje.Text =
                "Material guardado correctamente.";

            Limpiar();
            CargarMateriales();
        }


        protected void btnConsultar_Click(
            object sender,
            EventArgs e)
        {
            int materialID;

            if (!int.TryParse(
                txtMaterialID.Text,
                out materialID))
            {
                lblMensaje.Text =
                    "Debe ingresar un código válido.";

                return;
            }

            CLSMaterial material =
                LogicaMaterial
                .ConsultarMaterial(materialID);

            if (material != null)
            {
                txtNombre.Text =
                    material.Nombre;

                txtPuntosPorKg.Text =
                    material.PuntosPorKg.ToString();

                lblMensaje.Text =
                    "Material encontrado.";
            }
            else
            {
                lblMensaje.Text =
                    "Material no encontrado.";
            }
        }


        protected void btnActualizar_Click(
            object sender,
            EventArgs e)
        {
            int materialID;
            int puntos;

            if (!int.TryParse(
                    txtMaterialID.Text,
                    out materialID)
                ||
                !int.TryParse(
                    txtPuntosPorKg.Text,
                    out puntos)
                ||
                txtNombre.Text.Trim() == "")
            {
                lblMensaje.Text =
                    "Debe ingresar datos válidos.";

                return;
            }

            CLSMaterial material =
                new CLSMaterial();

            material.MaterialID =
                materialID;

            material.Nombre =
                txtNombre.Text.Trim();

            material.PuntosPorKg =
                puntos;

            LogicaMaterial
                .ActualizarMaterial(material);

            lblMensaje.Text =
                "Material actualizado correctamente.";

            Limpiar();
            CargarMateriales();
        }


        protected void btnEliminar_Click(
            object sender,
            EventArgs e)
        {
            int materialID;

            if (!int.TryParse(
                txtMaterialID.Text,
                out materialID))
            {
                lblMensaje.Text =
                    "Debe ingresar un código válido.";

                return;
            }

            try
            {
                LogicaMaterial
                    .EliminarMaterial(materialID);

                lblMensaje.Text =
                    "Material eliminado correctamente.";

                Limpiar();
                CargarMateriales();
            }
            catch
            {
                lblMensaje.Text =
                    "No se puede eliminar el material porque tiene reciclajes registrados.";
            }
        }


        private void Limpiar()
        {
            txtMaterialID.Text = "";
            txtNombre.Text = "";
            txtPuntosPorKg.Text = "";
        }
    }
}