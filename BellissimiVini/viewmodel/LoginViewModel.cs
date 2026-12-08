using BellissimiVini.Models;

namespace BellissimiVini.ViewModels;

public class LoginViewModel
{
    private readonly UserModel modeleUtilisateur;

    public string NomUtilisateur { get; set; } = "";
    public string MotDePasse { get; set; } = "";
    public string Message { get; private set; } = "";
    public User? UtilisateurConnecte { get; private set; }

    public LoginViewModel(UserModel modeleUtilisateur)
    {
        this.modeleUtilisateur = modeleUtilisateur;
    }

    public void SeConnecter()
    {
        if (string.IsNullOrWhiteSpace(NomUtilisateur))
        {
            Message = "Saisis ton nom d’utilisateur.";
            UtilisateurConnecte = null;
            return;
        }

        if (string.IsNullOrWhiteSpace(MotDePasse))
        {
            Message = "Saisis ton mot de passe.";
            UtilisateurConnecte = null;
            return;
        }

        try
        {
            UtilisateurConnecte = modeleUtilisateur.Authenticate(
                NomUtilisateur.Trim(),
                MotDePasse);

            if (UtilisateurConnecte == null)
            {
                Message = "Nom d’utilisateur ou mot de passe incorrect.";
            }
            else
            {
                Message = "Connexion réussie. Bonjour " +
                    UtilisateurConnecte.email + ".";
                modeleUtilisateur.EnregistrerConnexion(UtilisateurConnecte.Id_Utilisateur);
            }
        }
        catch (Exception erreur)
        {
            UtilisateurConnecte = null;
            Message = "Erreur pendant la connexion : " + erreur.Message;
        }
    }

    public void SeDeconnecter()
    {
        UtilisateurConnecte = null;
        MotDePasse = string.Empty;
        NomUtilisateur = string.Empty;
        Message = string.Empty;
    }
}
