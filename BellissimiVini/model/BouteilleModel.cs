using BellissimiVini.model;
using MySql.Data.MySqlClient;
using DatabaseConnection = BellissimiVini.Models.DatabaseConnection;

namespace BellissimiVini.Models;

public class BouteilleModel
{
    public List<BouteilleStock> ChargerStocks()
    {
        string sql = """
            SELECT MIN(b.Id_Bouteille) AS IdBouteilleReference,
                   e.Id_Emplacement AS IdEmplacement,
                   z.nom AS Zone,
                   e.rangee AS Rangee,
                   e.colonne AS Colonne,
                   e.capacite_max AS CapaciteMax,
                   b.nom AS Nom,
                   r.nom AS Region,
                   GROUP_CONCAT(DISTINCT t.nom ORDER BY t.nom SEPARATOR ', ') AS Types,
                   COUNT(DISTINCT b.Id_Bouteille) AS Quantite
            FROM Mouvement AS m
            INNER JOIN Bouteille AS b ON b.Id_Bouteille = m.Id_Bouteille
            INNER JOIN Emplacement AS e ON e.Id_Emplacement = m.Id_Emplacement
            INNER JOIN Zone AS z ON z.Id_Zone = e.Id_Zone
            LEFT JOIN Region AS r ON r.Id_Region = b.Id_Region
            LEFT JOIN classifie AS c ON c.Id_Bouteille = b.Id_Bouteille
            LEFT JOIN Type AS t ON t.Id_Type = c.Id_Type
            LEFT JOIN (
                SELECT c3.Id_Bouteille,
                       GROUP_CONCAT(c3.Id_Type ORDER BY c3.Id_Type) AS TypesIds
                FROM classifie AS c3
                GROUP BY c3.Id_Bouteille
            ) AS typesBouteille ON typesBouteille.Id_Bouteille = b.Id_Bouteille
            GROUP BY e.Id_Emplacement, z.nom, e.rangee, e.colonne, e.capacite_max,
                     b.nom, b.description, b.prix, b.Id_Region, r.nom, typesBouteille.TypesIds
            ORDER BY z.nom, e.rangee, e.colonne, b.nom;
            """;

        List<BouteilleStock> stocks = new List<BouteilleStock>();

        using (MySqlConnection connexion = DatabaseConnection.Create())
        {
            connexion.Open();

            using (MySqlCommand commande = new MySqlCommand(sql, connexion))
            using (MySqlDataReader lecteur = commande.ExecuteReader())
            {
                while (lecteur.Read())
                {
                    BouteilleStock stock = new BouteilleStock
                    {
                        IdBouteilleReference = Convert.ToInt32(lecteur["IdBouteilleReference"]),
                        IdEmplacement = Convert.ToInt32(lecteur["IdEmplacement"]),
                        Zone = lecteur["Zone"].ToString() ?? "",
                        Rangee = Convert.ToInt32(lecteur["Rangee"]),
                        Colonne = Convert.ToInt32(lecteur["Colonne"]),
                        CapaciteMax = Convert.ToInt32(lecteur["CapaciteMax"]),
                        Nom = lecteur["Nom"].ToString() ?? "",
                        Region = lecteur["Region"].ToString() ?? "",
                        Types = lecteur["Types"].ToString() ?? "",
                        Quantite = Convert.ToInt32(lecteur["Quantite"])
                    };

                    stocks.Add(stock);
                }
            }
        }

        return stocks;
    }

