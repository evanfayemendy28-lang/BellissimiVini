using BellissimiVini.Models;
using BellissimiVini.model;
using BellissimiVini.viewmodel;
using System;
using System.Windows.Forms;

namespace BellissimiVini.view
{
    public partial class GestionBouteillesView : Form
    {
        private readonly BouteilleViewModel _viewModel;
        private readonly int _idUtilisateur;
        private BouteilleStock? _stockSelectionne;

        public GestionBouteillesView(BouteilleViewModel viewModel, int idUtilisateur)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _idUtilisateur = idUtilisateur;
            dgvBouteille.AutoGenerateColumns = true;
            dgvBouteille.AllowUserToAddRows = false;
            dgvBouteille.AllowUserToDeleteRows = false;
            dgvBouteille.ReadOnly = true;
            dgvBouteille.MultiSelect = false;
            dgvBouteille.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBouteille.RowHeadersVisible = false;
            dgvBouteille.SelectionChanged += dgvBouteille_SelectionChanged;
            Resize += (_, _) => RedimensionnerGrille();
            Load += (_, _) =>
            {
                ChargerDonnees();
                RedimensionnerGrille();
            };
        }

        private void RedimensionnerGrille()
        {
            dgvBouteille.Width = Math.Max(
                0,
                gbStock.Left - dgvBouteille.Left - 20);
        }

        private void cbVin_SelectedIndexChanged(object sender, EventArgs e)
        {
            MettreAJourEntreeActivable();
        }

        private void cbEmplacement_SelectedIndexChanged(object sender, EventArgs e)
        {
            MettreAJourEntreeActivable();
        }

        private void nudQuantite_ValueChanged(object sender, EventArgs e)
        {
            MettreAJourEntreeActivable();
            MettreAJourSortieActivable();
        }

        private void dgvBouteille_SelectionChanged(object? sender, EventArgs e)
        {
            _stockSelectionne = dgvBouteille.SelectedRows.Count > 0
                ? dgvBouteille.SelectedRows[0].DataBoundItem as BouteilleStock
                : null;
            MettreAJourSortieActivable();
        }

        private void btnEntree_Click(object sender, EventArgs e)
        {
            EnregistrerEntree();
        }

        private void btnSortie_Click(object sender, EventArgs e)
        {
            EnregistrerSortie();
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ChargerDonnees()
        {
            _viewModel.ChargerDonnees();

            cbVin.DataSource = null;
            cbVin.DisplayMember = "Nom";
            cbVin.ValueMember = "Id_Bouteille";
            cbVin.DataSource = _viewModel.Catalogue;

            cbEmplacement.Items.Clear();
            foreach (Emplacement emplacement in _viewModel.Emplacements)
            {
                string nomZone = _viewModel.Zones.Find(zone => zone.Id == emplacement.IdZone)?.Name ?? "Zone inconnue";
                cbEmplacement.Items.Add(
                    $"{nomZone} - rangée {emplacement.Range}, colonne {emplacement.Colonne}");
            }

            if (cbEmplacement.Items.Count > 0)
            {
                cbEmplacement.SelectedIndex = 0;
            }

            AfficherStocks();
            label1.Text = _viewModel.MessageStatut;
            MettreAJourEntreeActivable();
        }

        private void AfficherStocks()
        {
            _stockSelectionne = null;
            dgvBouteille.DataSource = null;
            dgvBouteille.DataSource = _viewModel.Stocks;
            dgvBouteille.ClearSelection();
            MettreAJourSortieActivable();
        }

        private void EnregistrerEntree()
        {
            if (cbVin.SelectedItem is not Bouteille bouteille
                || cbEmplacement.SelectedIndex < 0)
            {
                label1.Text = "Sélectionne un vin et un emplacement.";
                return;
            }

            Emplacement emplacement = _viewModel.Emplacements[cbEmplacement.SelectedIndex];
            if (_viewModel.EnregistrerEntree(
                bouteille.Id_Bouteille,
                emplacement.Id,
                Convert.ToInt32(nudQuantite.Value),
                _idUtilisateur))
            {
                AfficherStocks();
            }

            label1.Text = _viewModel.MessageStatut;
        }

        private void EnregistrerSortie()
        {
            if (_stockSelectionne == null)
            {
                label1.Text = "Sélectionne une ligne du stock pour enregistrer une sortie.";
                return;
            }

            if (_viewModel.EnregistrerSortie(
                _stockSelectionne.IdBouteilleReference,
                _stockSelectionne.IdEmplacement,
                Convert.ToInt32(nudQuantite.Value)))
            {
                AfficherStocks();
            }

            label1.Text = _viewModel.MessageStatut;
        }

        private void MettreAJourEntreeActivable()
        {
            btnEntree.Enabled = cbVin.SelectedItem != null
                && cbEmplacement.SelectedIndex >= 0;
        }

        private void MettreAJourSortieActivable()
        {
            btnSortie.Enabled = _stockSelectionne != null
                && nudQuantite.Value <= (_stockSelectionne?.Quantite ?? 0);
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
