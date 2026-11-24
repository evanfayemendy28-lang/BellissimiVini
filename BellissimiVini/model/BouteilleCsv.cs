using System.Globalization;
using System.Text;
using BellissimiVini.model;
using Microsoft.VisualBasic.FileIO;
using MySql.Data.MySqlClient;

namespace BellissimiVini.Models;

internal sealed class BouteilleCsv
{
    // L’export écrit cet en-tête et l’import attend les colonnes dans le même ordre.
    private static readonly string[] _colonnes =
    {
        "code_barre", "date_entree", "nom", "description", "prix", "Id_Region"
    };

    // La culture française utilise la virgule comme séparateur décimal.
    private static readonly CultureInfo _cultureCsv = CultureInfo.GetCultureInfo("fr-FR");
    private const string FormatDate = "yyyy-MM-dd";
    private const string SeparateurCsv = ";";

    public int Exporter(string chemin)
    {
        using MySqlConnection connexion = DatabaseConnection.Create();
        connexion.Open();
        using MySqlCommand commande = new MySqlCommand(
            "SELECT code_barre, date_entree, nom, description, prix, Id_Region " +
            "FROM Bouteille ORDER BY Id_Bouteille", connexion);
        using MySqlDataReader lecteur = commande.ExecuteReader();
        using StreamWriter fichier = new StreamWriter(chemin, false, new UTF8Encoding(true));
        fichier.WriteLine(string.Join(SeparateurCsv, _colonnes));

        // Chaque résultat de la requête correspond à une bouteille dans le CSV.
        int nombre = 0;
        while (lecteur.Read())
        {
            string[] champs = new string[_colonnes.Length];
            for (int index = 0; index < champs.Length; index++)
            {
                object valeur = lecteur.GetValue(index);
                string texte = "";
                if (valeur is DateTime date)
                {
                    texte = date.ToString(FormatDate, CultureInfo.InvariantCulture);
                }
                else if (valeur != DBNull.Value)
                {
                    texte = Convert.ToString(valeur, _cultureCsv) ?? "";
                }
                // Les guillemets protègent les points-virgules et les retours à la ligne.
                // Un guillemet dans le texte est représenté par deux guillemets dans le CSV.
                champs[index] = "\"" + texte.Replace("\"", "\"\"") + "\"";
            }

            fichier.WriteLine(string.Join(SeparateurCsv, champs));
            nombre++;
        }

        return nombre;
    }

