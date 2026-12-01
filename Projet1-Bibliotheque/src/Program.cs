using System;
using System.Collections.Generic;

namespace Bibliotheque
{
    /// <summary>
    /// Point d'entrée : affiche un menu console et appelle GestionBibliotheque.
    /// </summary>
    public class Program
    {
        // Instance unique de la bibliothèque utilisée par tout le programme
        private static readonly GestionBibliotheque biblio = new GestionBibliotheque();

        public static void Main(string[] args)
        {
            // Quelques données de départ pour pouvoir tester tout de suite
            biblio.AjouterLivre("Le Petit Prince", "Antoine de Saint-Exupéry");
            biblio.AjouterLivre("1984", "George Orwell");
            biblio.AjouterLivre("L'Étranger", "Albert Camus");
            biblio.AjouterMembre("Alice Martin");
            biblio.AjouterMembre("Bob Durand");

            bool continuer = true;
            while (continuer)
            {
                AfficherMenu();
                string choix = Console.ReadLine();
                Console.WriteLine();

                // try/catch : toute erreur métier est affichée sans faire planter le programme
                try
                {
                    switch (choix)
                    {
                        case "1": AjouterLivre(); break;
                        case "2": ListerLivres(); break;
                        case "3": AjouterMembre(); break;
                        case "4": ListerMembres(); break;
                        case "5": EmprunterLivre(); break;
                        case "6": RetournerLivre(); break;
                        case "7": ListerEmprunts(); break;
                        case "0": continuer = false; break;
                        default: AfficherErreur("Choix invalide."); break;
                    }
                }
                catch (Exception ex) when (ex is ArgumentException
                                        || ex is InvalidOperationException
                                        || ex is KeyNotFoundException)
                {
                    AfficherErreur(ex.Message);
                }

                Console.WriteLine();
            }

            Console.WriteLine("Au revoir !");
        }

        private static void AfficherMenu()
        {
            Console.WriteLine("===== BIBLIOTHÈQUE ASSOCIATIVE =====");
            Console.WriteLine("1. Ajouter un livre");
            Console.WriteLine("2. Lister les livres");
            Console.WriteLine("3. Ajouter un membre");
            Console.WriteLine("4. Lister les membres");
            Console.WriteLine("5. Emprunter un livre");
            Console.WriteLine("6. Retourner un livre");
            Console.WriteLine("7. Lister les emprunts en cours");
            Console.WriteLine("0. Quitter");
            Console.Write("Votre choix : ");
        }

        private static void AjouterLivre()
        {
            Console.Write("Titre : ");
            string titre = Console.ReadLine();
            Console.Write("Auteur : ");
            string auteur = Console.ReadLine();

            Livre livre = biblio.AjouterLivre(titre, auteur);
            Console.WriteLine($"Livre ajouté : {livre}");
        }

        private static void ListerLivres()
        {
            List<Livre> livres = biblio.ListerLivres();
            if (livres.Count == 0)
            {
                Console.WriteLine("Aucun livre enregistré.");
                return;
            }
            foreach (Livre livre in livres)
                Console.WriteLine(livre);
        }

        private static void AjouterMembre()
        {
            Console.Write("Nom du membre : ");
            string nom = Console.ReadLine();

            Membre membre = biblio.AjouterMembre(nom);
            Console.WriteLine($"Membre ajouté : {membre}");
        }

        private static void ListerMembres()
        {
            List<Membre> membres = biblio.ListerMembres();
            if (membres.Count == 0)
            {
                Console.WriteLine("Aucun membre enregistré.");
                return;
            }
            foreach (Membre membre in membres)
                Console.WriteLine(membre);
        }

        private static void EmprunterLivre()
        {
            int idLivre = LireEntier("Id du livre : ");
            int idMembre = LireEntier("Id du membre : ");

            Emprunt emprunt = biblio.EmprunterLivre(idLivre, idMembre);
            Console.WriteLine($"Emprunt enregistré : {emprunt}");
        }

        private static void RetournerLivre()
        {
            int idLivre = LireEntier("Id du livre à retourner : ");

            Emprunt emprunt = biblio.RetournerLivre(idLivre);
            Console.WriteLine($"Retour enregistré : {emprunt}");
        }

        private static void ListerEmprunts()
        {
            List<Emprunt> emprunts = biblio.ListerEmpruntsEnCours();
            if (emprunts.Count == 0)
            {
                Console.WriteLine("Aucun emprunt en cours.");
                return;
            }
            foreach (Emprunt emprunt in emprunts)
                Console.WriteLine(emprunt);
        }

        // Lit un nombre entier ; si la saisie n'est pas un nombre, on lève une erreur
        private static int LireEntier(string message)
        {
            Console.Write(message);
            string saisie = Console.ReadLine();
            if (!int.TryParse(saisie, out int valeur))
                throw new ArgumentException($"\"{saisie}\" n'est pas un nombre valide.");
            return valeur;
        }

        private static void AfficherErreur(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Erreur : {message}");
            Console.ResetColor();
        }
    }
}
