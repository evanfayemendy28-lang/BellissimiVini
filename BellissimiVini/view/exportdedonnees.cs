using BellissimiVini.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BellissimiVini.view
{
    public partial class Exportdedonnees : Form
    {
        private readonly BellissimiVini.Models.BouteilleCsv modeleCsv = new();

        public Exportdedonnees()
        {
            InitializeComponent();
            DoubleBuffered = true;
            BackColor = Color.FromArgb(64, 20, 32);
            BackgroundImageLayout = ImageLayout.Stretch;
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            string cheminImage = Path.Combine(
            Application.StartupPath,
            "Images",
            "fond-bordeaux.png");

            pictureBox1.Image = Image.FromFile(cheminImage);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.SendToBack();
        }

        private void btn_retour_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btn_quitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_import_Click(object sender, EventArgs e)
        {
            openFileDialog1.FileName = "";
            openFileDialog1.Filter = "Fichiers CSV (*.csv)|*.csv";
            openFileDialog1.Title = "Sélectionner un fichier CSV";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Le modèle renvoie le nombre d’ajouts et remplit le compteur de doublons.
                    int nombreDoublons;
                    int nombreAjouts = modeleCsv.Importer(openFileDialog1.FileName, out nombreDoublons);
                    MessageBox.Show(this,
                        $"{nombreAjouts} bouteille(s) importée(s).\n{nombreDoublons} doublon(s) ignoré(s).",
                        "Import CSV");
                }
                catch (Exception erreur)
                {
                    MessageBox.Show(this, erreur.Message, "Échec de l’import CSV",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        
        }
        private void btn_export_Click(object sender, EventArgs e)
        {
            using SaveFileDialog dialogue = new()
            {
                Filter = "Fichiers CSV (*.csv)|*.csv",
                DefaultExt = "csv",
                FileName = "bouteilles.csv",
                Title = "Exporter les bouteilles"
            };

            // On lance l’export seulement après la confirmation du nom et de l’emplacement.
            if (dialogue.ShowDialog(this) == DialogResult.OK)
                ExecuterCsv(() => modeleCsv.Exporter(dialogue.FileName), "exportée");
        }

        // Affiche le résultat de l’export ou le message de l’erreur rencontrée.
        private void ExecuterCsv(Func<int> operation, string action)
        {
            try
            {
                int nombre = operation();
                MessageBox.Show(this, $"{nombre} bouteille(s) {action}(s).", "CSV");
            }
            catch (Exception erreur)
            {
                MessageBox.Show(this, erreur.Message, "Échec de l’opération CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