    public int Importer(string chemin, out int nombreDoublons)
    {
        // Le paramètre out permet au formulaire de récupérer aussi le nombre de doublons.
        nombreDoublons = 0;
        // Le lecteur reconnaît les champs entre guillemets, même sur plusieurs lignes.
        using TextFieldParser fichier = new TextFieldParser(chemin, new UTF8Encoding(false, true))
        {
            HasFieldsEnclosedInQuotes = true,
            TrimWhiteSpace = false
        };
        fichier.SetDelimiters(SeparateurCsv);
        VerifierEntete(fichier.ReadFields());

        if (fichier.EndOfData)
        {
            return 0;
        }

        using MySqlConnection connexion = DatabaseConnection.Create();
        connexion.Open();
        // Si une ligne échoue, la fermeture de la transaction sans Commit annule les insertions.
        // Serializable protège la vérification des doublons lors d’imports simultanés
        // sur une table transactionnelle InnoDB. Un conflit peut faire échouer un import.
        using MySqlTransaction transaction = connexion.BeginTransaction(System.Data.IsolationLevel.Serializable);
        // NOT EXISTS autorise l’ajout seulement si aucune ligne ne possède les six valeurs.
        // <=> compare aussi les valeurs NULL. Les textes sont comparés exactement
        // (majuscules, accents et espaces), grâce à CAST AS BINARY.
        // L’export représente NULL et le texte vide par un champ vide :
        // COALESCE les considère donc comme équivalents lors de la comparaison.
        using MySqlCommand commande = new MySqlCommand(
            "INSERT INTO Bouteille (code_barre, date_entree, nom, description, prix, Id_Region) " +
            "SELECT @code, @date, @nom, @description, @prix, @region " +
            "WHERE NOT EXISTS (" +
            "SELECT 1 FROM Bouteille " +
            "WHERE CAST(COALESCE(code_barre, '') AS BINARY) = CAST(COALESCE(@code, '') AS BINARY) " +
            "AND date_entree <=> @date " +
            "AND CAST(COALESCE(nom, '') AS BINARY) = CAST(COALESCE(@nom, '') AS BINARY) " +
            "AND CAST(COALESCE(description, '') AS BINARY) = CAST(COALESCE(@description, '') AS BINARY) " +
            "AND prix <=> @prix " +
            "AND Id_Region <=> @region)", connexion, transaction);
        // On prépare la requête une seule fois, puis on change ses paramètres à chaque ligne.
        commande.Parameters.Add("@code", MySqlDbType.VarChar);
        commande.Parameters.Add("@date", MySqlDbType.Date);
        commande.Parameters.Add("@nom", MySqlDbType.VarChar);
        commande.Parameters.Add("@description", MySqlDbType.Text);
        commande.Parameters.Add("@prix", MySqlDbType.Decimal);
        commande.Parameters.Add("@region", MySqlDbType.Int32);

        int nombre = 0;
        while (!fichier.EndOfData)
        {
            long ligne = fichier.LineNumber;
            try
            {
                string[]? champs = fichier.ReadFields();
                if (champs == null || champs.Length != _colonnes.Length)
                {
                    throw new FormatException($"{_colonnes.Length} colonnes attendues.");
                }

                RemplirParametres(commande, champs);
                // MySQL renvoie 1 si une bouteille est ajoutée, ou 0 si elle existe déjà.
                int nombreAjouts = commande.ExecuteNonQuery();
                if (nombreAjouts == 0)
                {
                    nombreDoublons++;
                }
                else
                {
                    nombre++;
                }
            }
            catch (Exception erreur) when (erreur is FormatException or OverflowException
                or MalformedLineException or MySqlException)
            {
                throw new InvalidDataException($"Ligne CSV {ligne} : {erreur.Message}", erreur);
            }
        }

        // On enregistre toutes les bouteilles une fois la dernière ligne traitée.
        transaction.Commit();
        return nombre;
    }

    private static void VerifierEntete(string[]? entete)
    {
        string messageErreur = $"En-tête attendu : {string.Join(SeparateurCsv, _colonnes)}";
        if (entete == null || entete.Length != _colonnes.Length)
        {
            throw new FormatException(messageErreur);
        }

        for (int index = 0; index < _colonnes.Length; index++)
        {
            if (!string.Equals(entete[index], _colonnes[index], StringComparison.OrdinalIgnoreCase))
            {
                throw new FormatException(messageErreur);
            }
        }
    }

    private static void RemplirParametres(MySqlCommand commande, string[] champs)
    {
        // Le code-barres reste du texte pour garder ses éventuels zéros au début.
        commande.Parameters["@code"].Value = TexteOuNull(champs[0]);
        commande.Parameters["@nom"].Value = TexteOuNull(champs[2]);
        commande.Parameters["@description"].Value = TexteOuNull(champs[3]);

        // Pour les champs à convertir, NULL représente une valeur absente en base.
        string dateTexte = champs[1];
        object date = DBNull.Value;
        if (dateTexte.Length > 0)
        {
            date = DateTime.ParseExact(dateTexte, FormatDate, CultureInfo.InvariantCulture);
        }
        commande.Parameters["@date"].Value = date;

        string prixTexte = champs[4];
        object prix = DBNull.Value;
        if (prixTexte.Length > 0)
        {
            NumberStyles formatPrix = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            prix = decimal.Parse(prixTexte, formatPrix, _cultureCsv);
        }
        commande.Parameters["@prix"].Value = prix;

        string regionTexte = champs[5];
        object idRegion = DBNull.Value;
        if (regionTexte.Length > 0)
        {
            idRegion = int.Parse(regionTexte, NumberStyles.None, CultureInfo.InvariantCulture);
        }
        commande.Parameters["@region"].Value = idRegion;
    }

    // DBNull.Value transmet un NULL SQL lorsque le champ CSV est vide.
    private static object TexteOuNull(string texte)
    {
        if (texte.Length == 0)
        {
            return DBNull.Value;
        }

        return texte;
    }
}
