<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Reciclajes.aspx.cs"
    Inherits="SistemaReciclaje.CapaVistas.Reciclajes" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <meta http-equiv="Content-Type"
        content="text/html; charset=utf-8" />

    <link rel="stylesheet"
        type="text/css"
        href="../css/Estilo.css" />

    <script src="../js/funciones.js"></script>

    <title>Registrar reciclaje</title>

</head>

<body>

    <form id="form1" runat="server">

        <div class="contenedor">

            <h1>Registrar reciclaje</h1>

            <a href="Default.aspx">
                Volver al menú
            </a>

            <br /><br />

            <asp:Label
                ID="lblUsuario"
                runat="server">
            </asp:Label>

            <br /><br />

            <asp:Label
                ID="lblMaterial"
                runat="server"
                Text="Material reciclado">
            </asp:Label>

            <br />

            <asp:DropDownList
                ID="ddlMateriales"
                runat="server">
            </asp:DropDownList>

            <br /><br />

            <asp:Label
                ID="lblCantidad"
                runat="server"
                Text="Cantidad en kilogramos">
            </asp:Label>

            <br />

            <asp:TextBox
                ID="txtCantidadKg"
                runat="server">
            </asp:TextBox>

            <br /><br />

            <asp:Button
                ID="btnRegistrar"
                runat="server"
                Text="Registrar reciclaje"
                OnClick="btnRegistrar_Click" />

            <br /><br />

            <asp:Label
                ID="lblMensaje"
                runat="server"
                CssClass="mensaje">
            </asp:Label>

            <br /><br />

            <h2>Reciclajes registrados</h2>

            <asp:GridView
                ID="GridView1"
                runat="server"
                AutoGenerateColumns="true">
            </asp:GridView>

        </div>

    </form>

</body>
</html>