using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient; 

namespace BellissimiVini
{
    
    public partial class Model : Form
    {
        public Model()
        {
            InitializeComponent();
        }
        public MySqlConnection Connection()
        {
            string connexionstring =
                "Server=192.168.56.10;" +
                "Port=3306;" +
                "Database=test;" +
                "Uid=application;" +
                "Pwd=motdepasse;";

            return new MySqlConnection(connexionstring);

        }
        public class User
        {
            public string username { get; set; } = "";
            public string password { get; set; } = "";
            public int id { get; set; }
        }

        public class Role
        {
            public string description { get; set; } = "";
            public string name { get; set; } = "";
            public int id { get; set; }
        }

        public class Connexion
        {
            public int id { get; set; }
            public DateBoldEventArgs date { get; set; } 
        }

        public class Mouvement
        {
            public int id { get; set; }
            public DateBoldEventArgs date { get; set; } 
        }

        public class Bouteille
        {
            public int id { get; set; }
            public string name { get; set; } = "";
            public string description { get; set; } = "";
            public decimal price { get; set; }
            public string code { get; set; } = "";

        }

        public class Type
        {
            public int id { get; set; }
            public string name { get; set; } = "";
            public string description { get; set; } = "";
        }

        public class Regions
        {
            public int id { get; set; }
            public string name { get; set; } = "";

        }

        public class Emplacement
        {
            public int id { get; set; }
            public int range { get; set; }
            public int colonne { get; set; }
            public int capacite_max { get; set; }
        }

        public class Zone
        {
            public int id { get; set; }
            public string name { get; set; } = "";
        }

        private void Model_Load(object? sender, EventArgs e)
        {
        }
    }
}
