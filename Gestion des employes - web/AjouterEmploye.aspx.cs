using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Gestion_des_employes___web
{
    public partial class AjouterEmploye : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (txtMatricule.Text == "" || txtNom.Text == "" || txtPrenom.Text == "" || txtVille.Text == "")
            {
                txtMessage.Text = "Veuillez remplir tous les champs";
            }
            else
            {
                // Création d’un objet Employe
                Employe emp = new Employe(
                    int.Parse(txtMatricule.Text),
                    txtNom.Text,
                    txtPrenom.Text,
                    txtVille.Text
                );

                // Appel de la méthode d’ajout
                emp.AjouterEmploye();

                // Message de confirmation
                txtMessage.Text = "L'employé est bien ajouté";
            }
        }
        protected void btnRetour_Click(object sender, EventArgs e)
        {
            Response.Redirect("Accueil.aspx");
        }
    }
}