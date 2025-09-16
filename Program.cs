using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using SALIBA_SERRIER_TRAN_TransConnectProjet.Personne;
using SALIBA_SERRIER_TRAN_TransConnectProjet.GPS;
using SALIBA_SERRIER_TRAN_TransConnectProjet.Locomotion;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet
{
    class Program
    {
        #region création des listes, dictionnaires et fichiers

        // Listes des clients, salariés et commandes
        
        static List<Client> clients = new List<Client>();
        static List<Commande> commandes = new List<Commande>();
        static List<Vehicules> flotte = new List<Vehicules>();
        // création du fichier qui va stocker tous les clients
        static string cheminFichierClients = "clients.json";
        //création de tous les dictionnaires pour avoir les emplois du temps et l'historique de commandes de clients
        static Dictionary<Salarie, List<DateTime>> livraisonsParChauffeur = new Dictionary<Salarie, List<DateTime>>();
        static Dictionary<Vehicules, List<DateTime>> utilisationVehicules = new Dictionary<Vehicules, List<DateTime>>();
        static Dictionary<Client, List<Commande>> historiqueParClient = new Dictionary<Client, List<Commande>>();

        //initialisation de l'organigramme
        static OrganigrammeNaire organigramme;
        static Tresorerie tresorerie;
        //Tresorerie tresorerie = new Tresorerie(commandes);

        #endregion
        #region initialisation et affichage console

        /// <summary>
        /// Dans le main, on affiche les différents menus après une initialisation de tout
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            // Initialisation
            InitialiserSalaries();
            clients = ChargerClients();
            InitialiserFlotte();
            Graphe g = new Graphe("distances_villes_france");
            //Graphe g = new Graphe("VillesFr");
            tresorerie = new Tresorerie(commandes);

            // Menu principal pour choisir le module
            while (true)
            {
                Console.WriteLine("\nMenu Principal");
                Console.WriteLine("1. Gestion des Clients");
                Console.WriteLine("2. Gestion des Salariés");
                Console.WriteLine("3. Gestion des Commandes");
                Console.WriteLine("4. Statistiques");
                Console.WriteLine("5. Gestion des Véhicules (Flotte)");
                Console.WriteLine("6. Gestion de la trésorerie");
                Console.WriteLine("7. Quitter");

                Console.Write("Choisissez un module : ");
                if (int.TryParse(Console.ReadLine(), out int moduleChoisi))
                {
                    switch (moduleChoisi)
                    {
                        case 1:
                            AfficherMenuClients();
                            break;
                        case 2:
                            AfficherMenuSalaries();
                            break;
                        case 3:
                            AfficherMenuCommandes();
                            break;
                        case 4:
                            AfficherMenuStatistiques();
                            break;
                        case 5:
                            AfficherMenuVehicules();
                            break;
                        case 6:
                            GererMenuTresorerie(tresorerie);
                            break;
                        case 7:
                            return;
                        default:
                            Console.WriteLine("Choix de module invalide.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Entrée invalide. Veuillez entrer un nombre.");
                }
            }
        }
        /// <summary>
        /// Méthode d'affichage du menu avec des switch et des questions pour l'utilisateur pour le menu de gestion des clients 
        /// Les clients sont enregistrés dans un fichier qui s'implémente chaque fois qu'on utilise le programme afin que les données ne soient pas perdues
        /// </summary>
        static void AfficherMenuClients()
        {
            while (true)
            {
                Console.WriteLine("\n-- Gestion des Clients --");
                Console.WriteLine("1. Ajouter un client");
                Console.WriteLine("2. Modifier un client");
                Console.WriteLine("3. Afficher les clients par ordre alphabétique");
                Console.WriteLine("4. Afficher les clients par ville");
                Console.WriteLine("5. Afficher les clients par montant des achats");
                Console.WriteLine("6. Supprimer un client");
                Console.WriteLine("7. Enregistrer les clients modifiés");
                Console.WriteLine("8. Afficher le graphe des villes");
                Console.WriteLine("9. Retour au menu principal");

                Console.Write("Choisissez une action : ");
                if (int.TryParse(Console.ReadLine(), out int choixClient))
                {
                    switch (choixClient)
                    {
                        case 1: AjouterClient(); break;
                        case 2: ModifierClient(); break;
                        case 3: AfficherClients("alphabetique"); break;
                        case 4: AfficherClients("ville"); break;
                        case 5: AfficherClients("montant"); break;
                        case 6: SupprimerClient(); break;
                        case 7: SauvegarderClients(); break;
                        case 8: AfficherGraphe(); break;
                        case 9: return;
                        default: Console.WriteLine("Choix invalide."); break;
                    }
                }
                else
                {
                    Console.WriteLine("Entrée invalide.");
                }
            }
        }
        /// <summary>
        /// Méthode d'affichage du menu avec des switch et des questions pour l'utilisateur pour le menu de gestion des salariés 
        /// Affichage de l'organigramme des salariés 
        /// </summary>
        static void AfficherMenuSalaries()
        {
            while (true)
            {
                Console.WriteLine("\n-- Gestion des Salariés --");
                Console.WriteLine("1. Afficher l'organigramme des salariés");
                Console.WriteLine("2. Ajouter un salarié");
                Console.WriteLine("3. Supprimer un salarié");
                Console.WriteLine("4. Retour au menu principal");

                Console.Write("Choisissez une action : ");
                if (int.TryParse(Console.ReadLine(), out int choixSalarie))
                {
                    switch (choixSalarie)
                    {
                        case 1: AfficherOrganigramme(organigramme); break;
                        case 2: AjouterSalarie(); AfficherOrganigramme(organigramme);  break;
                        case 3: SupprimerSalarie(); AfficherOrganigramme(organigramme);  break;
                        case 4: return;
                        default: Console.WriteLine("Choix invalide."); break;
                    }
                }
                else
                {
                    Console.WriteLine("Entrée invalide.");
                }
            }
        }
        /// <summary>
        /// Méthode d'affichage du menu avec des switch et des questions pour l'utilisateur pour le menu de gestion des commandes 
        /// </summary>
        static void AfficherMenuCommandes()
        {
            while (true)
            {
                Console.WriteLine("\n-- Gestion des Commandes --");
                Console.WriteLine("1. Ajouter une commande");
                Console.WriteLine("2. Afficher les commandes");
                Console.WriteLine("3. Afficher les commandes d'un client en particulier");
                Console.WriteLine("4. Afficher les commandes sur une période de temps");
               
                Console.WriteLine("5. Retour au menu principal");

                Console.Write("Choisissez une action : ");
                if (int.TryParse(Console.ReadLine(), out int choixCommande))
                {
                    switch (choixCommande)
                    {
                        case 1: AjouterCommande(); break;
                        case 2: AfficherCommandes(); break;
                        case 3: AfficherCommandesIndiv(); break;
                        case 4: AfficherCommandesParPeriode(); break;
                        case 5: return;
                        default: Console.WriteLine("Choix invalide."); break;
                    }
                }
                else
                {
                    Console.WriteLine("Entrée invalide.");
                }
            }
        }
        /// <summary>
        /// Méthode d'affichage du menu avec des switch et des questions pour l'utilisateur pour le menu de statistiques
        /// Il contient des infos statistiques sur les différents modules
        /// </summary>
        static void AfficherMenuStatistiques()
        {
            while (true)
            {
                Console.WriteLine("\n-- Statistiques --");
                Console.WriteLine("1. Afficher les Commandes par chauffeur");
                Console.WriteLine("2. Afficher les commandes sur une période de temps");
                Console.WriteLine("3. Afficher la moyenne des prix des commandes");
                Console.WriteLine("4. Afficher la moyenne des achats par client");
                Console.WriteLine("5. Afficher les commandes d'un client en particulier");
                
                // Note: Affichage par chauffeur et liste des commandes pour un client pourraient être ajoutés
                Console.WriteLine("6. Retour au menu principal");

                Console.Write("Choisissez une action : ");
                if (int.TryParse(Console.ReadLine(), out int choixStatistique))
                {
                    switch (choixStatistique)
                    {
                        case 1: AfficherCommandesParChauffeur(commandes);  break;
                        case 2: AfficherCommandesParPeriode();break;
                        case 3: AfficherMoyennePrixCommandes(); break;
                        case 4: AfficherMoyenneAchatsClients(); break;
                        case 5: AfficherCommandesIndiv();break;

                        case 6: return;
                        default: Console.WriteLine("Choix invalide."); break;
                    }
                }
                else
                {
                    Console.WriteLine("Entrée invalide.");
                }
            }
        }

        /// <summary>
        /// Méthode d'affichage du menu avec des switch et des questions pour l'utilisateur pour le menu de véhicules
        /// En plus de l'opportunité d'ajouter ou supprimer un véhicule, on va pouvoir la flotte, constituée de tous les véhicules existants
        /// 
        /// </summary>
        static void AfficherMenuVehicules()
        {
            while (true)
            {
                Console.WriteLine("\n-- Gestion des Véhicules (Flotte) --");
                Console.WriteLine("1. Ajouter un véhicule");
                Console.WriteLine("2. Afficher la flotte de véhicules");
                Console.WriteLine("3. Supprimer un véhicule");
                Console.WriteLine("4. Retour au menu principal");

                Console.Write("Choisissez une action : ");
                if (int.TryParse(Console.ReadLine(), out int choixVehicule))
                {
                    switch (choixVehicule)
                    {
                        case 1: AjouterVehicule(); break;
                        case 2: AfficherFlotte(); break;
                        case 3: SupprimerVehicule(); break;
                        case 4: return;
                        default: Console.WriteLine("Choix invalide."); break;
                    }
                }
                else
                {
                    Console.WriteLine("Entrée invalide.");
                }
            }
        }
        /// <summary>
        /// Affiche le menu de trésorerie et gère les options
        /// </summary>
        /// <param name="tresorerie">Instance de la trésorerie</param>
        static void GererMenuTresorerie(Tresorerie tresorerie)
        {
            bool retourMenuPrincipal = false;

            while (!retourMenuPrincipal)
            {
                Console.WriteLine("\n----- MENU TRÉSORERIE -----");
                Console.WriteLine("1. Afficher le rapport de trésorerie");
                Console.WriteLine("2. Afficher les clients éligibles à une remise");
                Console.WriteLine("3. Payer une commande en attente");
                Console.WriteLine("4. Retour au menu principal");
                Console.Write("Votre choix : ");

                string choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        tresorerie.GenererRapportTresorerie();
                        break;

                    case "2":
                        tresorerie.AfficherClientsAvecRemise(clients);
                        break;

                    case "3":
                        PayerCommande(tresorerie);
                        break;

                    case "4":
                        retourMenuPrincipal = true;
                        break;

                    default:
                        Console.WriteLine("Option invalide. Veuillez réessayer.");
                        break;
                }
            }
        }
        /// <summary>
        /// Fonction d'affichage du graphe des villes françaises lorsque l'on recherche un chemin
        /// La fonction permet d'appeler le document contenant les données de distances entre les villes
        /// On peut aussi en utiliser un autre, si on a accès à un autre fichier du même type
        /// </summary>
        /// <param name="chemin"></param>
        static void AfficherGraphe(List<Lien> chemin=null)
        {
            string docCSV = "distances_villes_france";
            Console.WriteLine("Entrez le nom de votre fichier CSV de graphe sans le .csv\n" +
                "Par défaut (appuyez sur entrée), le fichier chargé est distances_villes_france");
            string rep = Console.ReadLine();
            if (!string.IsNullOrEmpty(rep)) docCSV = rep;
            try
            {
                Graphe g = new Graphe(docCSV);
                g.DrawGraph(chemin);
            }
            catch (Exception e) { Console.WriteLine("Erreur, nom de l'exception : " + e); }
        }
        #endregion
        #region Partie gestion des clients
        /// <summary>
        /// Méthode d'ajout de client, on demande de compléter les infos nécessaires que l'on récolte pour s'assurer de les avoir au bon format
        /// Puis on peut créer un client avec ce qui a été récupéré
        /// </summary>
        static void AjouterClient()
        {
            Console.WriteLine("Entrez le numéro de sécurité sociale du client (6 chiffres) :");
            int numSS;
            while (!int.TryParse(Console.ReadLine(), out numSS) || numSS < 100000 || numSS > 999999)
            {
                Console.WriteLine("Format invalide. Le numéro de sécurité sociale doit être un nombre à 6 chiffres :");
            }

            Console.WriteLine("Entrez le nom du client :");
            string nom = Console.ReadLine();

            Console.WriteLine("Entrez le prénom du client :");
            string prenom = Console.ReadLine();

            Console.WriteLine("Entrez la date de naissance (jj/mm/aaaa) :");
            string dateNaissance;
            DateTime date;
            while (true)
            {
                dateNaissance = Console.ReadLine();
                if (DateTime.TryParseExact(dateNaissance, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out date))
                    break;
                else
                    Console.WriteLine("Format de date invalide. Veuillez réessayer (jj/mm/aaaa) :");
            }

            Console.WriteLine("Entrez l'adresse postale du client :");
            string adressePostale = Console.ReadLine();

            Console.WriteLine("Entrez l'adresse email du client :");
            string adresseMail = Console.ReadLine();

            string telephone;
            while (true)
            {
                Console.WriteLine("Entrez le téléphone du client (10 chiffres) :");
                telephone = Console.ReadLine();
                if (telephone.All(char.IsDigit) && telephone.Length == 10) break;
                else Console.WriteLine("Le téléphone doit comporter 10 chiffres.");
            }

            Console.WriteLine("Entrez le montant des achats cumulés du client :");
            double montantAchats;
            while (!double.TryParse(Console.ReadLine(), out montantAchats))
            {
                Console.WriteLine("Format invalide. Veuillez entrer un nombre valide :");
            }

            clients.Add(new Client(numSS, nom, prenom, dateNaissance, adressePostale, adresseMail, telephone, montantAchats));
            SauvegarderClients();
            Console.WriteLine("Client ajouté avec succès.");
        }


        /// <summary>
        /// Méthode pemettant l' affichage des clients selon un critère, alphabétique, par nom de ville ou par montant des achats
        /// On a utilisé les délégations avec Sort pour avoir un code compact et lisible
        /// </summary>
        /// <param name="critere">à spécifier dans l'appel de l'utilisateur</param>
        
        static void AfficherClients(string critere)
        {
            List<Client> clientsTriees = new List<Client>(clients);
            if (critere == "alphabetique")
            {
                clientsTriees.Sort((c1, c2) => c1.Nom.CompareTo(c2.Nom));
            }
            else if (critere == "ville")
            {
                clientsTriees.Sort((c1, c2) => c1.AdressePostale.CompareTo(c2.AdressePostale));
            }
            else if (critere == "montant")
            {
                clientsTriees.Sort((c1, c2) => c1.MontantAchats.CompareTo(c2.MontantAchats));
            }
            foreach (var client in clientsTriees)
            {
                Console.WriteLine( $"Nom: {client.Nom}, Prénom: {client.Prenom}, Adresse: {client.AdressePostale}, Montant des achats: {client.MontantAchats}$");
            }
        }

        public static List<Client> AfficherClients2(string critere)
        {
            return clients.OrderBy(c => c.Nom).ToList(); // Exemple
        }


        /// <summary>
        /// fonction pour modifier les infos d'un client, on permet de tout modifier sauf le nom
        /// pour procéder aux verifications et enregistrer les modifications spéciales (commes les dates ou le montant), on utilise out
        /// cela permet de stocker directement la valeur en tant que variable au format demandé si la conversion est réussie, ça evite de faire de longues vérifications
        /// </summary>
        static void ModifierClient()
        {
            Console.WriteLine("Entrez le nom du client à modifier :");
            string nom = Console.ReadLine();

            Client client = clients.Find(c => c.Nom == nom);
            if (client != null)
            {
                Console.WriteLine("Laissez vide pour ne pas modifier une information.");

                Console.Write("Nouveau prénom : ");
                string prenom = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(prenom)) client.Prenom = prenom;

                Console.Write("Nouvelle date de naissance (jj/mm/aaaa) : ");
                string dateStr = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(dateStr))
                {
                    // Vérifier si le format de la date est correct, mais stocker en tant que string
                    if (DateTime.TryParseExact(dateStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime _))
                        client.DateNaissance = dateStr;
                    else
                        Console.WriteLine("Format de date invalide, modification ignorée.");
                }

                Console.Write("Nouvelle adresse : ");
                string adresse = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(adresse)) client.AdressePostale = adresse;

                Console.Write("Nouveau téléphone (10 chiffres) : ");
                string telephone = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(telephone) && telephone.All(char.IsDigit) && telephone.Length == 10)
                    client.Tel= telephone;

                Console.Write("Nouveau montant d'achats : ");
                string montantStr = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(montantStr) && double.TryParse(montantStr, out double montant))
                    client.MontantAchats = montant;

                SauvegarderClients();
                Console.WriteLine("Client modifié avec succès !");
            }
            else
            {
                Console.WriteLine("Client non trouvé.");
            }
        }


        /// <summary>
        /// Supprimer un client directement après l'avoir retrouvé
        /// </summary>
        static void SupprimerClient()
        {
            Console.WriteLine("Entrez le nom du client à supprimer :");
            string nom = Console.ReadLine();
            Client clientToRemove = clients.Find(c => c.Nom == nom);
            if (clientToRemove != null)
            {
                clients.Remove(clientToRemove);
                SauvegarderClients();
                Console.WriteLine($"Le client {nom} a été supprimé.");
            }
            else
            {
                Console.WriteLine($"Le client {nom} n'existe pas.");
            }
        }

        /// <summary>
        /// Méthode permettant de sauvegarder les clients de l'entreprise dans un fichier au format json,
        /// On l'écrit avec des retours à la ligne pour être lisible
        /// le chemin du fichier est cheminFichierClient
        /// </summary>
        static void SauvegarderClients()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(clients, options);
            File.WriteAllText(cheminFichierClients, json);
        }

        /// <summary>
        /// Permet de charger en tant que liste de clients, tous les clients contenus dans le fichier de clients json créé
        /// </summary>
        /// <returns>retourne une liste de clients au format liste qui permettra d'exploiter les clients créés précedemment</returns>
        static List<Client> ChargerClients()
        {
            if (File.Exists(cheminFichierClients))
            {
                string json = File.ReadAllText(cheminFichierClients);
                return JsonSerializer.Deserialize<List<Client>>(json);
            }
            return new List<Client>();
        }
