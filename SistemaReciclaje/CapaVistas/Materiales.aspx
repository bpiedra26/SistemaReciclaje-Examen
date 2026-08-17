<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Materiales.aspx.cs"
    Inherits="SistemaReciclaje.CapaVistas.Materiales" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <meta http-equiv="Content-Type"
        content="text/html; charset=utf-8" />

    <link rel="stylesheet"
        type="text/css"
        href="../css/Estilo.css" />

    <script src="../js/funciones.js"></script>

    <title>Materiales reciclables</title>

</head>

<body>

    <form id="form1" runat="server">

        <div class="contenedor">

            <h1>Materiales reciclables</h1>

            <a href="Default.aspx">
                Volver al menú
            </a>

            <br /><br />

            <asp:GridView
                ID="GridView1"
                runat="server"
                AutoGenerateColumns="true">
            </asp:GridView>

            <br />

            <asp:Label
                ID="lblID"
                runat="server"
                Text="Código del material">
            </asp:Label>

            <br />

            <asp:TextBox
                ID="txtMaterialID"
                runat="server">
            </asp:TextBox>

            <br /><br />

            <asp:Label
                ID="lblNombre"
                runat="server"
                Text="Nombre del material">
            </asp:Label>

            <br />

            <asp:TextBox
                ID="txtNombre"
                runat="server">
            </asp:TextBox>

            <br /><br />

            <asp:Label
                ID="lblPuntos"
                runat="server"
                Text="Puntos por kilogramo">
            </asp:Label>

            <br />

            <asp:TextBox
                ID="txtPuntosPorKg"
                runat="server"
                TextMode="Number">
            </asp:TextBox>

            <br /><br />

            <asp:Button
                ID="btnGuardar"
                runat="server"
                Text="Guardar"
                OnClick="btnGuardar_Click" />

            <asp:Button
                ID="btnConsultar"
                runat="server"
                Text="Consultar"
                OnClick="btnConsultar_Click" />

            <asp:Button
                ID="btnActualizar"
                runat="server"
                Text="Actualizar"
                OnClick="btnActualizar_Click" />

            <asp:Button
                ID="btnEliminar"
                runat="server"
                Text="Eliminar"
                OnClientClick="return confirmarEliminacion();"
                OnClick="btnEliminar_Click" />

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