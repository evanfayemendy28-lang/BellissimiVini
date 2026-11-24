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
        public Exportdedonnees()
        {
            BackgroundImageLayout = ImageLayout.Zoom;
            InitializeComponent();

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
                string chemin = openFileDialog1.FileName;

                MessageBox.Show("Fichier sélectionné : " + chemin);
            }
        
        }
    }
}
