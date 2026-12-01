# Projet 1 — Application de gestion d'une bibliothèque (console)

## Contexte

Une petite bibliothèque associative veut une application console simple pour gérer ses livres et ses emprunts.

## 1. Préparation du projet

**Outils :** Visual Studio 2022 (+ SDK .NET 10), projet de type *Application console*.

Création du projet en ligne de commande :

```bash
dotnet new console -n Bibliotheque
cd Bibliotheque
```

Arborescence finale du projet :

```
Bibliotheque/
├── Bibliotheque.csproj
├── Program.cs          → menu console (point d'entrée)
├── Bibliotheque.cs     → classe GestionBibliotheque (logique métier)
├── Livre.cs
├── Membre.cs
└── Emprunt.cs
```

![image](https://hackmd.io/_uploads/BJfQJzsJXe.png)

---

## 2. Modélisation des classes (étape 1)

### Rôle de chaque classe

| Classe | Rôle | Attributs principaux |
|---|---|---|
| `Livre` | Un livre du catalogue | `Id`, `Titre`, `Auteur`, `EstDisponible` |
| `Membre` | Un adhérent de l'association | `Id`, `Nom` |
| `Emprunt` | Lien entre un livre et un membre à une date | `Livre`, `Membre`, `DateEmprunt`, `DateRetour` |
| `GestionBibliotheque` | Contient les listes et toutes les opérations | listes de livres, membres, emprunts |
| `Program` | Menu console, saisies utilisateur, affichage des erreurs | — |

### Diagramme de classes

```mermaid
classDiagram
    class Livre {
        +int Id
        +string Titre
        +string Auteur
        +bool EstDisponible
        +ToString() string
    }
    class Membre {
        +int Id
        +string Nom
        +ToString() string
    }
    class Emprunt {
        +Livre Livre
        +Membre Membre
        +DateTime DateEmprunt
        +DateTime DateRetour
        +bool EstEnCours
        +Cloturer() void
        +ToString() string
    }
    class GestionBibliotheque {
        -List _livres
        -List _membres
        -List _emprunts
        +AjouterLivre(titre, auteur) Livre
        +ListerLivres() List
        +AjouterMembre(nom) Membre
        +ListerMembres() List
        +EmprunterLivre(idLivre, idMembre) Emprunt
        +RetournerLivre(idLivre) Emprunt
        +ListerEmpruntsEnCours() List
    }
    class Program {
        +Main(args) void
    }
    GestionBibliotheque "1" o-- "*" Livre
    GestionBibliotheque "1" o-- "*" Membre
    GestionBibliotheque "1" o-- "*" Emprunt
    Emprunt "*" --> "1" Livre
    Emprunt "*" --> "1" Membre
    Program ..> GestionBibliotheque : utilise
```

**Choix de conception :**
- `Emprunt` est une classe à part (et pas juste un champ dans `Livre`) : on garde ainsi **l'historique** des emprunts avec les dates.
- Un emprunt est « en cours » tant que `DateRetour` vaut `null`.
- Les **Id sont générés automatiquement** par `GestionBibliotheque` (compteurs) pour éviter les doublons.
- Les erreurs sont signalées par des **exceptions** dans la logique métier, et affichées en rouge par le menu (le programme ne plante pas).

---

## 3. Code source

> Les fichiers sont aussi dans le dossier [`src/`](./src).

### Livre.cs

```csharp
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
```

### Membre.cs

```csharp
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
```

### Emprunt.cs

```csharp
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
```

### Bibliotheque.cs (classe `GestionBibliotheque`)

Étapes 2, 3 et 4 du sujet : ajout/liste des livres, emprunt/retour, gestion des erreurs.

```csharp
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
```

### Program.cs (menu console)

> ⚠️ Remplacer entièrement le `Program.cs` généré par `dotnet new console` (qui contient juste `Console.WriteLine("Hello, World!");`).

```csharp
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
```

---

## 4. Compilation et lancement

```bash
dotnet build
dotnet run
```

![image](https://hackmd.io/_uploads/BJKC1fjyXx.png)

![image](https://hackmd.io/_uploads/ryqylMoJQg.png)
(Changé la version .NET en 10.0)

---

## 5. Captures des tests

![image](https://hackmd.io/_uploads/Hycdefjy7l.png)
Liste des livres au démarrage

![image](https://hackmd.io/_uploads/HyPJWMjyXe.png)
Ajout de "Germinal"

![image](https://hackmd.io/_uploads/B1GMbMj1mx.png)
Titre et Auteur obligatoires

![image](https://hackmd.io/_uploads/HkbB-Moymg.png)
Ajout d'un membre

![image](https://hackmd.io/_uploads/SJmubzjJml.png)
Lister les membres

![image](https://hackmd.io/_uploads/SkjcbGjJmx.png)
Emprunt d'un livre

![image](https://hackmd.io/_uploads/HkR6Wzskml.png)
Emprunts en cours

![image](https://hackmd.io/_uploads/SJ78MGok7g.png)
Retour d'un livre emprunté
