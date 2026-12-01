using System;

namespace Bibliotheque
{
    /// <summary>
    /// Représente l'emprunt d'un livre par un membre.
    /// Fait le lien entre un Livre et un Membre.
    /// </summary>
    public class Emprunt
    {
        public Livre Livre { get; }
        public Membre Membre { get; }
        public DateTime DateEmprunt { get; }

        // null tant que le livre n'a pas été rendu
        public DateTime? DateRetour { get; private set; }

        // Un emprunt est "en cours" tant qu'il n'a pas de date de retour
        public bool EstEnCours => DateRetour == null;

        public Emprunt(Livre livre, Membre membre)
        {
            Livre = livre;
            Membre = membre;
            DateEmprunt = DateTime.Now;
        }

        // Clôture l'emprunt en enregistrant la date de retour
        public void Cloturer()
        {
            DateRetour = DateTime.Now;
        }

        public override string ToString()
        {
            string retour = EstEnCours ? "en cours" : $"rendu le {DateRetour:dd/MM/yyyy}";
            return $"{Livre.Titre} -> {Membre.Nom} (emprunté le {DateEmprunt:dd/MM/yyyy}, {retour})";
        }
    }
}
