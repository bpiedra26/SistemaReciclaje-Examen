<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Recompensas.aspx.cs"
    Inherits="SistemaReciclaje.CapaVistas.Recompensas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <meta http-equiv="Content-Type"
        content="text/html; charset=utf-8" />

    <link rel="stylesheet"
        type="text/css"
        href="../css/Estilo.css" />

    <script src="../js/funciones.js"></script>

    <title>Recompensas</title>

</head>

<body>

    <form id="form1" runat="server">

        <div class="contenedor">

            <h1>Recompensas</h1>

            <a href="Default.aspx">
                Volver al menú
            </a>

            <br /><br />

            <asp:Label
                ID="lblPuntos"
                runat="server">
            </asp:Label>

            <br /><br />

            <asp:GridView
                ID="GridView1"
                runat="server"
                AutoGenerateColumns="true">
            </asp:GridView>

            <br />

            <asp:Label
                ID="lblRecompensa"
                runat="server"
                Text="Seleccione una recompensa">
            </asp:Label>

            <br />

            <asp:DropDownList
                ID="ddlRecompensas"
                runat="server">
            </asp:DropDownList>

            <br /><br />

            <asp:Button
                ID="btnCanjear"
                runat="server"
                Text="Canjear recompensa"
                OnClientClick="return confirmarCanje();"
                OnClick="btnCanjear_Click" />

            <br /><br />

            <asp:Label
                ID="lblMensaje"
                runat="server"
                CssClass="mensaje">
            </asp:Label>

        </div>

    </form>

</body>
</html>