    public void EntrerBouteilles(int idBouteilleReference, int idEmplacement, int quantite, int idUtilisateur)
    {
        if (quantite <= 0)
        {
            throw new ArgumentException("La quantité doit être supérieure à zéro.", nameof(quantite));
        }

        using (MySqlConnection connexion = DatabaseConnection.Create())
        {
            connexion.Open();
            using (MySqlTransaction transaction = connexion.BeginTransaction())
            {
                try
                {
                    string sqlCapacite = """
                        SELECT capacite_max
                        FROM Emplacement
                        WHERE Id_Emplacement = @idEmplacement
                        FOR UPDATE;
                        """;

                    int capaciteMax;
                    using (MySqlCommand commande = new MySqlCommand(sqlCapacite, connexion, transaction))
                    {
                        commande.Parameters.AddWithValue("@idEmplacement", idEmplacement);
                        object? resultat = commande.ExecuteScalar();
                        if (resultat == null || resultat == DBNull.Value)
                        {
                            throw new InvalidOperationException("L'emplacement sélectionné n'existe pas.");
                        }

                        capaciteMax = Convert.ToInt32(resultat);
                    }

                    string sqlOccupation = """
                        SELECT COUNT(DISTINCT Id_Bouteille)
                        FROM Mouvement
                        WHERE Id_Emplacement = @idEmplacement;
                        """;

                    int occupation;
                    using (MySqlCommand commande = new MySqlCommand(sqlOccupation, connexion, transaction))
                    {
                        commande.Parameters.AddWithValue("@idEmplacement", idEmplacement);
                        occupation = Convert.ToInt32(commande.ExecuteScalar());
                    }

                    if (occupation + quantite > capaciteMax)
                    {
                        throw new InvalidOperationException(
                            $"Capacité dépassée : il reste {capaciteMax - occupation} place(s) dans cet emplacement.");
                    }

                    string nom;
                    string? description;
                    object prix;
                    int idRegion;

                    string sqlBouteille = """
                        SELECT nom, description, prix, Id_Region
                        FROM Bouteille
                        WHERE Id_Bouteille = @idBouteille;
                        """;

                    using (MySqlCommand commande = new MySqlCommand(sqlBouteille, connexion, transaction))
                    {
                        commande.Parameters.AddWithValue("@idBouteille", idBouteilleReference);
                        using (MySqlDataReader lecteur = commande.ExecuteReader())
                        {
                            if (!lecteur.Read())
                            {
                                throw new InvalidOperationException("Le vin sélectionné n'existe pas.");
                            }

                            nom = lecteur["nom"].ToString() ?? "";
                            description = lecteur["description"] == DBNull.Value
                                ? null
                                : lecteur["description"].ToString();
                            prix = lecteur["prix"] == DBNull.Value ? DBNull.Value : lecteur["prix"];
                            idRegion = Convert.ToInt32(lecteur["Id_Region"]);
                        }
                    }

                    List<int> types = new List<int>();
                    string sqlTypes = "SELECT Id_Type FROM classifie WHERE Id_Bouteille = @idBouteille;";
                    using (MySqlCommand commande = new MySqlCommand(sqlTypes, connexion, transaction))
                    {
                        commande.Parameters.AddWithValue("@idBouteille", idBouteilleReference);
                        using (MySqlDataReader lecteur = commande.ExecuteReader())
                        {
                            while (lecteur.Read())
                            {
                                types.Add(Convert.ToInt32(lecteur["Id_Type"]));
                            }
                        }
                    }

                    for (int index = 0; index < quantite; index++)
                    {
                        string sqlAjouterBouteille = """
                            INSERT INTO Bouteille (code_barre, nom, description, prix, Id_Region)
                            VALUES (NULL, @nom, @description, @prix, @idRegion);
                            """;

                        long idNouvelleBouteille;
                        using (MySqlCommand commande = new MySqlCommand(sqlAjouterBouteille, connexion, transaction))
                        {
                            commande.Parameters.AddWithValue("@nom", nom);
                            commande.Parameters.AddWithValue("@description", (object?)description ?? DBNull.Value);
                            commande.Parameters.AddWithValue("@prix", prix);
                            commande.Parameters.AddWithValue("@idRegion", idRegion);
                            commande.ExecuteNonQuery();
                            idNouvelleBouteille = commande.LastInsertedId;
                        }

                        foreach (int idType in types)
                        {
                            string sqlClassifier = """
                                INSERT INTO classifie (Id_Type, Id_Bouteille)
                                VALUES (@idType, @idBouteille);
                                """;

                            using (MySqlCommand commande = new MySqlCommand(sqlClassifier, connexion, transaction))
                            {
                                commande.Parameters.AddWithValue("@idType", idType);
                                commande.Parameters.AddWithValue("@idBouteille", idNouvelleBouteille);
                                commande.ExecuteNonQuery();
                            }
                        }

                        string sqlMouvement = """
                            INSERT INTO Mouvement (Id_Utilisateur, Id_Emplacement, Id_Bouteille)
                            VALUES (@idUtilisateur, @idEmplacement, @idBouteille);
                            """;

                        using (MySqlCommand commande = new MySqlCommand(sqlMouvement, connexion, transaction))
                        {
                            commande.Parameters.AddWithValue("@idUtilisateur", idUtilisateur);
                            commande.Parameters.AddWithValue("@idEmplacement", idEmplacement);
                            commande.Parameters.AddWithValue("@idBouteille", idNouvelleBouteille);
                            commande.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }

    public void SortirBouteilles(int idBouteilleReference, int idEmplacement, int quantite)
    {
        if (quantite <= 0)
        {
            throw new ArgumentException("La quantité doit être supérieure à zéro.", nameof(quantite));
        }

        using (MySqlConnection connexion = DatabaseConnection.Create())
        {
            connexion.Open();
            using (MySqlTransaction transaction = connexion.BeginTransaction())
            {
                try
                {
                    string sqlBouteilles = """
                        SELECT DISTINCT stock.Id_Bouteille
                        FROM Mouvement AS m
                        INNER JOIN Bouteille AS stock ON stock.Id_Bouteille = m.Id_Bouteille
                        INNER JOIN Bouteille AS reference ON reference.Id_Bouteille = @idBouteilleReference
                        WHERE m.Id_Emplacement = @idEmplacement
                          AND stock.nom <=> reference.nom
                          AND stock.description <=> reference.description
                          AND stock.prix <=> reference.prix
                          AND stock.Id_Region = reference.Id_Region
                          AND COALESCE(
                              (SELECT GROUP_CONCAT(c1.Id_Type ORDER BY c1.Id_Type)
                               FROM classifie AS c1
                               WHERE c1.Id_Bouteille = stock.Id_Bouteille), '')
                              = COALESCE(
                              (SELECT GROUP_CONCAT(c2.Id_Type ORDER BY c2.Id_Type)
                               FROM classifie AS c2
                               WHERE c2.Id_Bouteille = reference.Id_Bouteille), '')
                        ORDER BY stock.Id_Bouteille;
                        """;

                    List<int> bouteilles = new List<int>();
                    using (MySqlCommand commande = new MySqlCommand(sqlBouteilles, connexion, transaction))
                    {
                        commande.Parameters.AddWithValue("@idBouteilleReference", idBouteilleReference);
                        commande.Parameters.AddWithValue("@idEmplacement", idEmplacement);
                        using (MySqlDataReader lecteur = commande.ExecuteReader())
                        {
                            while (lecteur.Read())
                            {
                                bouteilles.Add(Convert.ToInt32(lecteur["Id_Bouteille"]));
                            }
                        }
                    }

                    if (bouteilles.Count < quantite)
                    {
                        throw new InvalidOperationException(
                            $"La quantité demandée dépasse le stock disponible ({bouteilles.Count}).");
                    }

                    string sqlSupprimerMouvement = """
                        DELETE FROM Mouvement
                        WHERE Id_Emplacement = @idEmplacement
                          AND Id_Bouteille = @idBouteille;
                        """;

                    for (int index = 0; index < quantite; index++)
                    {
                        using (MySqlCommand commande = new MySqlCommand(sqlSupprimerMouvement, connexion, transaction))
                        {
                            commande.Parameters.AddWithValue("@idEmplacement", idEmplacement);
                            commande.Parameters.AddWithValue("@idBouteille", bouteilles[index]);
                            commande.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }

    /* -- -- */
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
