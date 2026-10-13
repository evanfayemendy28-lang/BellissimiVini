using MySql.Data.MySqlClient;
using DatabaseConnection = BellissimiVini.model.DatabaseConnection;

namespace BellissimiVini.Models;

/// <summary>Charge les bouteilles depuis MySQL.</summary>
public sealed class BouteilleModel
{

    private const string SelectSql = """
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
            {WHERE}
            GROUP BY b.Id_Bouteille, b.code_barre, b.date_entree, b.nom,
                     b.description, b.prix, r.nom
            ORDER BY b.nom;
            """;

    public Task<IReadOnlyList<Bouteille>> GetAllAsync() => GetBouteillesAsync(null, null);

    public Task<IReadOnlyList<Bouteille>> SearchAsync(string keyword, string searchField)
    {
        ArgumentNullException.ThrowIfNull(keyword);

        if (string.IsNullOrWhiteSpace(keyword))
        {
            return GetAllAsync();
        }

        var pattern = GetSearchPredicate(searchField);
        return GetBouteillesAsync(keyword, pattern);
    }

    private static string GetSearchPredicate(string searchField) => searchField switch
    {
        "Tous les champs" => "(CAST(b.Id_Bouteille AS CHAR) LIKE @pattern " +
            "OR b.code_barre LIKE @pattern OR b.nom LIKE @pattern " +
            "OR b.description LIKE @pattern OR CAST(b.prix AS CHAR) LIKE @pattern " +
            "OR r.nom LIKE @pattern OR EXISTS (SELECT 1 FROM classifie AS cs " +
            "INNER JOIN Type AS ts ON ts.Id_Type = cs.Id_Type " +
            "WHERE cs.Id_Bouteille = b.Id_Bouteille AND ts.nom LIKE @pattern))",
        "Identifiant" => "CAST(b.Id_Bouteille AS CHAR) LIKE @pattern",
        "Code-barres" => "b.code_barre LIKE @pattern",
        "Nom" => "b.nom LIKE @pattern",
        "Description" => "b.description LIKE @pattern",
        "Prix" => "CAST(b.prix AS CHAR) LIKE @pattern",
        "Région" => "r.nom LIKE @pattern",
        "Types" => "EXISTS (SELECT 1 FROM classifie AS cs " +
            "INNER JOIN Type AS ts ON ts.Id_Type = cs.Id_Type " +
            "WHERE cs.Id_Bouteille = b.Id_Bouteille AND ts.nom LIKE @pattern)",
        _ => throw new ArgumentException("Le champ de recherche n’est pas autorisé.", nameof(searchField))
    };

    private async Task<IReadOnlyList<Bouteille>> GetBouteillesAsync(
        string? keyword,
        string? whereClause)
    {
        var sql = SelectSql.Replace("{WHERE}",
            string.IsNullOrEmpty(whereClause) ? string.Empty : $"WHERE {whereClause}",
            StringComparison.Ordinal);
        await using var connection = DatabaseConnection.Create();
        await connection.OpenAsync();
        await using var command = new MySqlCommand(sql, connection);
        if (keyword is not null)
        {
            command.Parameters.AddWithValue("@pattern", $"%{keyword}%");
        }

        await using var reader = await command.ExecuteReaderAsync();

        var bottles = new List<Bouteille>();
        while (await reader.ReadAsync())
        {
            bottles.Add(new Bouteille
            {
                Id_Bouteille = reader.GetInt32(reader.GetOrdinal("Id_Bouteille")),
                CodeBarre = reader.IsDBNull(reader.GetOrdinal("code_barre"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("code_barre")),
                DateEntree = reader.IsDBNull(reader.GetOrdinal("date_entree"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("date_entree")),
                Nom = reader.IsDBNull(reader.GetOrdinal("nom"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("nom")),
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
