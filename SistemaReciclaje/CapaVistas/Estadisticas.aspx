<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Estadisticas.aspx.cs"
    Inherits="SistemaReciclaje.CapaVistas.Estadisticas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <meta http-equiv="Content-Type"
        content="text/html; charset=utf-8" />

    <link rel="stylesheet"
        type="text/css"
        href="../css/Estilo.css" />

    <script src="../js/funciones.js"></script>

    <title>Estadísticas de reciclaje</title>

</head>

<body>

    <form id="form1" runat="server">

        <div class="contenedor">

            <h1>Estadísticas de reciclaje</h1>

            <a href="Default.aspx">
                Volver al menú
            </a>

            <br /><br />

            <p>
                En esta sección se muestra la cantidad total
                de kilogramos reciclados por cada usuario.
            </p>

            <asp:GridView
                ID="GridView1"
                runat="server"
                AutoGenerateColumns="true">
            </asp:GridView>

            <br />

            <asp:Label
                ID="lblMensaje"
                runat="server"
                CssClass="mensaje">
            </asp:Label>

        </div>

    </form>

</body>
</html>