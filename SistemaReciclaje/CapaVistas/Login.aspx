<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Login.aspx.cs"
    Inherits="SistemaReciclaje.CapaVistas.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type"
        content="text/html; charset=utf-8" /> 
    <link rel="stylesheet"
      type="text/css"
      href="../css/Estilo.css" />

<script src="../js/funciones.js"></script>


    <title>Sistema de Reciclaje - Login</title>
</head>

<body>

    <form id="form1" runat="server">

        <div class="contenedor">

            <h1>Sistema de Gestión de Reciclaje</h1>

            <h2>Iniciar sesión</h2>

            <asp:Label
                ID="lblCorreo"
                runat="server"
                Text="Correo">
            </asp:Label>

            <br />

            <asp:TextBox
                ID="txtCorreo"
                runat="server">
            </asp:TextBox>

            <br /><br />

            <asp:Label
                ID="lblClave"
                runat="server"
                Text="Clave">
            </asp:Label>

            <br />

            <asp:TextBox
                ID="txtClave"
                runat="server"
                TextMode="Password">
            </asp:TextBox>

            <br /><br />

            <asp:Button
                ID="btnIngresar"
                runat="server"
                Text="Ingresar"
                OnClick="btnIngresar_Click" />

            <br /><br />

            <asp:Label
                ID="lblMensaje"
                runat="server">
            </asp:Label>

        </div>

    </form>

</body>
</html>