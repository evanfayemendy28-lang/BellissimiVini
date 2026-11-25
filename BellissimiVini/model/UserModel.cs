using MySql.Data.MySqlClient;
using DatabaseConnection = BellissimiVini.Models.DatabaseConnection;

namespace BellissimiVini.Models;

public class UserModel
{
    public User? Authenticate(string username, string password)
    {
        string sql = "SELECT Id_Utilisateur, email " +
                     "FROM Utilisateur " +
                     "WHERE email = @username " +
                     "AND mot_de_passe = @password " +
                     "LIMIT 1";

        using (MySqlConnection connection = DatabaseConnection.Create())
        {
            connection.Open();

            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@password", password);

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    User utilisateur = new User
                    {
                        Id_Utilisateur = reader.GetInt32(
                            reader.GetOrdinal("Id_Utilisateur")),
                        email = reader.GetString(
                            reader.GetOrdinal("email"))
                    };

                    return utilisateur;
                }
            }
        }
    }
}
