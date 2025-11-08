using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Gestion_des_employes___web
{
    public class Connexion
    {
        private string connectionString =
            "data source=HAWHAW\\SQLEXPRESS;initial catalog=Employe;integrated security=True;TrustServerCertificate=True";
        public bool verifierConnexion(string login, string password)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT COUNT(*) FROM connexion WHERE utilisateur = @Utilisateur AND password = @Password";

                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@Utilisateur", login);
                    cmd.Parameters.AddWithValue("@Password", password);

                    connection.Open();
                    int count = (int)cmd.ExecuteScalar();

                    return count > 0;
                }
            }
        }
    }
}