using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Gestion_des_employes___web
{
    public partial class index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnValider_Click(object sender, EventArgs e)
        {
            if(txtUtilisateur.Text =="" || txtMotDePasse.Text =="")
            {
                txtMessage.Text = "Veuillez remplir tous les champs."; 
            }
            else
            {
                Connexion connexion = new Connexion();
                if (connexion.verifierConnexion(txtUtilisateur.Text, txtMotDePasse.Text))
                {
                    Response.Redirect("Accueil.aspx");
                }
                else
                {
                    txtMessage.Text = "Veuillez remplir les bons informations.";
                }
            }
        }
    }
}