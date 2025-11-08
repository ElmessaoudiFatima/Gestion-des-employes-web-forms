<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Accueil.aspx.cs" Inherits="Gestion_des_employes___web.Accueil" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Accueil - Gestion des Employés</title>
    <style>
        body {
            background-color: #f5f5f5;
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
        }

        /* Bande supérieure */
        .header {
            background-color: #FF93C9;
            color: white;
            padding: 15px 30px;
            font-size: 22px;
            font-weight: bold;
            border-bottom: 4px solid #e673a3;
            display: flex;
            align-items: center;
            justify-content: space-between;
        }

        /* Menu en haut à gauche */
        .menu-container {
            display: flex;
            align-items: center;
        }

        .menu-style {
            background-color: transparent;
            border: none;
            font-size: 16px;
            font-weight: bold;
            color: white;
        }

        .menu-style a {
            color: black;
            text-decoration: none;
            padding: 8px 16px;
            display: inline-block;
            transition: all 0.3s ease;
        }

        .menu-style a:hover {
            background-color: rgba(255, 255, 255, 0.2);
            border-radius: 6px;
        }

        /* Contenu central */
        .content-container {
            width: 90%;
            max-width: 1000px;
            margin: 40px auto;
            background-color: #ffffff;
            padding: 30px;
            border-radius: 10px;
            box-shadow: 0px 0px 10px rgba(0,0,0,0.1);
        }

        .search-section {
            text-align: center;
            margin-bottom: 20px;
        }

        .search-section label {
            font-weight: bold;
            font-size: 18px;
            margin-right: 10px;
        }

        .search-section input[type="text"] {
            padding: 6px;
            font-size: 16px;
            width: 180px;
        }

        .btn {
            padding: 8px 16px;
            border: none;
            border-radius: 6px;
            cursor: pointer;
            font-weight: bold;
            color: white;
            transition: background 0.3s;
        }

        .btn-search {
            background-color: #FF93C9;
            position: absolute;
            top: 131px;
            left: 885px;
            height: 49px;
        }

        .btn-search:hover {
            background-color: #e673a3;
        }

        /* Table */
        .gridview {
            width: 100%;
            border-collapse: collapse;
            background-color: #f0f0f0;
        }

        .gridview th {
            background-color: #FF93C9;
            color: white;
            padding: 8px;
            text-align: center;
        }

        .gridview td {
            padding: 6px;
            text-align: center;
            background-color: #e0e0e0;
        }

        .btn-action {
            background-color: #FF93C9;
            color: white;
            padding: 5px 12px;
            border: none;
            border-radius: 5px;
            cursor: pointer;
        }

        .btn-action:hover {
            background-color: #e673a3;
        }

    </style>
</head>
<body>
    <form id="form1" runat="server">

        <!-- Bande du haut avec menu -->
        <div class="header">
            <div class="menu-container">
                <asp:Menu ID="Menu1" runat="server" Orientation="Horizontal"
                    CssClass="menu-style"
                    StaticMenuItemStyle-CssClass="menu-style"
                    OnMenuItemClick="Menu1_MenuItemClick">
                    <Items>
                        <asp:MenuItem Text="Employé" Value="Employe">
                            <asp:MenuItem Text="Ajouter un employé" Value="Ajouter"></asp:MenuItem>
                            <asp:MenuItem Text="Modifier un employé" Value="Modifier"></asp:MenuItem>
                            <asp:MenuItem Text="Supprimer un employé" Value="Supprimer"></asp:MenuItem>
                        </asp:MenuItem>
                    </Items>
                </asp:Menu>

            <div style="position: absolute; top: 23px; left: 505px;">Gestion des Employés</div>
            </div>

                <asp:Button ID="btnRechercher" runat="server" Text="Rechercher" CssClass="btn btn-search" OnClick="btnRechercher_Click" />
        </div>

        <!-- Contenu central -->
        <div class="content-container">
            <div class="search-section">
                <label for="txtMatricule">Matricule :</label>
                <asp:TextBox ID="txtMatricule" runat="server"></asp:TextBox>
            </div>

            <!-- GridView affichant la liste -->
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="gridview"
                 OnRowCommand="GridView1_RowCommand">
                <Columns>
                    <asp:BoundField DataField="matricule" HeaderText="Matricule" />
                    <asp:BoundField DataField="nom" HeaderText="Nom" />
                    <asp:BoundField DataField="prenom" HeaderText="Prénom" />
                    <asp:BoundField DataField="ville" HeaderText="Ville" />

                    <asp:TemplateField HeaderText="Supprimer">
                        <ItemTemplate>
                            <asp:Button ID="btnSupprimer" runat="server" Text="Supprimer" CssClass="btn-action" CommandName="Supprimer" CommandArgument='<%# Eval("matricule") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Modifier">
                        <ItemTemplate>
                            <asp:Button ID="btnModifier" runat="server" Text="Modifier" CssClass="btn-action" CommandName="Modifier" CommandArgument='<%# Eval("matricule") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
