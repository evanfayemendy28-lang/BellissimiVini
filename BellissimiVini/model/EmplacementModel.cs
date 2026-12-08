using BellissimiVini.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace BellissimiVini.model
{
    public class EmplacementModel
    {
        public List<Emplacement> ChargerEmplacements()
        {
            string sql = """
                SELECT Id_Emplacement, Id_Zone, rangee, colonne, capacite_max
                FROM Emplacement
                ORDER BY Id_Zone, rangee, colonne;
                """;

            List<Emplacement> emplacements = new List<Emplacement>();

            using (MySqlConnection connection = DatabaseConnection.Create())
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(sql, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Emplacement emplacement = new Emplacement
                        {
                            Id = Convert.ToInt32(reader["Id_Emplacement"]),
                            IdZone = Convert.ToInt32(reader["Id_Zone"]),
                            Range = Convert.ToInt32(reader["rangee"]),
                            Colonne = Convert.ToInt32(reader["colonne"]),
                            CapaciteMax = Convert.ToInt32(reader["capacite_max"])
                        };

                        emplacements.Add(emplacement);
                    }
                }
            }

            return emplacements;
        }

        public int CompterBouteilles(Emplacement emplacement)
        {
            string sql = """
                SELECT COUNT(DISTINCT Id_Bouteille)
                FROM Mouvement
                WHERE Id_Emplacement = @idEmplacement;
                """;

            using (MySqlConnection connection = DatabaseConnection.Create())
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@idEmplacement", emplacement.Id);
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public void AjouterEmplacement(Emplacement emplacement)
        {
            string sql = """
                INSERT INTO Emplacement (rangee, colonne, capacite_max, Id_Zone)
                VALUES (@rangee, @colonne, @capaciteMax, @idZone);
                """;

            using (MySqlConnection connection = DatabaseConnection.Create())
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@rangee", emplacement.Range);
                    command.Parameters.AddWithValue("@colonne", emplacement.Colonne);
                    command.Parameters.AddWithValue("@capaciteMax", emplacement.CapaciteMax);
                    command.Parameters.AddWithValue("@idZone", emplacement.IdZone);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void ModifierEmplacement(Emplacement emplacement)
        {
            string sql = """
                UPDATE Emplacement
                SET rangee = @rangee,
                    colonne = @colonne,
                    capacite_max = @capaciteMax,
                    Id_Zone = @idZone
                WHERE Id_Emplacement = @idEmplacement;
                """;

            using (MySqlConnection connection = DatabaseConnection.Create())
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@rangee", emplacement.Range);
                    command.Parameters.AddWithValue("@colonne", emplacement.Colonne);
                    command.Parameters.AddWithValue("@capaciteMax", emplacement.CapaciteMax);
                    command.Parameters.AddWithValue("@idZone", emplacement.IdZone);
                    command.Parameters.AddWithValue("@idEmplacement", emplacement.Id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void SupprimerEmplacement(Emplacement emplacement)
        {
            string sql = """
                DELETE FROM Emplacement
                WHERE Id_Emplacement = @idEmplacement
                  AND NOT EXISTS (
                      SELECT 1
                      FROM Mouvement
                      WHERE Id_Emplacement = @idEmplacement
                  );
                """;

            using (MySqlConnection connection = DatabaseConnection.Create())
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@idEmplacement", emplacement.Id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
