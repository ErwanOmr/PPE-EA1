namespace Bibliotheque
{
    /// <summary>
    /// Représente un livre de la bibliothèque.
    /// </summary>
    public class Livre
    {
        // Identifiant unique du livre (attribué automatiquement par la bibliothèque)
        public int Id { get; }

        public string Titre { get; }
        public string Auteur { get; }

        // true = le livre est en rayon, false = il est actuellement emprunté
        public bool EstDisponible { get; set; }

        public Livre(int id, string titre, string auteur)
        {
            Id = id;
            Titre = titre;
            Auteur = auteur;
            EstDisponible = true; // un nouveau livre est disponible par défaut
        }

        // Affichage lisible d'un livre dans la console
        public override string ToString()
        {
            string etat = EstDisponible ? "Disponible" : "Emprunté";
            return $"[{Id}] {Titre} - {Auteur} ({etat})";
        }
    }
}
