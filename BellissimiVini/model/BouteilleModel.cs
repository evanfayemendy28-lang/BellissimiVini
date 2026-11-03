using MySql.Data.MySqlClient;
using DatabaseConnection = BellissimiVini.model.DatabaseConnection;

namespace BellissimiVini.Models;

public class BouteilleModel
{
    public List<Bouteille> ChargerToutes()
    {
        return ExecuterRecherche("", "Tous les champs");
    }

    public List<Bouteille> Rechercher(string motCle, string champRecherche)
    {
        return ExecuterRecherche(motCle, champRecherche);
    }

    private List<Bouteille> ExecuterRecherche(string motCle, string champRecherche)
    {
        string conditionSql = "";

        if (!string.IsNullOrWhiteSpace(motCle))
        {
            // Cette liste définit les seuls champs utilisables dans la requête.
            switch (champRecherche)
            {
                case "Tous les champs":
                    conditionSql = "WHERE CAST(b.Id_Bouteille AS CHAR) LIKE @motCle " +
                        "OR b.code_barre LIKE @motCle " +
                        "OR b.nom LIKE @motCle " +
                        "OR b.description LIKE @motCle " +
                        "OR CAST(b.prix AS CHAR) LIKE @motCle " +
                        "OR r.nom LIKE @motCle " +
                        "OR EXISTS (SELECT 1 FROM classifie AS cs " +
                        "INNER JOIN Type AS ts ON ts.Id_Type = cs.Id_Type " +
                        "WHERE cs.Id_Bouteille = b.Id_Bouteille " +
                        "AND ts.nom LIKE @motCle)";
                    break;

                case "Identifiant":
                    conditionSql = "WHERE CAST(b.Id_Bouteille AS CHAR) LIKE @motCle";
                    break;

                case "Code-barres":
                    conditionSql = "WHERE b.code_barre LIKE @motCle";
                    break;

                case "Nom":
                    conditionSql = "WHERE b.nom LIKE @motCle";
                    break;

                case "Description":
                    conditionSql = "WHERE b.description LIKE @motCle";
                    break;

                case "Prix":
                    conditionSql = "WHERE CAST(b.prix AS CHAR) LIKE @motCle";
                    break;

                case "Région":
                    conditionSql = "WHERE r.nom LIKE @motCle";
                    break;

                case "Types":
                    conditionSql = "WHERE EXISTS (SELECT 1 FROM classifie AS cs " +
                        "INNER JOIN Type AS ts ON ts.Id_Type = cs.Id_Type " +
                        "WHERE cs.Id_Bouteille = b.Id_Bouteille " +
                        "AND ts.nom LIKE @motCle)";
                    break;

                default:
                    throw new ArgumentException("Le champ de recherche n’est pas reconnu.");
            }
        }

        string requeteSql =
            "SELECT b.Id_Bouteille, b.code_barre, b.date_entree, b.nom, " +
            "b.description, b.prix, r.nom AS region, " +
            "GROUP_CONCAT(DISTINCT t.nom ORDER BY t.nom SEPARATOR ', ') AS types " +
            "FROM Bouteille AS b " +
            "LEFT JOIN Region AS r ON r.Id_Region = b.Id_Region " +
            "LEFT JOIN classifie AS c ON c.Id_Bouteille = b.Id_Bouteille " +
            "LEFT JOIN Type AS t ON t.Id_Type = c.Id_Type " +
            conditionSql + " " +
            "GROUP BY b.Id_Bouteille, b.code_barre, b.date_entree, b.nom, " +
            "b.description, b.prix, r.nom " +
            "ORDER BY b.nom";

        List<Bouteille> bouteilles = new List<Bouteille>();

        using (MySqlConnection connexion = DatabaseConnection.Create())
        {
            connexion.Open();

            using (MySqlCommand commande = new MySqlCommand(requeteSql, connexion))
            {
                if (!string.IsNullOrWhiteSpace(motCle))
                {
                    commande.Parameters.AddWithValue("@motCle", "%" + motCle.Trim() + "%");
                }

                using (MySqlDataReader lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        int indexCodeBarre = lecteur.GetOrdinal("code_barre");
                        int indexDateEntree = lecteur.GetOrdinal("date_entree");
                        int indexNom = lecteur.GetOrdinal("nom");
                        int indexDescription = lecteur.GetOrdinal("description");
                        int indexPrix = lecteur.GetOrdinal("prix");
                        int indexRegion = lecteur.GetOrdinal("region");
                        int indexTypes = lecteur.GetOrdinal("types");

                        Bouteille bouteille = new Bouteille
                        {
                            Id_Bouteille = lecteur.GetInt32(
                                lecteur.GetOrdinal("Id_Bouteille")),
                            CodeBarre = lecteur.IsDBNull(indexCodeBarre)
                                ? ""
                                : lecteur.GetString(indexCodeBarre),
                            DateEntree = lecteur.IsDBNull(indexDateEntree)
                                ? null
                                : lecteur.GetDateTime(indexDateEntree),
                            Nom = lecteur.IsDBNull(indexNom)
                                ? ""
                                : lecteur.GetString(indexNom),
                            Description = lecteur.IsDBNull(indexDescription)
                                ? ""
                                : lecteur.GetString(indexDescription),
                            Prix = lecteur.IsDBNull(indexPrix)
                                ? null
                                : lecteur.GetDecimal(indexPrix),
                            Region = lecteur.IsDBNull(indexRegion)
                                ? ""
                                : lecteur.GetString(indexRegion),
                            Types = lecteur.IsDBNull(indexTypes)
                                ? ""
                                : lecteur.GetString(indexTypes)
                        };

                        bouteilles.Add(bouteille);
                    }
                }
            }
        }

        return bouteilles;
    }
}