#endregion
        #region fonctions associées aux salariés

        //partie Salaries maintenant
        /// <summary>
        /// On créé les salariés comme des noeuds d'un arbre n-aire.
        /// La racine de l'arbre est le PDG de l'entreprise, 
        /// La manière dont l'arbre est construit fait que tous les autres employés sont ses descendants
        /// Ensuite, on créé les subordonnés direct du DG en utilisant la fonction AjouteEnfant, qui permet d'ajouter directement des descendants
        /// Puis on crée les employés au fur et à mesure en fonction de leur supérieur hiérarchique
        /// Le supérieur hiérérchique sera logiquement soit le PDG, soit un employé entre le PDG et l'employé dans la hiérarchie
        /// Pour les chauffeurs, on leur crée un dictionnaire pour avoir leur emploi du temps, pour gérer les dates de livraisons
        /// </summary>
        static void InitialiserSalaries()
        {
            // Création du Directeur Général avec tous les attributs requis
            Salarie directeurGeneral = new Salarie(
                100001, // numSS
                "Dupond", // nom
                "Jean", // prenom
                "01/01/1970", // dateNaissance
                "1 rue des Champs, 75001 Paris", // adressePostale
                "jean.dupond@entreprise.com", // adresseMail
                "0123456789", // tel
                "Directeur Général", // poste
                20); // ancienneté
            organigramme = new OrganigrammeNaire(directeurGeneral);

            // Ajout des 4 subordonnés directs du DG
            Salarie directriceCommerciale = organigramme.AjouterEnfant(
                directeurGeneral,
                100002, // numSS
                "Fiesta", // nom
                "Marie", // prenom
                "15/05/1975", // dateNaissance
                "2 avenue Victor Hugo, 75016 Paris", // adressePostale
                "marie.fiesta@entreprise.com", // adresseMail
                "0234567891", // tel
                "Directrice commerciale", // poste
                15); // ancienneté

            Salarie directeurOperations = organigramme.AjouterEnfant(
                directeurGeneral,
                100003, // numSS
                "Fetard", // nom
                "Paul", // prenom
                "22/11/1972", // dateNaissance
                "3 boulevard Haussmann, 75008 Paris", // adressePostale
                "paul.fetard@entreprise.com", // adresseMail
                "0345678912", // tel
                "Directeur des opérations", // poste
                18); // ancienneté

            Salarie directriceRH = organigramme.AjouterEnfant(
                directeurGeneral,
                100004, // numSS
                "Joyeuse", // nom
                "Sophie", // prenom
                "05/03/1976", // dateNaissance
                "4 place de la République, 75003 Paris", // adressePostale
                "sophie.joyeuse@entreprise.com", // adresseMail
                "0456789123", // tel
                "Directrice des RH", // poste
                18); // ancienneté

            Salarie directeurFinancier = organigramme.AjouterEnfant(
                directeurGeneral,
                100005, // numSS
                "GripSous", // nom
                "Marc", // prenom
                "18/09/1974", // dateNaissance
                "5 rue de Rivoli, 75004 Paris", // adressePostale
                "marc.gripsous@entreprise.com", // adresseMail
                "0567891234", // tel
                "Directeur Financier", // poste
                18); // ancienneté

            // Sous-ordres du Directeur des opérations
            Salarie chefEquipe1 = organigramme.AjouterEnfant(
                directeurOperations,
                100006, // numSS
                "Royal", // nom
                "Thomas", // prenom
                "12/07/1980", // dateNaissance
                "6 rue du Commerce, 75015 Paris", // adressePostale
                "thomas.royal@entreprise.com", // adresseMail
                "0678912345", // tel
                "Chef d'Équipe", // poste
                12); // ancienneté

            Salarie chefEquipe2 = organigramme.AjouterEnfant(
                directeurOperations,
                100007, // numSS
                "Prince", // nom
                "Élodie", // prenom
                "03/04/1992", // dateNaissance
                "7 rue de la Paix, 75002 Paris", // adressePostale
                "elodie.prince@entreprise.com", // adresseMail
                "0789123456", // tel
                "Chef d'Équipe", // poste
                2); // ancienneté

            // Commerciaux sous de la directrice commerciale
            organigramme.AjouterEnfant(
                directriceCommerciale,
                100008, // numSS
                "Forge", // nom
                "Alain", // prenom
                "27/12/1985", // dateNaissance
                "8 rue des Martyrs, 75009 Paris", // adressePostale
                "alain.forge@entreprise.com", // adresseMail
                "0891234567", // tel
                "Commercial", // poste
                5); // ancienneté

            organigramme.AjouterEnfant(
                directriceCommerciale,
                100009, // numSS
                "Fermi", // nom
                "Laura", // prenom
                "14/02/1983", // dateNaissance
                "9 avenue Montaigne, 75008 Paris", // adressePostale
                "laura.fermi@entreprise.com", // adresseMail
                "0912345678", // tel
                "Commerciale", // poste
                7); // ancienneté

            // Chauffeurs pour le 1er Chef d'Équipe
            Salarie Chauffeur1 = organigramme.AjouterEnfant(
                chefEquipe1,
                100010, // numSS
                "Romu", // nom
                "Jérôme", // prenom
                "19/06/1978", // dateNaissance
                "10 rue Oberkampf, 75011 Paris", // adressePostale
                "jerome.romu@entreprise.com", // adresseMail
                "0123456780", // tel
                "Chauffeur", // poste
                15); // ancienneté

            Salarie Chauffeur2 = organigramme.AjouterEnfant(
                chefEquipe1,
                100011, // numSS
                "Romi", // nom
                "Céline", // prenom
                "30/08/1988", // dateNaissance
                "11 boulevard Voltaire, 75011 Paris", // adressePostale
                "celine.romi@entreprise.com", // adresseMail
                "0234567802", // tel
                "Chauffeur", // poste
                3); // ancienneté

            Salarie Chauffeur3 = organigramme.AjouterEnfant(
                chefEquipe1,
                100012, // numSS
                "Roma", // nom
                "Philippe", // prenom
                "25/03/1987", // dateNaissance
                "12 rue de Charonne, 75011 Paris", // adressePostale
                "philippe.roma@entreprise.com", // adresseMail
                "0345678023", // tel
                "Chauffeur", // poste
                4); // ancienneté

            livraisonsParChauffeur[Chauffeur1] = new List<DateTime>();
            livraisonsParChauffeur[Chauffeur2] = new List<DateTime>();
            livraisonsParChauffeur[Chauffeur3] = new List<DateTime>();

            // Chauffeurs pour la 2eme Chef d'Équipe
            Salarie Chauffeur4 = organigramme.AjouterEnfant(
                chefEquipe2,
                100013, // numSS
                "Rome", // nom
                "Sylvie", // prenom
                "07/10/1982", // dateNaissance
                "13 avenue des Gobelins, 75013 Paris", // adressePostale
                "sylvie.rome@entreprise.com", // adresseMail
                "0456780234", // tel
                "Chauffeur", // poste
                8); // ancienneté

            Salarie Chauffeur5 = organigramme.AjouterEnfant(
                chefEquipe2,
                100014, // numSS
                "Rimou", // nom
                "Patricia", // prenom
                "09/01/1976", // dateNaissance
                "14 rue du Faubourg Saint-Honoré, 75008 Paris", // adressePostale
                "patricia.rimou@entreprise.com", // adresseMail
                "0567802345", // tel
                "Chauffeur", // poste
                18); // ancienneté

            livraisonsParChauffeur[Chauffeur4] = new List<DateTime>();
            livraisonsParChauffeur[Chauffeur5] = new List<DateTime>();

            // Sous-ordres de la Directrice RH
            Salarie rh1 = organigramme.AjouterEnfant(
                directriceRH,
                100015, // numSS
                "Couleur", // nom
                "Valérie", // prenom
                "11/11/1979", // dateNaissance
                "15 rue Saint-Honoré, 75001 Paris", // adressePostale
                "valerie.couleur@entreprise.com", // adresseMail
                "0678023456", // tel
                "Formation", // poste
                11); // ancienneté

            Salarie rh2 = organigramme.AjouterEnfant(
                directriceRH,
                100016, // numSS
                "ToutleMonde", // nom
                "Nathalie", // prenom
                "23/05/1987", // dateNaissance
                "16 avenue Montaigne, 75008 Paris", // adressePostale
                "nathalie.toutlemonde@entreprise.com", // adresseMail
                "0780234567", // tel
                "Contrats", // poste
                4); // ancienneté

            // Sous-ordres du Directeur Financier
            Salarie directionComptable = organigramme.AjouterEnfant(
                directeurFinancier,
                100017, // numSS
                "Picsou", // nom
                "Olivier", // prenom
                "31/12/1983", // dateNaissance
                "17 rue de Sèvres, 75006 Paris", // adressePostale
                "olivier.picsou@entreprise.com", // adresseMail
                "0802345678", // tel
                "Direction comptable", // poste
                8); // ancienneté

            Salarie controleGestion = organigramme.AjouterEnfant(
                directeurFinancier,
                100018, // numSS
                "GrosSous", // nom
                "Florian", // prenom
                "28/02/1991", // dateNaissance
                "18 rue de Rennes, 75006 Paris", // adressePostale
                "florian.grossous@entreprise.com", // adresseMail
                "0123456789", // tel
                "Contrôleur de Gestion", // poste
                4); // ancienneté

            // Sous-ordres de la Direction Comptable
            Salarie comptable1 = organigramme.AjouterEnfant(
                directionComptable,
                100019, // numSS
                "Fournier", // nom
                "Michel", // prenom
                "16/08/1975", // dateNaissance
                "19 boulevard Saint-Germain, 75005 Paris", // adressePostale
                "michel.fournier@entreprise.com", // adresseMail
                "0234567890", // tel
                "Comptable", // poste
                15); // ancienneté

            Salarie comptable2 = organigramme.AjouterEnfant(
                directionComptable,
                100020, // numSS
                "Gautier", // nom
                "Bernard", // prenom
                "04/07/1987", // dateNaissance
                "20 rue Mouffetard, 75005 Paris", // adressePostale
                "bernard.gautier@entreprise.com", // adresseMail
                "0345678901", // tel
                "Comptable", // poste
                4); // ancienneté
        }


        
        /// <summary>
        /// Méthode qui appelle la fonction récursive d'affichage de l'organigramme si l'organigramme n'est pas nul pour donner accès à la racine
        /// Elle sert surtout à simplifier la compréhension de la fonction AfficherSalarieRecursivement
        /// </summary>
        /// <param name="organigramme"> prend en entrée l'organigramme </param>
        public static void AfficherOrganigramme(OrganigrammeNaire organigramme)
        {
            if (organigramme?.Racine != null)
            {
                AfficherSalarieRecursivement(organigramme.Racine, 0);
            }
        }
        /// <summary>
        /// Tant que le condition d'arrêt n'est pas remplie (le salarie n'est pas nul)
        /// On affiche le salarié en affichant son poste et son nom, précédé de 4 espaces par niveau jusqu'au PDG  
        /// Puis on passe au salarié suivant (à coté dans la hierarchie)
        /// </summary>
        /// <param name="salarie"></param>
        /// <param name="niveau"></param>
        private static void AfficherSalarieRecursivement(Salarie salarie, int niveau)
        {
            while (salarie != null)
            {
                string indentation = new string(' ', niveau * 4);
                Console.WriteLine($"{indentation}- {salarie.Poste} : {salarie.Nom}");

                // Afficher ses enfants (successeurs) récursivement
                if (salarie.Successeur != null)
                {
                    AfficherSalarieRecursivement(salarie.Successeur, niveau + 1);
                }

                // Passer au frère suivant
                salarie = salarie.Frere;
            }
        }

        /// <summary>
        /// Permet de chercher un salarié par son nom dans l'organigramme, à partir de la racine (le PDG).
        /// Compare le nom en entrée au nom du noeud sur lequel on est,  
        /// Si ce n'est pas le bon noeud, on utilise la fonction en récursif sur ses successeurs
        /// Si le salarié n'est pas trouvé chez les successeurs, on utilise la fonction sur les frères du noeud
        /// </summary>
        /// <param name="racine"></param>
        /// <param name="nomRecherche"></param>
        /// <returns></returns>
        static Salarie RechercherSalarie(Salarie racine, string nomRecherche)
        {
            if (racine == null)
                return null;

            if (racine.Nom.Equals(nomRecherche, StringComparison.OrdinalIgnoreCase))
                return racine;

            // Recherche parmi ses enfants (successeurs)
            Salarie enfant = RechercherSalarie(racine.Successeur, nomRecherche);
            if (enfant != null)
                return enfant;

            // Recherche parmi ses frères (même niveau hiérarchique)
            return RechercherSalarie(racine.Frere, nomRecherche);
        }
        /// <summary>
        /// Méthode permettant de crééer un salarié basé sur les requêtes de l'utilisateur, comme pour la création de clients ou de commandes
        /// </summary>
        static void AjouterSalarie()
        {
            if (organigramme == null || organigramme.Racine == null)
            {
                Console.WriteLine("Organigramme vide. Impossible d'ajouter un salarié.");
                return;
            }

            Console.WriteLine("Entrez le numéro de sécurité sociale du salarié (6 chiffres) :");
            int numSS;
            while (!int.TryParse(Console.ReadLine(), out numSS) || numSS < 100000 || numSS > 999999)
            {
                Console.WriteLine("Format invalide. Le numéro de sécurité sociale doit être un nombre à 6 chiffres :");
            }

            Console.WriteLine("Entrez le nom du nouveau salarié :");
            string nom = Console.ReadLine();

            Console.WriteLine("Entrez le prénom du nouveau salarié :");
            string prenom = Console.ReadLine();

            Console.WriteLine("Entrez la date de naissance (jj/mm/aaaa) :");
            string dateNaissance;
            DateTime date;
            while (true)
            {
                dateNaissance = Console.ReadLine();
                if (DateTime.TryParseExact(dateNaissance, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out date))
                    break;
                else
                    Console.WriteLine("Format de date invalide. Veuillez réessayer (jj/mm/aaaa) :");
            }

            Console.WriteLine("Entrez l'adresse postale du salarié :");
            string adressePostale = Console.ReadLine();

            Console.WriteLine("Entrez l'adresse email du salarié :");
            string adresseMail = Console.ReadLine();

            string telephone;
            while (true)
            {
                Console.WriteLine("Entrez le téléphone du salarié (10 chiffres) :");
                telephone = Console.ReadLine();
                if (telephone.All(char.IsDigit) && telephone.Length == 10) break;
                else Console.WriteLine("Le téléphone doit comporter 10 chiffres.");
            }

            Console.WriteLine("Entrez le poste du nouveau salarié :");
            string poste = Console.ReadLine();

            Console.WriteLine("Entrez l'ancienneté du salarié (en années) :");
            float anciennete;
            while (!float.TryParse(Console.ReadLine(), out anciennete))
            {
                Console.WriteLine("Format invalide. Veuillez entrer un nombre valide :");
            }

            Console.WriteLine("Entrez le nom du supérieur hiérarchique (exactement) :");
            string nomSuperieur = Console.ReadLine();

            Salarie superieur = RechercherSalarie(organigramme.Racine, nomSuperieur);

            if (superieur == null)
            {
                Console.WriteLine($"Aucun supérieur nommé '{nomSuperieur}' trouvé dans l'organigramme.");
                return;
            }

            // Ajouter le nouveau salarié comme successeur du supérieur trouvé
            organigramme.AjouterEnfant(
                superieur,
                numSS,
                nom,
                prenom,
                dateNaissance,
                adressePostale,
                adresseMail,
                telephone,
                poste,
                anciennete);

            Console.WriteLine($"{poste} '{nom}' ajouté sous '{superieur.Nom}'.");
        }



        /// <summary>
        /// Fonction pour supprimer un salarié, qui est plus difficile qu'il ne le paraît
        /// Il faut distinguer deux cas : 
        /// Si le noeud est une fueille, c'est à dire que c'est un employé en "bout de chaîne" (qui n'a pas de subordonnés)
        /// On le supprime directement en appelant la fonction SupprimerEmploye appliqué au salarié à supprimer
        /// Mais si le noeud n'est pas une feuille, c'est à dire que le salarié est un supérieur hiérarchique (de n'importe quel ordre), 
        /// On considère qu'on ne peut pas le supprimer mais juste le remplacer par quelqu'un d'autre en changeant son nom, et possiblement son poste
        /// Dans le cas d'une promotion, on supprime le salarié à promouvoir avant de remplacer le supérieur par le nom du salarié à promouvoir
        /// </summary>
        static void SupprimerSalarie()
        {
            Console.WriteLine("Fonctionnalité de suppression d'un salarié.");
            Console.WriteLine("Entrez le nom du salarié à supprimer :");
            string nom = Console.ReadLine();

            // Recherche du salarié
            Salarie salarieASupprimer = RechercherSalarie(organigramme.Racine, nom);

            if (salarieASupprimer == null)
            {
                Console.WriteLine($"Aucun salarié nommé '{nom}' trouvé dans l'organigramme.");
                return;
            }

            // Vérification si l'employé a des enfants (il faut remplacer un chef d'équipe, sinon on supprime directement)
            if (salarieASupprimer.Successeur != null)
            {
                Console.WriteLine("Cet employé est un responsable (il a des subordonnés).");
                Console.WriteLine("On ne peut pas le supprimer directement sans réorganiser l'équipe.");
                Console.WriteLine("Souhaitez-vous modifier son nom et/ou son poste ? (o/n)");
                string reponse = Console.ReadLine();
                if (reponse.Trim().ToLower() == "o")
                {
                    Console.WriteLine("Entrez le nouveau nom du responsable :");
                    string nouveauNom = Console.ReadLine();

                    Console.WriteLine("Entrez le nouveau poste du responsable :");
                    string nouveauPoste = Console.ReadLine();

                    salarieASupprimer.Nom = nouveauNom;
                    salarieASupprimer.Poste = nouveauPoste;

                    Console.WriteLine("Informations du responsable mises à jour.");
                }
                else
                {
                    Console.WriteLine("Suppression annulée.");
                }
            }
            else
            {
                // Suppression directe si l'employé n'a pas d'enfants
                SupprimerEmploye(salarieASupprimer);

                Console.WriteLine($" {nom} supprimé de l'organigramme.");
            }
        }

        /// <summary>
        /// Cette methode recherche le salarie en appelant la méthode de recherche récursive de supérieur
        /// Puis elle supprime l'employé depuis la liste des enfants de son noeud parent/supérieur hiérarchique
        /// </summary>
        /// <param name="salarie"></param>
        // Méthode de suppression simple d'un employé sans enfants
        static void SupprimerEmploye(Salarie salarie)
        {
            // Recherche du supérieur direct
            Salarie superieur = RechercherSuperieurRecursive(organigramme.Racine, salarie);

            if (superieur != null)
            {
                // Supprimer l'employé de la liste des enfants du supérieur
                Salarie enfantPrecedent = null;
                Salarie enfantActuel = superieur.Successeur;
                while (enfantActuel != null)
                {
                    if (enfantActuel == salarie)
                    {
                        if (enfantPrecedent != null)
                        {
                            enfantPrecedent.Frere = enfantActuel.Frere; // Déconnecter de l'arbre
                        }
                        else
                        {
                            superieur.Successeur = enfantActuel.Frere; // Premier enfant
                        }
                        break;
                    }
                    enfantPrecedent = enfantActuel;
                    enfantActuel = enfantActuel.Frere;
                }
            }
        }
        /// <summary>
        /// on recherche le supérieur d'un salarié à partir de la racine : 
        /// on prend les enfants de la racine
        /// On répète sur tous leurs enfants à leur tour jusqu'à ce qu'un des enfants soit le noeud (la feuille ici du coup) recherché
        /// </summary>
        /// <param name="racine">on commence la recherche par la racine</param>
        /// <param name="salarie">salarié à rechercher</param>
        /// <returns>le noeud qui a permi de retrouver l'enfant recherché, c'est donc son père</returns>
        static Salarie RechercherSuperieurRecursive(Salarie racine, Salarie salarie)
        {
            if (racine == null) return null;

            Salarie enfant = racine.Successeur;
            while (enfant != null)
            {
                if (enfant == salarie) return racine; // On a trouvé le supérieur
                Salarie superieur = RechercherSuperieurRecursive(enfant, salarie);
                if (superieur != null) return superieur;
                enfant = enfant.Frere;
            }

            return null;
        }

        #endregion
        #region Partie Commande
        // Ajouter une commande
        /// <summary>
        /// Ajoute une commande à la liste de commandes que l'on a créé en haut du programme.cs
        /// s'il n'existe pas, crée le client qui fait la commande 
        /// s'il existe, le recherche et complete les infos de la commande
        /// utilise la fonction de calcul de distance avec les graphes pour déterminer la distance entre les villes
        /// on relie la commande aux disponibilités des chauffeurs pour en recruter un pour le trajet pour le jour de la commande
        /// fait pareil pour les véhicules à partir de la flotte de véhicules
        /// calcul le prix de la livraison en fonction du véhicule, du conducteur (son ancienneté), et de la longueur du trajet
        /// permet de calculer le prix total de la commande
        /// enfin, ajoute la commande à la liste des commandes et l'ajoute aux commandes du client qui a commandé
        /// </summary>
        static void AjouterCommande()
        {
            Graphe g = new Graphe("distances_villes_france");
            Console.WriteLine("Entrez le nom du client pour cette commande :");
            string clientNom = Console.ReadLine();
            Client client = clients.Find(c => c.Nom == clientNom);

            if (client == null)
            {
                Console.WriteLine("Ce client n'existe pas. Voulez-vous le créer ? (oui/non)");
                string reponse = Console.ReadLine().ToLower();

                if (reponse == "oui")
                {
                    AjouterClient();
                    client = clients.Find(c => c.Nom == clientNom);

                    if (client == null)
                    {
                        Console.WriteLine("Erreur lors de la création du client. Commande annulée.");
                        return;
                    }
                }
                else
                {
                    Console.WriteLine("Commande annulée.");
                    return;
                }
            }

            Console.WriteLine("Entrez la ville de départ :");
            string villeDepart = Console.ReadLine();

            Console.WriteLine("Entrez la ville d'arrivée :");
            string villeArrivee = Console.ReadLine();

            // Obtenir la distance entre les villes
            int distanceKm = g.ObtenirDistance(villeDepart, villeArrivee);
            Console.WriteLine($"Distance calculée : {distanceKm} km");

            // Prix de base entré par le client (prix de la marchandise)
            Console.WriteLine("Entrez le prix de base de la commande (prix de la marchandise) :");
            double prixBase;
            while (!double.TryParse(Console.ReadLine(), out prixBase))
            {
                Console.WriteLine("Format de prix invalide. Veuillez réessayer :");
            }

            Console.WriteLine("Entrez la date de la commande (jj/mm/aaaa) :");
            DateTime date;
            while (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out date))
            {
                Console.WriteLine("Format de date invalide. Veuillez réessayer (jj/mm/aaaa) :");
            }
            Console.WriteLine("Chauffeurs disponibles :");
            List<Salarie> chauffeursDisponibles = new List<Salarie>();

            // Parcourir tous les chauffeurs dans le dictionnaire
            foreach (var chauffeurPair in livraisonsParChauffeur)
            {
                Salarie chauffeur = chauffeurPair.Key;
                if (ChauffeurEstDisponible(chauffeur, date))
                {
                    chauffeursDisponibles.Add(chauffeur);
                    Console.WriteLine($"{chauffeursDisponibles.Count}. {chauffeur.Nom} - {chauffeur.Poste} - Ancienneté: {chauffeur.Anciennete} ans");
                }
            }

            if (chauffeursDisponibles.Count == 0)
            {
                Console.WriteLine("Aucun chauffeur disponible à cette date. Commande annulée.");
                return;
            }

            Console.WriteLine("Choisissez un chauffeur (n°) :");
            int choixChauffeur;
            while (!int.TryParse(Console.ReadLine(), out choixChauffeur) || choixChauffeur < 1 || choixChauffeur > chauffeursDisponibles.Count)
            {
                Console.WriteLine($"Choix invalide. Veuillez entrer un nombre entre 1 et {chauffeursDisponibles.Count} :");
            }

            Salarie chauffeurSelectionne = chauffeursDisponibles[choixChauffeur - 1];

            // Mettre à jour les livraisons de ce chauffeur
            livraisonsParChauffeur[chauffeurSelectionne].Add(date);

            // Sélection du véhicule
            Console.WriteLine("Véhicules disponibles :");
            List<Vehicules> vehiculesDisponibles = new List<Vehicules>();

            foreach (var vehicule in flotte)
            {
                if (VehiculeEstDisponible(vehicule, date))
                {
                    vehiculesDisponibles.Add(vehicule);
                    Console.WriteLine($"{vehiculesDisponibles.Count}. {vehicule.Marque} - {vehicule.Immat} - Type: {vehicule.GetType().Name}");
                }
            }

            if (vehiculesDisponibles.Count == 0)
            {
                Console.WriteLine("Aucun véhicule disponible à cette date. Commande annulée.");
                return;
            }

            Console.WriteLine("Choisissez un véhicule (n°) :");
            int choixVehicule;
            while (!int.TryParse(Console.ReadLine(), out choixVehicule) || choixVehicule < 1 || choixVehicule > vehiculesDisponibles.Count)
            {
                Console.WriteLine($"Choix invalide. Veuillez entrer un nombre entre 1 et {vehiculesDisponibles.Count} :");
            }

            Vehicules vehiculeSelectionne = vehiculesDisponibles[choixVehicule - 1];

            // Mettre à jour l'utilisation de ce véhicule
            utilisationVehicules[vehiculeSelectionne].Add(date);

            // Calculer le prix de la livraison en fonction du véhicule et de l'ancienneté du chauffeur
            double prixLivraison = CalculerPrixLivraison(vehiculeSelectionne, distanceKm, chauffeurSelectionne.Anciennete);

            // Prix total (prix de base + prix de livraison)
            double prixTotal = prixBase + prixLivraison;

            Console.WriteLine($"Prix de la marchandise: {prixBase:F2}$");
            Console.WriteLine($"Prix de la livraison: {prixLivraison:F2}$");
            Console.WriteLine($"Prix total de la commande: {prixTotal:F2}$");

            Console.WriteLine("Est-ce que la prestation a été déjà payée? (oui/non) :");
            string reponsePaiement = Console.ReadLine().ToLower();
            bool estPaye = (reponsePaiement == "oui");

            // Ajouter la commande avec le prix total
            commandes.Add(new Commande(client, villeDepart, villeArrivee, date, prixTotal, chauffeurSelectionne, vehiculeSelectionne, estPaye));
            client.MontantAchats += prixTotal;
            //tresorerie += prixTotal;
            // Mettre à jour l'historique des commandes pour ce client
            if (!historiqueParClient.ContainsKey(client))
            {
                historiqueParClient[client] = new List<Commande>();
            }
            historiqueParClient[client].Add(commandes.Last());

            Console.WriteLine("Commande ajoutée avec succès.");
        }




        static void AfficherCommandes()
        {
            if (commandes.Count == 0)
            {
                Console.WriteLine("Aucune commande enregistrée.");
                return;
            }

            foreach (var commande in commandes)
            {
                Console.WriteLine($"Client: {commande.Client.Nom} {commande.Client.Prenom}, " +
                                  $"Départ: {commande.VilleDepart}, Arrivée: {commande.VilleArrivee}, " +
                                  $"Date: {commande.Date.ToShortDateString()}, Prix: {commande.Prix:F2}$");

                if (commande.MontantRemise > 0)
                {
                    Console.WriteLine($"    Remise appliquée: {commande.MontantRemise:F2}$");
                }

                Console.WriteLine($"    Chauffeur: {commande.Chauffeur.Nom}, Véhicule: {commande.Vehicule.Marque} ({commande.Vehicule.Immat}), " +
                                  $"Statut: {(commande.EstPaye ? "Payée" : "En attente de paiement")}");
            }
        }

        /// <summary>
        /// utilise une formule déterminée arbitrairement pour calculer le prix de la livraison 
        /// en fonction de l'expérience du chauffeur (jusqu'à un certain point), et du véhicule utilisé grace à l'interface reliée à tous les véhicules
        /// </summary>
        /// <param name="vehicule"></param>
        /// <param name="distanceKm"></param>
        /// <param name="ancienneteChaufeur"></param>
        /// <returns></returns>
        static double CalculerPrixLivraison(Vehicules vehicule, int distanceKm, float ancienneteChaufeur)
        {
            double prixBase;

            // Utiliser le calcul de prix spécifique à chaque véhicule
            if (vehicule is ICalculateurPrix calculateur)
            {
                // Utiliser la méthode CalculerPrix spécifique au type de véhicule
                prixBase = calculateur.CalculerPrix(vehicule, distanceKm);
            }
            else
            {
                // Prix par défaut si le véhicule n'implémente pas l'interface
                prixBase = distanceKm * 0.7;
                Console.WriteLine("Ce véhicule n'a pas de méthode de calcul spécifique. Utilisation du prix par défaut.");
            }

            // Facteur d'expérience basé sur l'ancienneté du chauffeur
            // Un chauffeur plus expérimenté coûte plus cher mais offre une meilleure qualité de service
            double facteurExperience = 1.0 + (ancienneteChaufeur * 0.05); // +5% par année d'ancienneté

            // Application d'un plafond au facteur d'expérience pour éviter des prix excessifs
            if (facteurExperience > 1.5) facteurExperience = 1.5; // Maximum +50%

            return prixBase * facteurExperience;
        }

        /// <summary>
        /// regarde dans le sdictionnaire des céhicules si un véhicule est disponible pour une certaine date
        /// </summary>
        /// <param name="vehicule"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        static bool VehiculeEstDisponible(Vehicules vehicule, DateTime date)
        {
            if (!utilisationVehicules.ContainsKey(vehicule))
            {
                utilisationVehicules[vehicule] = new List<DateTime>();
                return true;
            }

            // Vérifier si le véhicule est déjà utilisé à cette date
            return !utilisationVehicules[vehicule].Any(d => d.Date == date.Date);
        }
        /// <summary>
        /// pareil que pour le véhicule, regarde à partir du dictionnaire q'il est disponible à une certaine date
        /// </summary>
        /// <param name="chauffeur"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        static bool ChauffeurEstDisponible(Salarie chauffeur, DateTime date)
        {
            if (!livraisonsParChauffeur.ContainsKey(chauffeur))
            {
                livraisonsParChauffeur[chauffeur] = new List<DateTime>();
                return true;
            }

            // Vérifier si le chauffeur a déjà une livraison à cette date
            return !livraisonsParChauffeur[chauffeur].Any(d => d.Date == date.Date);
        }
       

        /// <summary>
        /// fais saisir à l'utilisateur le client pour lequel on veut les infos des commandes
        /// </summary>
        public static void AfficherCommandesIndiv()
        {
            Console.WriteLine("Entrez le nom du client pour afficher ses commandes :");
            string nomClient = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nomClient))
            {
                Console.WriteLine("Nom invalide. Opération annulée.");
                return;
            }

            AfficherCommandesClient(nomClient, commandes);
        }
        /// <summary>
        /// affiche toutes les commandes d'un client en appelant l'affichage de toutes les commandes d'un client appelé
        /// </summary>
        /// <param name="nomClient"></param>
        /// <param name="listeCommandes"></param>
        public static void AfficherCommandesClient(string nomClient, List<Commande> listeCommandes)
        {
            bool commandeTrouvee = false;
            Console.WriteLine($"\nCommandes passées par le client \"{nomClient}\" :");

            foreach (Commande commande in listeCommandes)
            {
                if (commande.Client.Nom.Equals(nomClient, StringComparison.OrdinalIgnoreCase))
                {
                    commandeTrouvee = true;
                    Console.WriteLine("--------------------------------------------------");
                    Console.WriteLine($"Ville de départ : {commande.VilleDepart}");
                    Console.WriteLine($"Ville d'arrivée : {commande.VilleArrivee}");
                    Console.WriteLine($"Date : {commande.Date.ToShortDateString()}");

                    if (commande.MontantRemise > 0)
                    {
                        double prixAvantRemise = commande.Prix + commande.MontantRemise;
                        Console.WriteLine($"Prix original : {prixAvantRemise:F2}$");
                        Console.WriteLine($"Remise appliquée : {commande.MontantRemise:F2}$");
                    }

                    Console.WriteLine($"Prix final : {commande.Prix:F2}$");
                    Console.WriteLine($"Chauffeur : {commande.Chauffeur.Nom}");
                    Console.WriteLine($"Statut : {(commande.EstPaye ? "Payée" : "En attente de paiement")}");
                }
            }

            if (!commandeTrouvee)
            {
                Console.WriteLine("Aucune commande trouvée pour ce client.");
            }
        }
        /// <summary>
        /// affiche les commandes comprises entre deux dates, pour ça, on utilise encore out pour convertir simplement en DateTime
        /// </summary>
        public static void AfficherCommandesParPeriode()
        {
            Console.WriteLine("Entrez la date de début (jj/mm/aaaa) :");
            DateTime dateDebut;
            while (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out dateDebut))
            {
                Console.WriteLine("Format invalide. Réessayez (jj/mm/aaaa) :");
            }

            Console.WriteLine("Entrez la date de fin (jj/mm/aaaa) :");
            DateTime dateFin;
            while (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out dateFin))
            {
                Console.WriteLine("Format invalide. Réessayez (jj/mm/aaaa) :");
            }

            if (dateFin < dateDebut)
            {
                Console.WriteLine("Erreur : la date de fin est antérieure à la date de début.");
                return;
            }

            Console.WriteLine($"\nCommandes entre le {dateDebut.ToShortDateString()} et le {dateFin.ToShortDateString()} :");
            bool trouve = false;

            foreach (Commande commande in commandes)
            {
                if (commande.Date.Date >= dateDebut.Date && commande.Date.Date <= dateFin.Date)
                {
                    trouve = true;
                    Console.WriteLine("--------------------------------------------------");
                    Console.WriteLine($"Client : {commande.Client.Nom}");
                    Console.WriteLine($"Ville de départ : {commande.VilleDepart}");
                    Console.WriteLine($"Ville d'arrivée : {commande.VilleArrivee}");
                    Console.WriteLine($"Date : {commande.Date.ToShortDateString()}");

                    if (commande.MontantRemise > 0)
                    {
                        double prixAvantRemise = commande.Prix + commande.MontantRemise;
                        Console.WriteLine($"Prix original : {prixAvantRemise:F2}$");
                        Console.WriteLine($"Remise appliquée : {commande.MontantRemise:F2}$");
                    }

                    Console.WriteLine($"Prix final : {commande.Prix:F2}$");
                    Console.WriteLine($"Chauffeur : {commande.Chauffeur.Nom}");
                    Console.WriteLine($"Statut : {(commande.EstPaye ? "Payée" : "En attente de paiement")}");
                }
            }

            if (!trouve)
            {
                Console.WriteLine("Aucune commande trouvée dans cette période.");
            }
        }
        /// <summary>
        /// fait la moyenne des commandes enregistrées dans la liste stockant toutes les commandes
        /// </summary>
        public static void AfficherMoyennePrixCommandes()
        {
            if (commandes.Count == 0)
            {
                Console.WriteLine("Aucune commande enregistrée.");
                return;
            }

            double moyenne = commandes.Average(c => c.Prix);
            Console.WriteLine($"\nPrix moyen des commandes : {moyenne:F2} $");
        }
        /// <summary>
        /// Pour tous les clients, affiche la moyenne de ces achats (on divise le montant total d'achat par le nombre de client 
        /// </summary>
        public static void AfficherMoyenneAchatsClients()
        {
            if (clients.Count == 0)
            {
                Console.WriteLine("Aucun client enregistré.");
                return;
            }

            double moyenne = clients.Average(c => c.MontantAchats);
            Console.WriteLine($"\nMontant moyen des achats cumulés des clients : {moyenne:F2} $");
        }

        #endregion
        #region Flotte de véhicules et véhicules
        /// <summary>
        /// on ilitialise une flotte de beaucoup de véhicules de l'entreprise
        /// </summary>
        static void InitialiserFlotte()
        {
            // 10 voitures
            flotte.Add(new Voiture(5, "AA-123-AA", "Peugeot"));
            flotte.Add(new Voiture(4, "BB-234-BB", "Renault"));
            flotte.Add(new Voiture(5, "CC-345-CC", "Citroen"));
            flotte.Add(new Voiture(4, "DD-456-DD", "Volkswagen"));
            flotte.Add(new Voiture(5, "EE-567-EE", "Ford"));
            flotte.Add(new Voiture(5, "FF-678-FF", "Toyota"));
            flotte.Add(new Voiture(5, "GG-789-GG", "Nissan"));
            flotte.Add(new Voiture(4, "HH-890-HH", "Honda"));
            flotte.Add(new Voiture(5, "II-901-II", "BMW"));
            flotte.Add(new Voiture(5, "JJ-012-JJ", "Mercedes"));

            // 5 camionnette
            // 3 camions frigorifiques
            flotte.Add(new Camion_Frigorifique("FR-101-FR", "Iveco", 20.5f, new List<string> { "Poissons", "Viandes" }, 2));
            flotte.Add(new Camion_Frigorifique("FR-202-FR", "Mercedes", 18.0f, new List<string> { "Produits laitiers" }, 1));
            flotte.Add(new Camion_Frigorifique("FR-303-FR", "Volvo", 22.0f, new List<string> { "Fruits", "Légumes" }, 3));



            // 3 camions citernes
            flotte.Add(new Camion_Citerne("CI-404-CI", "Scania", 30.0f, new List<string> { "Essence" }, true, "Carburant"));
            flotte.Add(new Camion_Citerne("CI-505-CI", "Renault Trucks", 25.5f, new List<string> { "Eau potable" }, true, "Acier inoxydable"));
            flotte.Add(new Camion_Citerne("CI-606-CI", "MAN", 28.0f, new List<string> { "Gaz" }, false, "Aluminium renforcé"));


            flotte.Add(new Camion_Benne("BE-707-BE", "DAF", 15.0f, new List<string> { "Gravats" }, 1, "Déchets solides"));
            flotte.Add(new Camion_Benne("BE-808-BE", "Iveco", 18.0f, new List<string> { "Sable" }, 2, "Matériaux de construction"));
            flotte.Add(new Camion_Benne("BE-909-BE", "Mercedes", 20.0f, new List<string> { "Terre" }, 3, "Terre végétale"));
        
    }
        

        /// <summary>
        /// Ajoute un véhicule à l'entreprise, on doit faire des requetes spéciales selon le type de véhicule
        /// </summary>
        static void AjouterVehicule()
            {
                Console.WriteLine("\n-- Ajouter un nouveau véhicule --");
                Console.WriteLine("Quel type de véhicule souhaitez-vous ajouter ?");
                Console.WriteLine("1. Voiture");
                Console.WriteLine("2. Camionnette");
                Console.WriteLine("3. Camion Frigorifique");
                Console.WriteLine("4. Camion Benne");
                Console.WriteLine("5. Camion Citerne");
                Console.Write("Entrez votre choix : ");

                if (int.TryParse(Console.ReadLine(), out int typeChoisi))
                {
                    Console.WriteLine("Entrez la marque du véhicule :");
                    string marque = Console.ReadLine();
                    Console.WriteLine("Entrez l'immatriculation du véhicule :");
                    string immatriculation = Console.ReadLine();

                    switch (typeChoisi)
                    {
                        case 1: // Voiture
                            Console.WriteLine("Entrez le nombre de passagers :");
                            if (int.TryParse(Console.ReadLine(), out int nbPassagers))
                            {
                                flotte.Add(new Voiture(nbPassagers, immatriculation, marque));
                                Console.WriteLine("Voiture ajoutée avec succès.");
                            }
                            else
                            {
                                Console.WriteLine("Nombre de passagers invalide.");
                            }
                            break;

                        case 2: // Camionnette
                            Console.WriteLine("Entrez l'usage de la camionnette :");
                            string usage = Console.ReadLine();
                            flotte.Add(new Camionnette(immatriculation, marque, usage));
                            Console.WriteLine("Camionnette ajoutée avec succès.");
                            break;

                        case 3: // Camion Frigorifique
                            Console.WriteLine("Entrez le volume (en float) :");
                            if (float.TryParse(Console.ReadLine(), out float volumeFrigo))
                            {
                                Console.WriteLine("Entrez les matières transportées (séparées par des virgules) :");
                                string matieresFrigoStr = Console.ReadLine();
                                List<string> matieresFrigo = matieresFrigoStr.Split(',').Select(s => s.Trim()).ToList();
                                Console.WriteLine("Entrez le nombre de groupes électrogènes :");
                                if (int.TryParse(Console.ReadLine(), out int nbGroupesElec))
                                {
                                    flotte.Add(new Camion_Frigorifique(immatriculation, marque, volumeFrigo, matieresFrigo, nbGroupesElec));
                                    Console.WriteLine("Camion frigorifique ajouté avec succès.");
                                }
                                else
                                {
                                    Console.WriteLine("Nombre de groupes électrogènes invalide.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Volume invalide.");
                            }
                            break;

                        case 4: // Camion Benne
                            Console.WriteLine("Entrez le volume (en float) :");
                            if (float.TryParse(Console.ReadLine(), out float volumeBenne))
                            {
                                Console.WriteLine("Entrez les matières transportées (séparées par des virgules) :");
                                string matieresBenneStr = Console.ReadLine();
                                List<string> matieresBenne = matieresBenneStr.Split(',').Select(s => s.Trim()).ToList();
                                Console.WriteLine("Entrez le nombre de bennes :");
                                if (int.TryParse(Console.ReadLine(), out int nbBennes))
                                {
                                    Console.WriteLine("Entrez le type de matière :");
                                    string typeMatiere = Console.ReadLine();
                                    flotte.Add(new Camion_Benne(immatriculation, marque, volumeBenne, matieresBenne, nbBennes, typeMatiere));
                                    Console.WriteLine("Camion benne ajouté avec succès.");
                                }
                                else
                                {
                                    Console.WriteLine("Nombre de bennes invalide.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Volume invalide.");
                            }
                            break;

                        case 5: // Camion Citerne
                            Console.WriteLine("Entrez le volume (en float) :");
                            if (float.TryParse(Console.ReadLine(), out float volumeCiterne))
                            {
                                Console.WriteLine("Entrez les matières transportées (séparées par des virgules) :");
                                string matieresCiterneStr = Console.ReadLine();
                                List<string> matieresCiterne = matieresCiterneStr.Split(',').Select(s => s.Trim()).ToList();
                                Console.WriteLine("Transport de liquide ? (true/false) :");
                                if (bool.TryParse(Console.ReadLine(), out bool transportLiquide))
                                {
                                    Console.WriteLine("Entrez le type de cuve :");
                                    string typeCuve = Console.ReadLine();
                                    flotte.Add(new Camion_Citerne(immatriculation, marque, volumeCiterne, matieresCiterne, transportLiquide, typeCuve));
                                    Console.WriteLine("Camion citerne ajouté avec succès.");
                                }
                                else
                                {
                                    Console.WriteLine("Réponse pour le transport de liquide invalide.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Volume invalide.");
                            }
                            break;

                        default:
                            Console.WriteLine("Type de véhicule invalide.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Choix de type de véhicule invalide.");
                }
            
        }

        /// <summary>
        /// Pour les chauffeurs, on affiche toutes les commandes qu'ils doivent faire ou qu'ils ont déjà fait
        /// </summary>
        /// <param name="commandes"></param>
        public static void AfficherCommandesParChauffeur(List<Commande> commandes)
        {
            if (commandes == null || !commandes.Any())
            {
                Console.WriteLine("Aucune commande à afficher.");
                return;
            }

            // Utilisation d'un dictionnaire pour regrouper les commandes par chauffeur
            var commandesParChauffeur = commandes.GroupBy(c => c.Chauffeur)
                                                  .ToDictionary(g => g.Key, g => g.Count());

            if (commandesParChauffeur.Any())
            {
                Console.WriteLine("\n-- Nombre de livraisons par chauffeur --");
                foreach (var kvp in commandesParChauffeur)
                {
                    Console.WriteLine($"Chauffeur : {kvp.Key}, Nombre de livraisons : {kvp.Value}");
                }
            }
            else
            {
                Console.WriteLine("Aucune commande n'a encore été assignée à un chauffeur.");
            }
        }
        /// <summary>
        /// Affiche la flotte de tous les véhicules créés
        /// </summary>
        static void AfficherFlotte()
        {
            if (flotte.Count == 0)
            {
                Console.WriteLine("Aucun véhicule dans la flotte.");
                return;
            }

            Console.WriteLine("\nListe des véhicules :");
            int i = 0;
            foreach (var vehicule in flotte)
            {
                i++;
                Console.WriteLine("Véhicule numéro : " +i);
                // Afficher le type de véhicule avant d'afficher ses détails
                if (vehicule is Camion_Benne)
                {
                    Console.WriteLine("Type: Camion Benne");
                    Console.WriteLine(((Camion_Benne)vehicule).ToString());
                }
                else if (vehicule is Camion_Frigorifique)
                {
                    Console.WriteLine("Type: Camion Frigorifique");
                    Console.WriteLine(((Camion_Frigorifique)vehicule).ToString());
                }
                else if (vehicule is Camion_Citerne)
                {
                    Console.WriteLine("Type: Camion Citerne");
                    Console.WriteLine(((Camion_Citerne)vehicule).ToString());
                }
                else if (vehicule is Camionnette)
                {
                    Console.WriteLine("Type: Camionnette");
                    Console.WriteLine(((Camionnette)vehicule).ToString());
                }
                else if (vehicule is Voiture)
                {
                    Console.WriteLine("Type: Voiture");
                    Console.WriteLine(((Voiture)vehicule).ToString());
                }
                else
                {
                    // Si le véhicule est d'un autre type
                    Console.WriteLine("Type: Véhicule inconnu");
                    Console.WriteLine(vehicule.ToString());
                }

                Console.WriteLine();  // Ajouter une ligne vide pour séparer chaque véhicule
            }
        }


        // Supprimer un véhicule
        /// <summary>
        /// Supprime un véhivule en le trouvant dans la flotte à partir de son identifiant puis le retire de la flotte 
        /// </summary>
        static void SupprimerVehicule()
        {
            Console.WriteLine("Entrez l'immatriculation du véhicule à supprimer :");
            string immat = Console.ReadLine();
            Vehicules vehiculeToRemove = flotte.Find(v => v.Immat == immat);

            if (vehiculeToRemove != null)
            {
                flotte.Remove(vehiculeToRemove);
                Console.WriteLine($"Le véhicule avec immatriculation {immat} a été supprimé.");
            }
            else
            {
                Console.WriteLine($"Aucun véhicule trouvé avec l'immatriculation {immat}.");
            }
        }
        #endregion
        #region gestion de la trésorerie (bonus)
        /// <summary>
        /// Permet de payer une commande en attente avec application des remises et mise à jour de la trésorerie
        /// </summary>
        /// <param name="tresorerie">Instance de la trésorerie</param>
        static void PayerCommande(Tresorerie tresorerie)
        {
            // Filtrer les commandes non payées
            var commandesEnAttente = commandes.Where(c => !c.EstPaye).ToList();
            if (commandesEnAttente.Count == 0)
            {
                Console.WriteLine("Aucune commande en attente de paiement.");
                return;
            }

            Console.WriteLine("\nCommandes en attente de paiement :");
            for (int i = 0; i < commandesEnAttente.Count; i++)
            {
                var commande = commandesEnAttente[i];
                Console.WriteLine($"{i + 1}. Client: {commande.Client.Nom}, " +
                                 $"Trajet: {commande.VilleDepart} → {commande.VilleArrivee}, " +
                                 $"Date: {commande.Date.ToShortDateString()}, " +
                                 $"Prix: {commande.Prix:F2}$");
            }

            Console.Write("\nChoisissez le numéro de la commande à payer (0 pour annuler) : ");
            if (int.TryParse(Console.ReadLine(), out int choix) && choix > 0 && choix <= commandesEnAttente.Count)
            {
                var commande = commandesEnAttente[choix - 1];
                Client client = commande.Client;
                double prixAvantRemise = commande.Prix;
                double tauxRemise = tresorerie.CalculerTauxRemise(client);

                // Afficher les détails de la remise
                Console.WriteLine($"\nDétails du paiement pour {client.Nom}:");
                Console.WriteLine($"Montant original: {prixAvantRemise:F2}$");
                Console.WriteLine($"Montant cumulé d'achats actuel du client: {client.MontantAchats:F2}$");

                if (tauxRemise > 0)
                {
                    double montantRemise = prixAvantRemise * tauxRemise;
                    Console.WriteLine($"Remise fidélité ({tauxRemise * 100:F0}%): -{montantRemise:F2}$");
                }
                else
                {
                    Console.WriteLine("Remise fidélité: 0$ (client non éligible)");
                }

                // Effectuer le paiement avec remise
                // La méthode Payer s'occupe d'appliquer la remise et d'ajouter la commande à la trésorerie
                commande.Payer(tresorerie);

                // Afficher le nouveau prix et le nouveau montant d'achats du client
                Console.WriteLine($"Montant final: {commande.Prix:F2}$");
                Console.WriteLine($"Nouveau montant cumulé d'achats du client: {client.MontantAchats:F2}$");
                Console.WriteLine("Paiement effectué avec succès!");

                // Sauvegarder les clients pour persister les montants d'achats mis à jour
                SauvegarderClients();
            }
            else
            {
                Console.WriteLine("Opération annulée ou choix invalide.");
            }
        }
        #endregion
    }
}


