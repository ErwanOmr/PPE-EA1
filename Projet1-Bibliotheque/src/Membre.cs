namespace Bibliotheque
{
    /// <summary>
    /// Représente un membre (adhérent) de l'association.
    /// </summary>
    public class Membre
    {
        public int Id { get; }
        public string Nom { get; }

        public Membre(int id, string nom)
        {
            Id = id;
            Nom = nom;
        }

        public override string ToString()
        {
            return $"[{Id}] {Nom}";
        }
    }
}
