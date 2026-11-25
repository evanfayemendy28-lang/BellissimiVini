using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace BellissimiVini.Models
{
    public static class DatabaseConnection
    {
        private const string ConnectionString =
        "Server=172.16.119.142;" +
        "Port=3306;" +
        "Database=vin;" +
        "Uid=application;" +
        "Pwd=motdepasse;";

        public static MySqlConnection Create() => new(ConnectionString);
    }
}
