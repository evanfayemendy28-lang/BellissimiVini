using BellissimiVini.model;
using BellissimiVini.Models;
using System;
using System.Collections.Generic;

namespace BellissimiVini.viewmodel
{
    public class EmplacementViewModel
    {
        private readonly EmplacementModel modeleEmplacement;
        private readonly ZoneModel modeleZone;
        public List<Zone> Zones { get; private set; } = new List<Zone>();
        public List<Emplacement> Emplacements { get; private set; } = new List<Emplacement>();
        public string MessageStatut { get; private set; } = string.Empty;

        public EmplacementViewModel(EmplacementModel emplacementModel, ZoneModel zoneModel)
        {
            modeleEmplacement = emplacementModel;
            modeleZone = zoneModel;
        }

        public void ChargerDonnees()
        {
            try
            {
                Zones = modeleZone.ChargerZones();
                Emplacements = modeleEmplacement.ChargerEmplacements();
                MessageStatut = Emplacements.Count + " emplacement(s).";

            }
            catch (Exception ex)
            {
                Zones = new List<Zone>();
                Emplacements = new List<Emplacement>();
                MessageStatut = $"Erreur lors du chargement des données : {ex.Message}";
            }
        }

        public int CompterBouteilles(Emplacement emplacement)
        {
            return modeleEmplacement.CompterBouteilles(emplacement);
        }

        public bool EnregistrerEmplacement(Emplacement emplacement)
        {
            if (emplacement.IdZone <= 0)
            {
                MessageStatut = "Veuillez sélectionner une zone.";
                return false;
            }
            if (emplacement.Range <= 0 || emplacement.Colonne <= 0 || emplacement.CapaciteMax <= 0)
            {
                MessageStatut = "La rangée, la colonne et la capacité doivent être supérieures à zéro.";
                return false;
            }

            bool existeDeja = Emplacements.Exists(item =>
                item.Id != emplacement.Id
                && item.IdZone == emplacement.IdZone
                && item.Range == emplacement.Range
                && item.Colonne == emplacement.Colonne);

            if (existeDeja)
            {
                MessageStatut = "Un emplacement avec la même zone, rangée et colonne existe déjà.";
                return false;
            }

            try
            {
                if (emplacement.Id != 0 && emplacement.CapaciteMax < CompterBouteilles(emplacement))
                {
                    MessageStatut = "La capacité ne peut pas être inférieure au nombre de bouteilles présentes.";
                    return false;
                }
                if (emplacement.Id == 0)
                {
                    modeleEmplacement.AjouterEmplacement(emplacement);
                }
                else
                {
                    modeleEmplacement.ModifierEmplacement(emplacement);
                }

                ChargerDonnees();
                MessageStatut = "Emplacement enregistré.";
                return true;
            }
            catch (Exception erreur)
            {
                MessageStatut = "Impossible d'enregistrer l'emplacement : " + erreur.Message;
                return false;
            }
        }

        public bool SupprimerEmplacement(Emplacement emplacement)
        {
            try
            {
                if (CompterBouteilles(emplacement) > 0)
                {
                    MessageStatut = "Impossible de supprimer un emplacement contenant des bouteilles.";
                    return false;
                }
                modeleEmplacement.SupprimerEmplacement(emplacement);
                ChargerDonnees();
                MessageStatut = "Emplacement supprimé.";
                return true;
            }
            catch (Exception erreur)
            {
                MessageStatut = "Impossible de supprimer l'emplacement : " + erreur.Message;
                return false;
            }
        }
    }
}
