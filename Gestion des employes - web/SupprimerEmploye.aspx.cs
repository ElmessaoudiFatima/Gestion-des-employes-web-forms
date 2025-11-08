using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Gestion_des_employes___web
{
    public partial class SupprimerEmploye : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (txtMatricule.Text == "")
            {
                txtMessage.Text = "Veuillez saisir la matricule";
            }
            else
            {
                int matricule = int.Parse(txtMatricule.Text);

                // On crée un objet Employe avec uniquement la matricule
                Employe emp = new Employe();
                emp.Matricule = matricule;

                // On appelle la méthode de suppression
                emp.SupprimerEmploye();

                txtMessage.Text = "L'employé est bien supprimé";
            }
        }

        protected void btnRetour_Click(object sender, EventArgs e)
        {
            Response.Redirect("Accueil.aspx");
        }
    }
}