using BellissimiVini.Models;
using BellissimiVini.viewmodel;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BellissimiVini.view
{
    public partial class GestionCaveView : Form
    {
        private readonly EmplacementViewModel _viewModel;
        private readonly BouteilleViewModel _bouteilleViewModel;
        private List<Emplacement> _emplacements = new List<Emplacement>();
        private List<Zone> _zones = new List<Zone>();
        private int _idEmplacementSelectionne;
        private readonly int _idUtilisateur;
        public GestionCaveView(EmplacementViewModel viewModel, BouteilleViewModel bouteilleViewModel, int idUtilisateur)
        {
            InitializeComponent();
            ConfigurerColonnes();
            _viewModel = viewModel;
            _bouteilleViewModel = bouteilleViewModel;
            _idUtilisateur = idUtilisateur;
            dgvEmplacement.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmplacement.MultiSelect = false;
            dgvEmplacement.RowHeadersVisible = false;
            dgvEmplacement.SelectionChanged += dgvEmplacement_SelectionChanged;
            nudRangee.Maximum = decimal.MaxValue;
            nudColonne.Maximum = decimal.MaxValue;
            nudCapacite.Maximum = decimal.MaxValue;
            Load += (_, _) => ChargerDonnees();
        }

        private void ConfigurerColonnes()
        {
            dgvEmplacement.Columns.Clear();
            dgvEmplacement.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmplacement.Columns.Add("colZone", "Zone");
            dgvEmplacement.Columns.Add("colRangee", "Rangée");
            dgvEmplacement.Columns.Add("colColonne", "Colonne");
            dgvEmplacement.Columns.Add("colBouteilles", "Bouteilles");
            dgvEmplacement.Columns.Add("colCapacite", "Capacité");
        }

        private void btnGestionBouteilles_Click(object sender, EventArgs e)
        {
            OuvrirGestionBouteilles();
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            NouvelEmplacement();
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            EnregistrerEmplacement();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            SupprimerEmplacement();
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ChargerDonnees()
        {
            _viewModel.ChargerDonnees();
            _zones = _viewModel.Zones;
            _emplacements = _viewModel.Emplacements;

            cbZone.DataSource = null;
            cbZone.DisplayMember = "Name";
            cbZone.ValueMember = "Id";
            cbZone.DataSource = _zones;

            AfficherEmplacements();
            lblMessage.Text = _viewModel.MessageStatut;
        }

        private void AfficherEmplacements()
        {
            _idEmplacementSelectionne = 0;
            dgvEmplacement.Rows.Clear();

            foreach (Emplacement emplacement in _emplacements)
            {
                string nomZone = _zones.FirstOrDefault(zone => zone.Id == emplacement.IdZone)?.Name ?? "Zone inconnue";
                int nombreBouteilles = _viewModel.CompterBouteilles(emplacement);
                int index = dgvEmplacement.Rows.Add(
                    nomZone,
                    emplacement.Range,
                    emplacement.Colonne,
                    nombreBouteilles,
                    emplacement.CapaciteMax);
                dgvEmplacement.Rows[index].Tag = emplacement;
            }

            dgvEmplacement.ClearSelection();
        }

        private void dgvEmplacement_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvEmplacement.SelectedRows.Count == 0
                || dgvEmplacement.SelectedRows[0].Tag is not Emplacement emplacement)
            {
                return;
            }

            _idEmplacementSelectionne = emplacement.Id;
            cbZone.SelectedValue = emplacement.IdZone;
            nudRangee.Value = emplacement.Range;
            nudColonne.Value = emplacement.Colonne;
            nudCapacite.Value = emplacement.CapaciteMax;
            lblMessage.Text = "Emplacement sélectionné pour modification.";
        }

        private void NouvelEmplacement()
        {
            _idEmplacementSelectionne = 0;
            dgvEmplacement.ClearSelection();
            nudRangee.Value = 1;
            nudColonne.Value = 1;
            nudCapacite.Value = 1;
            lblMessage.Text = "Saisis les détails du nouvel emplacement.";
        }

        private void EnregistrerEmplacement()
        {
            if (cbZone.SelectedValue == null)
            {
                lblMessage.Text = "Aucune zone n'est disponible.";
                return;
            }

            Emplacement emplacementEnCours = new Emplacement
            {
                Id = _idEmplacementSelectionne,
                IdZone = Convert.ToInt32(cbZone.SelectedValue),
                Range = Convert.ToInt32(nudRangee.Value),
                Colonne = Convert.ToInt32(nudColonne.Value),
                CapaciteMax = Convert.ToInt32(nudCapacite.Value)
            };

            if (_viewModel.EnregistrerEmplacement(emplacementEnCours))
            {
                _emplacements = _viewModel.Emplacements;
                _zones = _viewModel.Zones;
                AfficherEmplacements();
                NouvelEmplacement();
            }
            lblMessage.Text = _viewModel.MessageStatut;
        }

        private void SupprimerEmplacement()
        {
            if (_idEmplacementSelectionne == 0)
            {
                lblMessage.Text = "Aucun emplacement sélectionné pour la suppression.";
                return;
            }

            Emplacement? emplacement = _emplacements.FirstOrDefault(e => e.Id == _idEmplacementSelectionne);

            if (emplacement == null)
            {
                ChargerDonnees();
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Es-tu sûr de vouloir supprimer cet emplacement ?",
                "Confirmation de suppression",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            if (_viewModel.SupprimerEmplacement(emplacement))
            {
                _emplacements = _viewModel.Emplacements;
                _zones = _viewModel.Zones;
                AfficherEmplacements();
                NouvelEmplacement();
            }
            lblMessage.Text = _viewModel.MessageStatut;
        }

        private void OuvrirGestionBouteilles()
        {
            using var gestionBouteillesView = new GestionBouteillesView(_bouteilleViewModel, _idUtilisateur);
            gestionBouteillesView.FormClosed += (_, _) =>
            {
                Show();
                Activate();
            };
            gestionBouteillesView.Show(this);
            ChargerDonnees();
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
