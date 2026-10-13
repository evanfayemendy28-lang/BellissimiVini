using MySql.Data.MySqlClient;
using DatabaseConnection = BellissimiVini.model.DatabaseConnection;

namespace BellissimiVini.Models;


public sealed class UserModel
{
    public async Task<User?> AuthenticateAsync(string username, string password)
    {
        const string sql = "SELECT Id_Utilisateur , email AS username FROM Utilisateur WHERE email = @username AND mot_de_passe = @password LIMIT 1";
        await using var connection = DatabaseConnection.Create();
        await connection.OpenAsync();

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@username", username);
        command.Parameters.AddWithValue("@password", password);

        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new User
        {
            Id_Utilisateur = reader.GetInt32(reader.GetOrdinal("Id_Utilisateur")),
            email = reader.GetString(reader.GetOrdinal("username"))
        };
    }
}
