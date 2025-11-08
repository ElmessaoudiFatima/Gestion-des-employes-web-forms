using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Data.SqlClient;

namespace Gestion_des_employes___web
{
    public partial class Accueil : System.Web.UI.Page
    {
        string connectionString = "data source=HAWHAW\\SQLEXPRESS;initial catalog=Employe;integrated security=True;TrustServerCertificate=True";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                ChargerEmployes();
        }

        private void ChargerEmployes(string matricule = "")
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT matricule, nom, prenom, ville FROM employes";
                if (!string.IsNullOrEmpty(matricule))
                    query += " WHERE matricule = @matricule";  

                SqlCommand cmd = new SqlCommand(query, con);
                if (!string.IsNullOrEmpty(matricule))
                    cmd.Parameters.AddWithValue("@matricule", matricule); 

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }

        protected void Menu1_MenuItemClick(object sender, MenuEventArgs e)
        {
            switch (e.Item.Value)
            {
                case "Ajouter":
                    Response.Redirect("AjouterEmploye.aspx");
                    break;
                case "Modifier":
                    Response.Redirect("ModifierEmploye.aspx");
                    break;
                case "Supprimer":
                    Response.Redirect("SupprimerEmploye.aspx");
                    break;
            }

        }

        protected void btnRechercher_Click(object sender, EventArgs e)
        {
            ChargerEmployes(txtMatricule.Text.Trim());
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string matricule = e.CommandArgument.ToString();

            if (e.CommandName == "Supprimer")
            {
                using (SqlConnection con = new SqlConnection("data source=HAWHAW\\SQLEXPRESS;initial catalog=Employe;integrated security=True;TrustServerCertificate=True"))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM employes WHERE matricule=@matricule", con);
                    cmd.Parameters.AddWithValue("@matricule", matricule);
                    cmd.ExecuteNonQuery();
                }

                // Recharge les données dans le GridView
                ChargerEmployes();
            }

            if (e.CommandName == "Modifier")
            {
                Response.Redirect("ModifierEmploye.aspx?matricule=" + matricule);
            }
        }

    }
}