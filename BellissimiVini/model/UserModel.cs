using MySql.Data.MySqlClient;
using DatabaseConnection = BellissimiVini.Models.DatabaseConnection;

namespace BellissimiVini.Models;

public class UserModel
{
    public void EnregistrerConnexion(int idUtilisateur)
    {
        const string sql = """
        INSERT INTO Connexion (Id_Utilisateur, Date_)
        VALUES (@idUtilisateur, UTC_TIMESTAMP())
        """;

        using var connection = DatabaseConnection.Create();
        connection.Open();

        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@idUtilisateur", idUtilisateur);
        command.ExecuteNonQuery();
    }
    public User? Authenticate(string username, string password)
    {
        string sql = "SELECT Id_Utilisateur, email, mot_de_passe " +
                     "FROM Utilisateur " +
                     "WHERE email = @username " +
                     "LIMIT 1";

        using (MySqlConnection connection = DatabaseConnection.Create())
        {
            connection.Open();

            int idUtilisateur;
            string email;
            string motDePasseStocke;
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@username", username);

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    idUtilisateur = reader.GetInt32(reader.GetOrdinal("Id_Utilisateur"));
                    email = reader.GetString(reader.GetOrdinal("email"));
                    motDePasseStocke = reader.GetString(reader.GetOrdinal("mot_de_passe"));
                }
            }

            if (PasswordHasher.EstUnHachage(motDePasseStocke))
            {
                if (!PasswordHasher.Verifier(password, motDePasseStocke))
                {
                    return null;
                }
            }
            else
            {
                // Compatibilité temporaire avec les comptes encore stockés en clair.
                if (!string.Equals(motDePasseStocke, password, StringComparison.Ordinal))
                {
                    return null;
                }

                string nouveauHachage = PasswordHasher.Hacher(password);
                const string sqlMigration = "UPDATE Utilisateur " +
                                            "SET mot_de_passe = @nouveauHachage " +
                                            "WHERE Id_Utilisateur = @idUtilisateur " +
                                            "AND mot_de_passe = @ancienMotDePasse";

                using var migration = new MySqlCommand(sqlMigration, connection);
                migration.Parameters.AddWithValue("@nouveauHachage", nouveauHachage);
                migration.Parameters.AddWithValue("@idUtilisateur", idUtilisateur);
                migration.Parameters.AddWithValue("@ancienMotDePasse", motDePasseStocke);

                if (migration.ExecuteNonQuery() != 1)
                {
                    // L'enregistrement a changé pendant la connexion : ne pas valider
                    // un mot de passe qui n'est plus celui de la base.
                    return null;
                }
            }

            return new User
            {
                Id_Utilisateur = idUtilisateur,
                email = email
            };
        }
    }
}
