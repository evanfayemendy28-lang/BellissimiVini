using BellissimiVini.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BellissimiVini.model
{
    public class StatistiqueModel
    {
        public int GetNombreBouteilles()
        {
            string sql = "SELECT COUNT(*) FROM Bouteille;";

            using (MySqlConnection connection = DatabaseConnection.Create())
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand(sql, connection))
                {
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public decimal GetValeurTotale()
        {
            string sql = "SELECT COALESCE(SUM(prix), 0) FROM Bouteille;";

            using (MySqlConnection connection = DatabaseConnection.Create())
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand(sql, connection))
                {
                    return Convert.ToDecimal(command.ExecuteScalar());
                }
            }
        }

        public List<StatistiqueLigne> GetBouteillesParRegion()
        {
            string sql = """
            SELECT Region.nom AS nom, COUNT(*) AS nombre
            FROM Bouteille
            INNER JOIN Region ON Bouteille.Id_Region = Region.Id_Region
            GROUP BY Region.Id_Region, Region.nom
            ORDER BY nombre DESC;
            """;

            return LireRepartition(sql);
        }

        public List<StatistiqueLigne> GetBouteillesParType()
        {
            string sql = """
            SELECT Type.nom AS nom, COUNT(DISTINCT Bouteille.Id_Bouteille) AS nombre
            FROM Bouteille
            INNER JOIN classifie ON Bouteille.Id_Bouteille = classifie.Id_Bouteille
            INNER JOIN Type ON classifie.Id_Type = Type.Id_Type
            GROUP BY Type.Id_Type, Type.nom
            ORDER BY nombre DESC;
            """;

            return LireRepartition(sql);
        }

        private List<StatistiqueLigne> LireRepartition(string sql)
        {
            List<StatistiqueLigne> lignes = new List<StatistiqueLigne>();

            using (MySqlConnection connection = DatabaseConnection.Create())
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(sql, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        StatistiqueLigne ligne = new StatistiqueLigne();
                        ligne.Nom = reader["nom"].ToString() ?? "";
                        ligne.Nombre = Convert.ToInt32(reader["nombre"]);
                        lignes.Add(ligne);
                    }
                }
            }

            return lignes;
        }
    }
}
