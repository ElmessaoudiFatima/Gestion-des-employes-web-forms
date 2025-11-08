using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Gestion_des_employes___web
{
    public class Employe
    {
        // Attributs 
        private int matricule;
        private string nom;
        private string prenom;
        private string ville;

        // Getters / Setters
        public int Matricule
        {
            get { return matricule; }
            set { matricule = value; }
        }

        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }

        public string Prenom
        {
            get { return prenom; }
            set { prenom = value; }
        }

        public string Ville
        {
            get { return ville; }
            set { ville = value; }
        }

        // Chaîne de connexion
        private string connectionString =
            "data source=HAWHAW\\SQLEXPRESS;initial catalog=Employe;integrated security=True;TrustServerCertificate=True";

        // Constructeur
        public Employe() { }
        public Employe(int matricule, string nom, string prenom, string ville)
        {
            this.matricule = matricule;
            this.nom = nom;
            this.prenom = prenom;
            this.ville = ville;
        }

        // Méthode : Ajouter
        public void AjouterEmploye()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "INSERT INTO employes VALUES (@matricule, @nom, @prenom, @ville)";
                SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@matricule", matricule);
                cmd.Parameters.AddWithValue("@nom", nom);
                cmd.Parameters.AddWithValue("@prenom", prenom);
                cmd.Parameters.AddWithValue("@ville", ville);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Méthode : Modifier
        public void ModifierEmploye()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "UPDATE employes SET nom=@nom, prenom=@prenom, ville=@ville WHERE matricule=@matricule";
                SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@matricule", matricule);
                cmd.Parameters.AddWithValue("@nom", nom);
                cmd.Parameters.AddWithValue("@prenom", prenom);
                cmd.Parameters.AddWithValue("@ville", ville);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Méthode : Supprimer
        public void SupprimerEmploye()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "DELETE FROM employes WHERE matricule=@matricule";
                SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@matricule", matricule);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Méthode : Chercher (retourne vrai si trouvé)
        public bool ChercherEmploye()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM employes WHERE matricule=@matricule";
                SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@matricule", matricule);

                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    nom = reader[1].ToString();
                    prenom = reader[2].ToString();
                    ville = reader[3].ToString();
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
    }
}