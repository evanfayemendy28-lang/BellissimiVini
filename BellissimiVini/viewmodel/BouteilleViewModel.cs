using BellissimiVini.model;
using BellissimiVini.Models;
using System;
using System.Collections.Generic;

namespace BellissimiVini.viewmodel
{
    public class BouteilleViewModel
    {
        private readonly BouteilleModel modeleBouteille;
        private readonly EmplacementModel modeleEmplacement;
        private readonly ZoneModel modeleZone;

        public List<Bouteille> Catalogue { get; private set; } = new List<Bouteille>();
        public List<Emplacement> Emplacements { get; private set; } = new List<Emplacement>();
        public List<Zone> Zones { get; private set; } = new List<Zone>();
        public List<BouteilleStock> Stocks { get; private set; } = new List<BouteilleStock>();
        public string MessageStatut { get; private set; } = string.Empty;

        public BouteilleViewModel(BouteilleModel bouteilleModel, EmplacementModel emplacementModel, ZoneModel zoneModel)
        {
            modeleBouteille = bouteilleModel;
            modeleEmplacement = emplacementModel;
            modeleZone = zoneModel;
        }

        public void ChargerDonnees()
        {
            try
            {
                Catalogue = modeleBouteille.ChargerToutes()
                    .GroupBy(bouteille => new
                    {
                        bouteille.Nom,
                        bouteille.Description,
                        bouteille.Prix,
                        bouteille.Region,
                        bouteille.Types
                    })
                    .Select(groupe => groupe.First())
                    .ToList();

                Emplacements = modeleEmplacement.ChargerEmplacements();
                Zones = modeleZone.ChargerZones();
                Stocks = modeleBouteille.ChargerStocks();
                MessageStatut = Stocks.Count + " ligne(s) de stock.";
            }
            catch (Exception erreur)
            {
                Catalogue = new List<Bouteille>();
                Emplacements = new List<Emplacement>();
                Zones = new List<Zone>();
                Stocks = new List<BouteilleStock>();
                MessageStatut = "Impossible de charger le stock de la cave : " + erreur.Message;
            }
        }

        public bool EnregistrerEntree(int idBouteille, int idEmplacement, int quantite, int idUtilisateur)
        {
            try
            {
                modeleBouteille.EntrerBouteilles(idBouteille, idEmplacement, quantite, idUtilisateur);
                ChargerDonnees();
                MessageStatut = "Entrée enregistrée avec succès.";
                return true;

            }
            catch (Exception erreur)
            {
                MessageStatut = "Impossible d'enregistrer l'entrée : " + erreur.Message;
                return false;
            }
        }

        public bool EnregistrerSortie(int idBouteille, int idEmplacement, int quantite)
        {
            try
            {
                modeleBouteille.SortirBouteilles(idBouteille, idEmplacement, quantite);
                ChargerDonnees();
                MessageStatut = quantite + " bouteille(s) sortie(s) du stock.";
                return true;
            }
            catch (Exception erreur)
            {
                MessageStatut = "Impossible d'enregistrer la sortie : " + erreur.Message;
                return false;
            }
        }
    }
}
