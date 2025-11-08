<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="Gestion_des_employes___web.index" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="position:absolute; top:156px; left:472px; width:300px; text-align:center;">
            <asp:Label runat="server" Text="Utilisateur " Font-Bold="True" Font-Size="14pt"></asp:Label>
            <asp:TextBox ID="txtUtilisateur" runat="server" Font-Size="14pt"></asp:TextBox><br /><br />
            <asp:Label runat="server" Text="Mot de passe " Font-Bold="True" Font-Size="14pt"></asp:Label>
            <asp:TextBox ID="txtMotDePasse" runat="server" TextMode="Password" Font-Size="14pt"></asp:TextBox><br /><br />
            <asp:Button ID="btnValider" runat="server" Text="Valider" Font-Bold="True" ForeColor="#FF93C9" Font-Size="12pt" OnClick="btnValider_Click" /><br /><br />
            <asp:Label ID="txtMessage" runat="server" ForeColor="Red"></asp:Label>
        </div>
    </form>
</body>
</html>
