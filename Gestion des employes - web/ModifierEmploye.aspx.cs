using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Gestion_des_employes___web
{
    public partial class ModifierEmploye : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnChercher_Click(object sender, EventArgs e)
        {
            if (txtMatricule.Text == "")
            {
                txtMessage.Text = "Veuillez saisir la matricule";
            }
            else
            {
                Employe emp = new Employe();
                emp.Matricule = int.Parse(txtMatricule.Text);

                if (emp.ChercherEmploye())
                {
                    txtNom.Text = emp.Nom;
                    txtPrenom.Text = emp.Prenom;
                    txtVille.Text = emp.Ville;
                }
                else
                {
                    txtMessage.Text = "Aucun employé trouvé.";
                }
            }
        }

        protected void btnModifier_Click(object sender, EventArgs e)
        {
            if (txtMatricule.Text == "" || txtNom.Text == "" || txtPrenom.Text == "" || txtVille.Text == "")
            {
                txtMessage.Text = "Veuillez remplir tous les champs";
            }
            else
            {
                Employe emp = new Employe(
                    int.Parse(txtMatricule.Text),
                    txtNom.Text,
                    txtPrenom.Text,
                    txtVille.Text
                );

                emp.ModifierEmploye();

                txtMessage.Text = "L'employé est bien modifié";
            }
        }

        protected void btnRetour_Click(object sender, EventArgs e)
        {
            Response.Redirect("Accueil.aspx");
        }
    }
}