using MySql.Data.MySqlClient;

namespace BellissimiVini.Models;

/// <summary>Charge les bouteilles depuis MySQL.</summary>
public sealed class BouteilleModel
{
    public async Task<IReadOnlyList<Bouteille>> GetAllAsync()
    {
        const string sql = """
            SELECT b.Id_Bouteille,
                   b.code_barre,
                   b.date_entree,
                   b.nom,
                   b.description,
                   b.prix,
                   r.nom AS region,
                   GROUP_CONCAT(DISTINCT t.nom ORDER BY t.nom SEPARATOR ', ') AS types
            FROM Bouteille AS b
            LEFT JOIN Region AS r ON r.Id_Region = b.Id_Region
            LEFT JOIN classifie AS c ON c.Id_Bouteille = b.Id_Bouteille
            LEFT JOIN Type AS t ON t.Id_Type = c.Id_Type
            GROUP BY b.Id_Bouteille, b.code_barre, b.date_entree, b.nom,
                     b.description, b.prix, r.nom
            ORDER BY b.nom;
            """;

        await using var connection = DatabaseConnection.Create();
        await connection.OpenAsync();
        await using var command = new MySqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        var bottles = new List<Bouteille>();
        while (await reader.ReadAsync())
        {
            bottles.Add(new Bouteille
            {
                Id_Bouteille = reader.GetInt32(reader.GetOrdinal("Id_Bouteille")),
                CodeBarre = reader.GetString(reader.GetOrdinal("code_barre")),
                DateEntree = reader.IsDBNull(reader.GetOrdinal("date_entree"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("date_entree")),
                Nom = reader.GetString(reader.GetOrdinal("nom")),
                Description = reader.IsDBNull(reader.GetOrdinal("description"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("description")),
                Prix = reader.IsDBNull(reader.GetOrdinal("prix"))
                    ? null
                    : reader.GetDecimal(reader.GetOrdinal("prix")),
                Region = reader.IsDBNull(reader.GetOrdinal("region"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("region")),
                Types = reader.IsDBNull(reader.GetOrdinal("types"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("types"))
            });
        }

        return bottles;
    }
}
