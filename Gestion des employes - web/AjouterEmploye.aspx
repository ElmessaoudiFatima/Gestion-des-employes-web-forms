<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AjouterEmploye.aspx.cs" Inherits="Gestion_des_employes___web.AjouterEmploye" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Ajouter Employé</title>
    <style>
        body {
            background-color: #f5f5f5;
            font-family: Arial, sans-serif;

        }
        .form-container {
            width: 400px;
            margin: 60px auto;
            background-color: #ffffff;
            padding: 30px;
            border-radius: 10px;
            box-shadow: 0px 0px 10px rgba(0,0,0,0.1);
        }
        table {
            width: 100%;
        }
        td {
            padding: 8px;
        }
        td.label {
            font-weight: bold;
            width: 120px;
        }
        
        
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="form-container">
            <h2 style="text-align:center;">Ajouter un Employé</h2>
            <table>
                <tr>
                    <td class="label">Matricule :</td>
                    <td><asp:TextBox ID="txtMatricule" runat="server" Width="200px" /></td>
                </tr>
                <tr>
                    <td class="label">Nom :</td>
                    <td><asp:TextBox ID="txtNom" runat="server" Width="200px" /></td>
                </tr>
                <tr>
                    <td class="label">Prénom :</td>
                    <td><asp:TextBox ID="txtPrenom" runat="server" Width="200px" /></td>
                </tr>
                <tr>
                    <td class="label">Ville :</td>
                    <td><asp:TextBox ID="txtVille" runat="server" Width="200px" /></td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align:center; padding-top:20px;">
                        <asp:Button ID="btnEnregistrer" runat="server" Text="Enregistrer" Font-Bold="True" ForeColor="#FF93C9" Font-Size="12pt" style="margin-right: 10px;" OnClick="btnEnregistrer_Click" />
                        <asp:Button ID="btnRetour" runat="server" Text="Retour" Font-Bold="True" ForeColor="#FF93C9" Font-Size="12pt" OnClick="btnRetour_Click" />
                    </td>
                </tr>
            </table>
            <br />
            <asp:Label ID="txtMessage" runat="server" ForeColor="Green"></asp:Label>
        </div>
    </form>
</body>
</html>
