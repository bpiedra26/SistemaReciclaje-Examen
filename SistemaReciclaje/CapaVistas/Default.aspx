<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs"
    Inherits="SistemaReciclaje.CapaVistas._Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <meta http-equiv="Content-Type"
        content="text/html; charset=utf-8" />

    <link rel="stylesheet"
        type="text/css"
        href="../css/Estilo.css" />

    <script src="../js/funciones.js"></script>

    <title>Sistema de Gestión de Reciclaje</title>

</head>

<body>

    <form id="form1" runat="server">

        <div class="contenedor">

            <h1>Sistema de Gestión de Reciclaje</h1>

            <asp:Label
                ID="lblBienvenida"
                runat="server">
            </asp:Label>

            <br /><br />

            <asp:Label
                ID="lblPuntos"
                runat="server">
            </asp:Label>

            <hr />

            <h2>Menú principal</h2>

            <div class="menu">

                <a href="Materiales.aspx">
                    Materiales reciclables
                </a>

                <a href="Reciclajes.aspx">
                    Registrar reciclaje
                </a>

                <a href="Recompensas.aspx">
                    Recompensas
                </a>

                <a href="Estadisticas.aspx">
                    Estadísticas
                </a>

            </div>

        </div>

    </form>

</body>
</html>