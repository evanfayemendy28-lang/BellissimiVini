using BellissimiVini.viewmodel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BellissimiVini.view
{
    public partial class StatistiqueView : Form
    {
        private readonly StatistiqueViewModel viewModel;

        public StatistiqueView(StatistiqueViewModel statistiqueViewModel)
        {
            BackgroundImageLayout = ImageLayout.Zoom;
            InitializeComponent();
            viewModel = statistiqueViewModel;
            Resize += (_, _) => RedimensionnerMiseEnPage();
            RedimensionnerMiseEnPage();
            Load += btnActualiser_Click;
        }

        private void RedimensionnerMiseEnPage()
        {
            const int marge = 24;
            const int espace = 20;
            const int hautGrilles = 167;
            const int margeBasse = 74;

            int largeurGrille = Math.Max(0, (ClientSize.Width - (marge * 2) - espace) / 2);
            int hauteurGrille = Math.Max(0, ClientSize.Height - hautGrilles - margeBasse);
            int positionGrilleDroite = marge + largeurGrille + espace;

            dgvRegions.SetBounds(marge, hautGrilles, largeurGrille, hauteurGrille);
            dgvTypes.SetBounds(positionGrilleDroite, hautGrilles, largeurGrille, hauteurGrille);
            lblValeurTotale.Left = positionGrilleDroite;
            lblType.Left = positionGrilleDroite;

            int positionBoutons = ClientSize.Height - btnRetour.Height - 15;
            btnQuitter.Top = positionBoutons;
            btnRetour.Top = positionBoutons;
            btnActualiser.Location = new Point(btnRetour.Right + 17, positionBoutons);
        }

        private void btnActualiser_Click(object? sender, EventArgs e)
        {
            viewModel.ChargerStatistique();

            lblNbBouteilles.Text = "Nombre de bouteilles : " + viewModel.NbBouteilles;
            lblValeurTotale.Text = "Valeur totale : " + viewModel.ValeurTotale.ToString("C2");

            dgvRegions.DataSource = null;
            dgvRegions.DataSource = viewModel.BouteillesParRegion;

            dgvTypes.DataSource = null;
            dgvTypes.DataSource = viewModel.BouteillesParType;

            if (viewModel.MessageStatut != "")
            {
                MessageBox.Show(viewModel.MessageStatut, "Erreur de chargement");
            }
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
