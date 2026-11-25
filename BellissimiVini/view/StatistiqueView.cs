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
            Load += btnActualiser_Click;
        }

        private void btnActualiser_Click(object sender, EventArgs e)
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
    }
}
