using BellissimiVini.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace BellissimiVini.model
{
    public class ZoneModel
    {
        public List<Zone> ChargerZones()
        {
            string sql = "SELECT Id_Zone, nom FROM Zone ORDER BY nom;";
            List<Zone> zones = new List<Zone>();

            using (MySqlConnection connection = DatabaseConnection.Create())
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(sql, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Zone zone = new Zone
                        {
                            Id = Convert.ToInt32(reader["Id_Zone"]),
                            Name = reader["nom"].ToString() ?? ""
                        };

                        zones.Add(zone);
                    }
                }
            }

            return zones;
        }
    }
}
