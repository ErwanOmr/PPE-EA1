using System;
using System.Collections.Generic;
using System.Linq;

namespace Bibliotheque
{
    /// <summary>
    /// Classe centrale : contient les listes de livres, membres et emprunts
    /// et toutes les opérations (ajouter, emprunter, retourner).
    /// Les erreurs sont signalées par des exceptions, affichées ensuite par le menu.
    /// </summary>
    public class GestionBibliotheque
    {
        private readonly List<Livre> _livres = new List<Livre>();
        private readonly List<Membre> _membres = new List<Membre>();
        private readonly List<Emprunt> _emprunts = new List<Emprunt>();

        // Compteurs pour générer des identifiants uniques
        private int _prochainIdLivre = 1;
        private int _prochainIdMembre = 1;

        // ---------- LIVRES ----------

        public Livre AjouterLivre(string titre, string auteur)
        {
            // Vérification des saisies vides
            if (string.IsNullOrWhiteSpace(titre) || string.IsNullOrWhiteSpace(auteur))
                throw new ArgumentException("Le titre et l'auteur sont obligatoires.");

            Livre livre = new Livre(_prochainIdLivre++, titre.Trim(), auteur.Trim());
            _livres.Add(livre);
            return livre;
        }

        public List<Livre> ListerLivres()
        {
            return _livres;
        }

        // ---------- MEMBRES ----------

        public Membre AjouterMembre(string nom)
        {
            if (string.IsNullOrWhiteSpace(nom))
                throw new ArgumentException("Le nom du membre est obligatoire.");

            Membre membre = new Membre(_prochainIdMembre++, nom.Trim());
            _membres.Add(membre);
            return membre;
        }

        public List<Membre> ListerMembres()
        {
            return _membres;
        }

        // ---------- EMPRUNTS ----------

        public Emprunt EmprunterLivre(int idLivre, int idMembre)
        {
            Livre livre = TrouverLivre(idLivre);
            Membre membre = TrouverMembre(idMembre);

            // Cas d'erreur principal du sujet : livre déjà emprunté
            if (!livre.EstDisponible)
                throw new InvalidOperationException($"Le livre \"{livre.Titre}\" est déjà emprunté.");

            Emprunt emprunt = new Emprunt(livre, membre);
            livre.EstDisponible = false;
            _emprunts.Add(emprunt);
            return emprunt;
        }

        public Emprunt RetournerLivre(int idLivre)
        {
            Livre livre = TrouverLivre(idLivre);

            // On cherche l'emprunt en cours pour ce livre
            Emprunt emprunt = _emprunts.FirstOrDefault(e => e.Livre == livre && e.EstEnCours);

            // Cas d'erreur : on ne peut pas rendre un livre qui n'est pas emprunté
            if (emprunt == null)
                throw new InvalidOperationException($"Le livre \"{livre.Titre}\" n'est pas emprunté.");

            emprunt.Cloturer();
            livre.EstDisponible = true;
            return emprunt;
        }

        public List<Emprunt> ListerEmpruntsEnCours()
        {
            return _emprunts.Where(e => e.EstEnCours).ToList();
        }

        // ---------- RECHERCHES (méthodes internes) ----------

        private Livre TrouverLivre(int id)
        {
            Livre livre = _livres.FirstOrDefault(l => l.Id == id);
            if (livre == null)
                throw new KeyNotFoundException($"Aucun livre avec l'identifiant {id}.");
            return livre;
        }

        private Membre TrouverMembre(int id)
        {
            Membre membre = _membres.FirstOrDefault(m => m.Id == id);
            if (membre == null)
                throw new KeyNotFoundException($"Aucun membre avec l'identifiant {id}.");
            return membre;
        }
    }
}
