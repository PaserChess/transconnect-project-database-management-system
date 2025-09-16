using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Net.Mime.MediaTypeNames;
using System.Security.Cryptography;
using System.Xml.Linq;
using SkiaSharp;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet.GPS
{
    public class Graphe
    {
        #region Attributs + Propriétés + Constructeur
        private List<Noeud> villes;
        private List<Lien> trajets;
        private int[,] matriceAdja;
        public Graphe(List<Noeud> villes = null, List<Lien> trajets = null)
        {
            if (villes == null) this.villes = new List<Noeud>();
            else this.villes = villes;

            if (trajets == null) this.trajets = new List<Lien>();
            else this.trajets = trajets;

            this.matriceAdja = GenererMatriceAdj();
        }
        public Graphe(string docCSV)
        {
            CreerGrapheCSV(docCSV);
            this.matriceAdja = GenererMatriceAdj();
        }
        public List<Noeud> Villes { get { return villes; } }
        public List<Lien> Trajets { get { return trajets; } }
        #endregion

        #region Méthodes
        public override string ToString()
        {
            string rep = "------------ Affichage des villes ------------\n";
            this.villes.Sort((x, y) => x.Nom.CompareTo(y.Nom));
            this.villes.ForEach(x => rep += x.ToString() + "\n");
            rep += "\n------------ Affichage des trajets ------------\n";
            this.trajets.ForEach(x => rep += x.ToString() + "\n\n");
            rep += $"------------ Matrice d'adjacence associée à ces trajets ------------ \n" + AfficherMatriceAdj();
            return rep;
        }
        private void ReinitialisationVisite()
        {
            this.villes.ForEach(x => x.Visite = false);
        }
        /// <summary>
        /// Donne la distance du plus court chemin entre un Noeud de départ et un Noeud d'arrivée
        /// </summary>
        /// <param name="villeDepart">Noeud de départ</param>
        /// <param name="villeArrivee">Noeud d'arrivée</param>
        /// <returns>Une distance sous forme d'un entier</returns>
        public int ObtenirDistance(string villeDepart,string villeArrivee)
        {
            // Normaliser les noms de villes (capitaliser la première lettre)
            villeDepart = char.ToUpper(villeDepart[0]) + villeDepart.Substring(1).ToLower();
            villeArrivee = char.ToUpper(villeArrivee[0]) + villeArrivee.Substring(1).ToLower();

            List<Noeud> etapes = Dijkstra(villeDepart, villeArrivee);

            //List<Noeud> etapes = BellmanFord(villeDepart, villeArrivee);
            //List<Noeud> etapes = FloydWarshall(villeDepart, villeArrivee);

            int rep = 0;
            if(etapes.Count > 0)
            {
                List<Lien> chemin = FromVillesToTrajets(etapes);
                chemin.ForEach(x => rep += x.Distance);
                DrawGraph(chemin);
                return rep;
            }

            // Si la distance n'existe pas, retourner une valeur par défaut
            Console.WriteLine($"Distance entre {villeDepart} et {villeArrivee} non trouvée. Utilisation d'une distance par défaut de 300 km.");
            return 300;
        }
        /// <summary>
        /// Donne le chemin en liste de Lien selon une liste de Noeud
        /// </summary>
        /// <param name="etapes">Liste de Noeud pour trouver les trajets correspondants</param>
        /// <returns>Le trajet global sous forme d'une liste de Lien</returns>
        private List<Lien> FromVillesToTrajets(List<Noeud> etapes)
        {
            List<Lien> rep = new List<Lien>();
            for (int i=0; i<etapes.Count-1; i++) 
            {
                rep.Add(this.trajets.Find(v=> v.Depart == etapes[i] && v.Arrivee == etapes[i+1]));
            }
            return rep;
        }
        /// <summary>
        /// Ajoute une ville à la liste des villes existantes seulement si elle n'existe pas
        /// </summary>
        /// <param name="nom">nom de la ville a ajouter</param>
        /// <returns>resultat booléen de l'opération</returns>
        public bool AjouterVille(string nom)
        {
            if (string.IsNullOrEmpty(nom)) return false;
            foreach (Noeud ville in this.villes)
            {
                if (ville.Nom == nom) return false; // La ville existe déjà, ne pas l'ajouter
            }
            this.villes.Add(new Noeud(nom));
            return true;
        }
        /// <summary>
        /// Ajoute un trajet à la liste des trajets existants seulement si elle n'existe pas
        /// </summary>
        /// <param name="nom_depart">nom de la ville de départ</param>
        /// <param name="nom_arrivee">nom de la ville d'arrivée</param>
        /// <param name="distance">distance en kilomètres séparants les deux villes</param>
        /// <returns>resultat booléen de l'opération</returns>
        public bool AjouterTrajet(string nom_depart, string nom_arrivee, int distance)
        {
            if (string.IsNullOrEmpty(nom_depart) || string.IsNullOrEmpty(nom_arrivee) || distance <= 0) return false;
            Lien nouveauLien = new Lien(nom_depart, nom_arrivee, distance);
            foreach (Lien lien in trajets)
            {
                if (lien == nouveauLien) return false;
            }
            trajets.Add(nouveauLien);

            return true;
        }
        /// <summary>
        /// Permet de générer un Graphe à partir de d'un document CSV de la forme >
        /// Colonne A : ville de départ
        /// Colonne B : ville d'arrivée
        /// Colonne C : distance en kilomètre entre les deux
        /// </summary>
        /// <param name="docCSV">nom du document CSV sans le ".csv" à la fin</param>
        public void CreerGrapheCSV(string docCSV)
        {
            this.villes = new List<Noeud>();
            this.trajets = new List<Lien>();
            try
            {
                using (StreamReader reader = new StreamReader(docCSV + ".csv"))
                {
                    string line = reader.ReadLine(); // ignore les (en-têtes)
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] values = line.Split(';');
                        if (values.Length >= 3)
                        {
                            string villeDepart = values[0].Trim(); //traite les espaces blancs
                            string villeArrivee = values[1].Trim();

                            // Essayer de convertir la distance en entier
                            if (int.TryParse(values[2].Trim(), out int distance))
                            {
                                AjouterVille(villeDepart);
                                AjouterVille(villeArrivee);
                                AjouterTrajet(villeDepart, villeArrivee, distance);
                            }
                        }
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la lecture du fichier CSV : {ex.Message}");
            }
        }
        /// <summary>
        /// Génère la matrice d'adjacence, utilisée dans le constructeur
        /// </summary>
        /// <returns>matrice d'adjacence int[,]</returns>
        public int[,] GenererMatriceAdj()
        {
            List<Noeud> villesOrdonnees = this.villes.OrderBy(v => v.Nom).ToList();
            int nombreVilles = villesOrdonnees.Count;
            int[,] matriceAdj = new int[nombreVilles, nombreVilles];

            // Initialiser la matrice avec -1 (pas de trajet)
            for (int i = 0; i < nombreVilles; i++)
            {
                for (int j = 0; j < nombreVilles; j++) matriceAdj[i, j] = -1;
            }

            // Remplir la matrice avec les distances des trajets
            foreach (Lien trajet in trajets)
            {
                int indexDepart = villesOrdonnees.FindIndex(v => v.Nom == trajet.Depart.Nom);
                int indexArrivee = villesOrdonnees.FindIndex(v => v.Nom == trajet.Arrivee.Nom);
                if (indexDepart != -1 && indexArrivee != -1) matriceAdj[indexDepart, indexArrivee] = trajet.Distance;
            }

            // Mettre la distance à soi-même à 0
            for (int i = 0; i < nombreVilles; i++) matriceAdj[i, i] = 0;
            return matriceAdj;
        }
        /// <summary>
        /// Affiche la matrice
        /// </summary>
        public string AfficherMatriceAdj()
        {
            int taille = this.matriceAdja.GetLength(0);
            List<Noeud> villesOrdonnees = this.villes.OrderBy(v => v.Nom).ToList();
            string output = "";

            // Déterminer la largeur maximale des noms de ville
            int maxWidth = 0;
            foreach (var ville in villesOrdonnees)
            {
                if (ville.Nom.Length > maxWidth)
                {
                    maxWidth = ville.Nom.Length;
                }
            }
            int columnWidth = maxWidth + 2; // Ajouter un espace de chaque côté pour le centrage

            // Afficher les noms des colonnes (villes d'arrivée)
            output += "".PadRight(columnWidth); // Espace pour aligner avec les noms de lignes
            foreach (var ville in villesOrdonnees)
            {
                output += $"{ville.Nom.PadLeft(columnWidth / 2 + ville.Nom.Length / 2).PadRight(columnWidth)}";
            }
            output += "\n";

            // Afficher la ligne de séparation
            output += new string('-', taille * columnWidth + columnWidth) + "\n";

            // Afficher les lignes (villes de départ) et les distances
            for (int i = 0; i < taille; i++)
            {
                output += $"{villesOrdonnees[i].Nom.PadLeft(columnWidth / 2 + villesOrdonnees[i].Nom.Length / 2).PadRight(columnWidth)}";
                for (int j = 0; j < taille; j++)
                {
                    string valeur = this.matriceAdja[i, j].ToString();
                    output += $"{valeur.PadLeft(columnWidth / 2 + valeur.Length / 2).PadRight(columnWidth)}";
                }
                output += "\n";
            }

            return output;
        }
        /// <summary>
        /// Algorithme de Parcours en Largeur (BFS)
        /// </summary>
        /// <param name="nomDepart">Nom du noeud de départ</param>
        public List<Noeud> ParcoursLargeur(string nomDepart)
        {
            ReinitialisationVisite(); // Réinitialiser l'état de visite des nœuds
            List<Noeud> ordreVisite = new List<Noeud>();
            Queue<Noeud> reprendre = new Queue<Noeud>();

            Noeud depart = this.villes.Find(v => v.Nom == nomDepart);
            if (depart == null)
            {
                Console.WriteLine("Ville de départ non trouvée.");
                return new List<Noeud>();
            }

            depart.Visite = true;
            ordreVisite.Add(depart);
            reprendre.Enqueue(depart);

            while (reprendre.Count > 0)
            {
                Noeud[] voisins = GetVoisin(reprendre.Dequeue());
                foreach (Noeud voi in voisins)
                {
                    if (this.villes.Find(x => x.Nom == voi.Nom).Visite == false)
                    {
                        reprendre.Enqueue(voi);
                        this.villes.Find(x => x.Nom == voi.Nom).Visite = true;
                        ordreVisite.Add(voi);
                    }
                }
            }
            return ordreVisite;
        }

        /// <summary>
        /// Algorithme de Parcours en Profondeur (DFS) - Version récursive
        /// </summary>
        /// <param name="nomDepart">Nom du noeud de départ</param>
        public List<Noeud> ParcoursProfondeur(string nomDepart)
        {
            ReinitialisationVisite(); // Réinitialiser l'état de visite des nœuds
            List<Noeud> ordreVisite = new List<Noeud>();

            Noeud depart = this.villes.Find(v => v.Nom == nomDepart);
            if (depart == null)
            {
                Console.WriteLine("Ville de départ non trouvée.");
                return new List<Noeud>();
            }

            ParcoursProfondeurRecursif(depart, ordreVisite);
            return ordreVisite;
        }

        private void ParcoursProfondeurRecursif(Noeud courant, List<Noeud> ordreVisite)
        {
            this.villes.Find(x => x.Nom == courant.Nom).Visite = true;
            ordreVisite.Add(courant);

            foreach (Lien lien in this.trajets.FindAll(l => l.Depart == courant))
            {
                Noeud voisin = lien.Arrivee;
                if (!this.villes.Find(x => x.Nom == voisin.Nom).Visite)
                {
                    ParcoursProfondeurRecursif(voisin, ordreVisite);
                }
            }
        }
        /// <summary>
        /// Renvoie toutes les Noeud voisins du Noeud en paramètre dans le contexte du graphe.
        /// </summary>
        /// <param name="debut">Base pour obtenir les voisins</param>
        /// <returns>Les voisins sous tableau de Noeud</returns>
        private Noeud[] GetVoisin(Noeud debut)
        {
            List<Noeud> rep = new List<Noeud>();
            (this.trajets.FindAll(x => x.Depart.Nom == debut.Nom)).ForEach(x => rep.Add(x.Arrivee));
            return rep.ToArray();
        }

        /// <summary>
        /// Détermine si le graphe est connexe
        /// </summary>
        /// <returns>bool</returns>
        public bool EstConnexe()
        {
            if (this.villes.Count == 0) return true; // Un graphe vide est considéré comme connexe

            ParcoursLargeur(this.villes[0].Nom); // Ou ParcoursProfondeur, les deux fonctionnent
            return this.villes.All(v => v.Visite);
        }

        /// <summary>
        /// Vérifie si le graphe contient des cycles
        /// </summary>
        /// <returns>bool</returns>
        public bool ContientCycle()
        {
            ReinitialisationVisite();
            HashSet<Noeud> enCours = new HashSet<Noeud>();
            HashSet<Noeud> termine = new HashSet<Noeud>();

            foreach (Noeud noeud in this.villes)
            {
                if (!noeud.Visite)
                {
                    if (DetecterCycleDFS(noeud, enCours, termine))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private bool DetecterCycleDFS(Noeud noeud, HashSet<Noeud> enCours, HashSet<Noeud> termine)
        {
            noeud.Visite = true;
            enCours.Add(noeud);

            foreach (Lien lien in this.trajets.Where(l => l.Depart == noeud))
            {
                Noeud voisin = lien.Arrivee;
                if (enCours.Contains(voisin))
                {
                    return true; // Cycle détecté
                }
                if (!voisin.Visite)
                {
                    if (DetecterCycleDFS(voisin, enCours, termine))
                    {
                        return true;
                    }
                }
            }
            enCours.Remove(noeud);
            termine.Add(noeud);
            return false;
        }
        /// <summary>
        /// Vérifie qu'il existe un chemin entre une ville de départ et une ville d'arrivée
        /// </summary>
        /// <param name="nomDebut">nom de la ville de départ</param>
        /// <param name="nomFin">nom de la ville d'arrivée</param>
        /// <returns>True s'il existe un chemin, false sinon</returns>
        private bool Atteignable(string nomDebut, string nomFin)
        {
            ReinitialisationVisite();
            ParcoursLargeur(nomDebut);
            return this.villes.Find(v => v.Nom == nomDebut).Visite && this.villes.Find(v => v.Nom == nomFin).Visite;
        }
        /// <summary>
        /// Algorithme de Dijkstra pour trouver le plus court chemin entre deux noeuds
        /// </summary>
        /// <param name="nomDebut">Nom du noeud de départ</param>
        /// <param name="nomFin">Nom du noeud d'arrivée</param>
        /// <returns>Liste des noeuds formant le chemin le plus court</returns>
        public List<Noeud> Dijkstra(string nomDebut, string nomFin)
        {
            // On vérifie que les noeuds existent
            Noeud noeudDebut = this.villes.Find(v => v.Nom == nomDebut);
            Noeud noeudFin = this.villes.Find(v => v.Nom == nomFin);
            if (noeudDebut == null || noeudFin == null)
            {
                Console.WriteLine("Un des noeuds spécifiés n'existe pas.");
                return new List<Noeud>();
            }

            // On vérifie qu'il existe un parcours entre les deux villes
            if (!Atteignable(nomDebut, nomFin)) return new List<Noeud>();

            ReinitialisationVisite();
            Dictionary<string, int> distances = new Dictionary<string, int>(); //distances minimales de nomDebut aux autres villes
            Dictionary<string, string> predecesseurs = new Dictionary<string, string>(); //prédécesseurs de chaque noeud du chemin le plus court

            // File de priorité pour sélectionner le noeud avec la distance minimale
            PriorityQueue<string, int> filePriorite = new PriorityQueue<string, int>();

            // Initialiser les distances
            foreach (Noeud ville in this.villes)
            {
                distances[ville.Nom] = int.MaxValue;  // On initialise à l'infini comme quand on fait sur papier 
                predecesseurs[ville.Nom] = null;
            }

            // La distance du noeud de départ à lui-même est 0, par la méthode de l'algo
            distances[nomDebut] = 0;
            filePriorite.Enqueue(nomDebut, 0);

            // Algorithme de Dijkstra
            while (filePriorite.Count > 0)
            {
                string nomCourant = filePriorite.Dequeue();
                Noeud noeudCourant = this.villes.Find(v => v.Nom == nomCourant);

                // Si on a atteint le noeud final, on peut s'arrêter
                if (nomCourant == nomFin)
                    break;

                // Marquer comme visité
                this.villes.Find(v => v.Nom == nomCourant).Visite = true;

                // Parcourir tous les voisins du noeud courant
                foreach (Lien lien in this.trajets.FindAll(l => l.Depart.Nom == nomCourant))
                {
                    string nomVoisin = lien.Arrivee.Nom;
                    int distanceViaLien = distances[nomCourant] + lien.Distance;

                    // Si on trouve un chemin plus court
                    if (distanceViaLien < distances[nomVoisin])
                    {
                        distances[nomVoisin] = distanceViaLien;
                        predecesseurs[nomVoisin] = nomCourant;

                        // Ajouter ou mettre à jour le voisin dans la file de priorité
                        filePriorite.Enqueue(nomVoisin, distanceViaLien);
                    }
                }
            }

            // Reconstruire le chemin à partir des prédécesseurs
            List<Noeud> chemin = new List<Noeud>();
            string nom = nomFin;

            // Reconstruire le chemin en remontant les prédécesseurs
            while (nom != null)
            {
                chemin.Insert(0, this.villes.Find(v => v.Nom == nom));
                nom = predecesseurs[nom];
            }

            return chemin;
        }

        /// <summary>
        /// Algorithme de Bellman-Ford pour trouver le plus court chemin entre deux noeuds
        /// Fonctionne même avec des poids négatifs
        /// </summary>
        /// <param name="nomDebut">Nom du noeud de départ</param>
        /// <param name="nomFin">Nom du noeud d'arrivée</param>
        /// <returns>Liste des noeuds formant le chemin le plus court</returns>
        public List<Noeud> BellmanFord(string nomDebut, string nomFin)
        {
            // Vérifier que les noeuds existent
            Noeud noeudDebut = this.villes.Find(v => v.Nom == nomDebut);
            Noeud noeudFin = this.villes.Find(v => v.Nom == nomFin);
            if (noeudDebut == null || noeudFin == null)
            {
                Console.WriteLine("Un des noeuds spécifiés n'existe pas.");
                return new List<Noeud>();
            }

            // Vérifier qu'il existe un parcours entre les deux villes
            if (!Atteignable(nomDebut, nomFin)) return new List<Noeud>();

            ReinitialisationVisite();
            Dictionary<string, int> distances = new Dictionary<string, int>(); //distances minimales de nomDebut aux autres villes
            Dictionary<string, string> predecesseurs = new Dictionary<string, string>(); //prédécesseurs de chaque noeud du chemin le plus court

            // Initialiser les distances
            foreach (Noeud ville in this.villes)
            {
                distances[ville.Nom] = int.MaxValue;  // Infini
                predecesseurs[ville.Nom] = null;
            }

            // Distance du noeud de départ à lui-même est 0
            distances[nomDebut] = 0;

            // Relaxation des arêtes |V| - 1 fois
            int nbNoeuds = this.villes.Count;
            for (int i = 0; i < nbNoeuds - 1; i++)
            {
                bool changement = false;

                // Pour chaque arête
                foreach (Lien lien in this.trajets)
                {
                    string u = lien.Depart.Nom;
                    string v = lien.Arrivee.Nom;
                    int poids = lien.Distance;

                    // Si la distance de départ à u n'est pas infinie et si on peut améliorer le chemin vers v
                    if (distances[u] != int.MaxValue && distances[u] + poids < distances[v])
                    {
                        distances[v] = distances[u] + poids;
                        predecesseurs[v] = u;
                        changement = true;
                    }
                }

                // Si aucun changement dans cette itération, on peut s'arrêter
                if (!changement)
                    break;
            }

            // Vérifier s'il y a des cycles de poids négatif
            foreach (Lien lien in this.trajets)
            {
                string u = lien.Depart.Nom;
                string v = lien.Arrivee.Nom;
                int poids = lien.Distance;

                if (distances[u] != int.MaxValue && distances[u] + poids < distances[v])
                {
                    Console.WriteLine("Le graphe contient un cycle de poids négatif.");
                    return new List<Noeud>();
                }
            }

            // Reconstruire le chemin à partir des prédécesseurs
            List<Noeud> chemin = new List<Noeud>();
            string nom = nomFin;


            // Reconstruire le chemin en remontant les prédécesseurs
            while (nom != null)
            {
                chemin.Insert(0, this.villes.Find(v => v.Nom == nom));
                nom = predecesseurs[nom];
            }

            return chemin;
        }

        /// <summary>
        /// Algorithme de Floyd-Warshall pour trouver le plus court chemin entre deux noeuds
        /// Calcule les plus courts chemins entre toutes les paires de noeuds
        /// </summary>
        /// <param name="nomDebut">Nom du noeud de départ</param>
        /// <param name="nomFin">Nom du noeud d'arrivée</param>
        /// <returns>Liste des noeuds formant le chemin le plus court</returns>
        public List<Noeud> FloydWarshall(string nomDebut, string nomFin)
        {
            // Vérifier que les noeuds existent
            Noeud noeudDebut = this.villes.Find(v => v.Nom == nomDebut);
            Noeud noeudFin = this.villes.Find(v => v.Nom == nomFin);
            if (noeudDebut == null || noeudFin == null)
            {
                Console.WriteLine("Un des noeuds spécifiés n'existe pas.");
                return new List<Noeud>();
            }

            // Vérifier qu'il existe un parcours entre les deux villes
            if (!Atteignable(nomDebut, nomFin)) return new List<Noeud>();

            ReinitialisationVisite();

            int n = this.villes.Count;
            List<Noeud> villesOrdonnees = this.villes.OrderBy(v => v.Nom).ToList();

            // Matrices pour stocker les distances et les intermédiaires
            int[,] dist = new int[n, n];
            int[,] next = new int[n, n];

            // Initialiser les matrices
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    // Distance infinie par défaut
                    dist[i, j] = int.MaxValue;
                    next[i, j] = -1;  // Pas d'intermédiaire
                }
                // Distance à soi-même est 0
                dist[i, i] = 0;
            }

            // Initialiser les distances directes à partir des trajets
            foreach (Lien lien in this.trajets)
            {
                int i = villesOrdonnees.FindIndex(v => v.Nom == lien.Depart.Nom);
                int j = villesOrdonnees.FindIndex(v => v.Nom == lien.Arrivee.Nom);

                if (i != -1 && j != -1)
                {
                    dist[i, j] = lien.Distance;
                    next[i, j] = j;  // Chemin direct
                }
            }

            // Algorithme de Floyd-Warshall
            for (int k = 0; k < n; k++)
            {
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        // Si on peut améliorer le chemin en passant par k
                        if (dist[i, k] != int.MaxValue && dist[k, j] != int.MaxValue &&
                            dist[i, k] + dist[k, j] < dist[i, j])
                        {
                            dist[i, j] = dist[i, k] + dist[k, j];
                            next[i, j] = next[i, k];  // Le prochain noeud du chemin amélioré
                        }
                    }
                }
            }

            // Reconstruire le chemin
            List<Noeud> chemin = new List<Noeud>();
            int indexDebut = villesOrdonnees.FindIndex(v => v.Nom == nomDebut);
            int indexFin = villesOrdonnees.FindIndex(v => v.Nom == nomFin);

            // Si aucun chemin n'existe
            if (dist[indexDebut, indexFin] == int.MaxValue)
            {
                Console.WriteLine("Aucun chemin trouvé.");
                return chemin;
            }

            // Reconstruire le chemin à l'aide de la matrice next
            chemin.Add(villesOrdonnees[indexDebut]);

            while (indexDebut != indexFin)
            {
                indexDebut = next[indexDebut, indexFin];

                // Si pas de chemin
                if (indexDebut == -1)
                {
                    Console.WriteLine("Erreur dans la reconstruction du chemin.");
                    return new List<Noeud>();
                }

                chemin.Add(villesOrdonnees[indexDebut]);
            }

            return chemin;
        }

        //Exemple du code que l'on aurait du avoir avec System.Drawing mais nous n'avons pas réussi à l'implémenter
        /*public void DrawGraph(List<Lien> chemin = null)
        {
            // Dimensions de la fenêtre
            int width = 800;
            int height = 800;
            int margin = 100; // Marge pour éviter que les villes soient trop proches des bords

            // Créer une nouvelle image
            Bitmap bitmap = new Bitmap(width, height);
            Graphics g = Graphics.FromImage(bitmap);

            // Fond blanc
            g.Clear(Color.White);

            // Créer les stylos et pinceaux
            Pen blackPen = new Pen(Color.Black, 2);
            Pen redPen = new Pen(Color.Red, 3);
            Brush greenBrush = new SolidBrush(Color.Green);
            Brush whiteBrush = new SolidBrush(Color.White);
            Brush blackBrush = new SolidBrush(Color.Black);
            Font font = new Font("Arial", 10);
            Font labelFont = new Font("Arial", 8);

            // Configuration des flèches
            blackPen.CustomEndCap = new AdjustableArrowCap(5, 5);
            redPen.CustomEndCap = new AdjustableArrowCap(5, 5);

            // Calculer les positions des villes en cercle
            Dictionary<string, Point> positions = new Dictionary<string, Point>();
            int nombreVilles = this.villes.Count;
            int radius = (Math.Min(width, height) - 2 * margin) / 2;
            int centerX = width / 2;
            int centerY = height / 2;

            for (int i = 0; i < nombreVilles; i++)
            {
                double angle = 2 * Math.PI * i / nombreVilles;
                int x = centerX + (int)(radius * Math.Cos(angle));
                int y = centerY + (int)(radius * Math.Sin(angle));
                positions[this.villes[i].Nom] = new Point(x, y);
            }

            // Créer un dictionnaire pour stocker les trajets déjà dessinés
            Dictionary<(string, string), int> trajetsDessinés = new Dictionary<(string, string), int>();

            // Dessiner les trajets
            foreach (Lien trajet in this.trajets)
            {
                string nomDepart = trajet.Depart.Nom;
                string nomArrivee = trajet.Arrivee.Nom;
                Point depart = positions[nomDepart];
                Point arrivee = positions[nomArrivee];

                // Vérifier si le trajet inverse existe déjà
                bool trajetInverseExiste = trajetsDessinés.ContainsKey((nomArrivee, nomDepart));

                // Compteur pour le nombre de trajets entre ces deux villes
                int count = 0;
                if (trajetsDessinés.ContainsKey((nomDepart, nomArrivee)))
                {
                    count = trajetsDessinés[(nomDepart, nomArrivee)];
                    trajetsDessinés[(nomDepart, nomArrivee)]++;
                }
                else
                {
                    trajetsDessinés[(nomDepart, nomArrivee)] = 1;
                }

                // Calculer les points de contrôle pour courber la ligne
                int offsetX = 0;
                int offsetY = 0;

                // Si un trajet existe déjà entre ces deux villes (dans un sens ou dans l'autre)
                if (trajetInverseExiste || count > 0)
                {
                    // Calculer le vecteur perpendiculaire
                    double dx = arrivee.X - depart.X;
                    double dy = arrivee.Y - depart.Y;
                    double length = Math.Sqrt(dx * dx + dy * dy);
                    double unitPerpX = -dy / length;
                    double unitPerpY = dx / length;

                    // Courbure proportionnelle à la distance
                    int curveFactor = 30 * (count + 1);
                    if (trajetInverseExiste)
                    {
                        curveFactor *= 2;
                    }

                    offsetX = (int)(unitPerpX * curveFactor);
                    offsetY = (int)(unitPerpY * curveFactor);
                }

                // Point de contrôle pour la courbe bezier
                Point controlPoint = new Point(
                    (depart.X + arrivee.X) / 2 + offsetX,
                    (depart.Y + arrivee.Y) / 2 + offsetY
                );

                // Dessiner le trajet avec la couleur appropriée
                bool estDansChemin = false;
                if (chemin != null)
                {
                    foreach (Lien lienChemin in chemin)
                    {
                        if (lienChemin.Depart.Nom == nomDepart && lienChemin.Arrivee.Nom == nomArrivee)
                        {
                            estDansChemin = true;
                            break;
                        }
                    }
                }

                // Points pour la courbe de Bézier
                Point[] bezierPoints = new Point[] { depart, controlPoint, arrivee };

                // Dessiner avec la couleur appropriée
                #endregion
            }
        }*/
        /// <summary>
        /// Dessine le graphe avec les villes en cercle et les trajets comme des flèches
        /// </summary>
        /// <param name="chemin">Liste optionnelle de liens à mettre en évidence en rouge</param>
        public void DrawGraph(List<Lien> chemin = null)
        {
            // Configuration de la surface de dessin
            int width = 800;
            int height = 800;
            SKImageInfo imageInfo = new SKImageInfo(width, height);
            using (SKSurface surface = SKSurface.Create(imageInfo))
            {
                SKCanvas canvas = surface.Canvas;
                canvas.Clear(SKColors.White);

                // Définition des peintures
                using (SKPaint villePaint = new SKPaint { Color = SKColors.Green, Style = SKPaintStyle.Fill })
                using (SKPaint trajetPaint = new SKPaint { Color = SKColors.Black, Style = SKPaintStyle.Stroke, StrokeWidth = 2 })
                using (SKPaint cheminPaint = new SKPaint { Color = SKColors.Red, Style = SKPaintStyle.Stroke, StrokeWidth = 3 })
                using (SKPaint textPaint = new SKPaint { Color = SKColors.Black, TextSize = 16, IsAntialias = true })
                using (SKPaint villeLabelPaint = new SKPaint { Color = SKColors.Blue, TextSize = 14, IsAntialias = true })
                {
                    // Centre du cercle
                    float centerX = width / 2;
                    float centerY = height / 2;
                    float radius = Math.Min(width, height) * 0.4f; // Rayon du cercle où les villes seront placées

                    // Trier les villes pour un affichage cohérent
                    List<Noeud> villesOrdonnees = this.villes.OrderBy(v => v.Nom).ToList();
                    int nbrVilles = villesOrdonnees.Count;

                    // Calculer les positions des villes en cercle
                    Dictionary<string, SKPoint> positionsVilles = new Dictionary<string, SKPoint>();
                    float angleStep = 2 * (float)Math.PI / nbrVilles;

                    for (int i = 0; i < nbrVilles; i++)
                    {
                        float angle = i * angleStep;
                        float x = centerX + radius * (float)Math.Cos(angle);
                        float y = centerY + radius * (float)Math.Sin(angle);

                        // Stocker la position
                        positionsVilles[villesOrdonnees[i].Nom] = new SKPoint(x, y);

                        // Dessiner la ville (carré vert)
                        float villeSize = 12;
                        canvas.DrawRect(x - villeSize / 2, y - villeSize / 2, villeSize, villeSize, villePaint);

                        // Dessiner le nom de la ville
                        string nomVille = villesOrdonnees[i].Nom;
                        SKRect textBounds = new SKRect();
                        villeLabelPaint.MeasureText(nomVille, ref textBounds);

                        // Décaler légèrement le texte par rapport à la ville pour éviter les chevauchements
                        float textX = x - textBounds.Width / 2;
                        float textY = y - villeSize / 2 - 5; // Positionner au-dessus du carré

                        canvas.DrawText(nomVille, textX, textY, villeLabelPaint);
                    }

                    // Dictionnaire pour suivre les trajets bidirectionnels
                    Dictionary<string, int> trajetCount = new Dictionary<string, int>();

                    // Dessiner les trajets
                    foreach (Lien trajet in this.trajets)
                    {
                        if (!positionsVilles.ContainsKey(trajet.Depart.Nom) || !positionsVilles.ContainsKey(trajet.Arrivee.Nom))
                            continue;

                        SKPoint start = positionsVilles[trajet.Depart.Nom];
                        SKPoint end = positionsVilles[trajet.Arrivee.Nom];

                        // Vérifier si c'est un trajet bidirectionnel
                        string trajetKey = $"{trajet.Depart.Nom}_{trajet.Arrivee.Nom}";
                        string trajetInverse = $"{trajet.Arrivee.Nom}_{trajet.Depart.Nom}";

                        // Incrémenter le compteur pour ce trajet
                        if (!trajetCount.ContainsKey(trajetKey))
                            trajetCount[trajetKey] = 0;
                        trajetCount[trajetKey]++;

                        // Vérifier si le trajet inverse existe également
                        bool estBidirectionnel = trajetCount.ContainsKey(trajetInverse);

                        // Calculer le décalage pour les trajets bidirectionnels
                        float offsetX = 0;
                        float offsetY = 0;

                        if (estBidirectionnel)
                        {
                            // Calculer un vecteur perpendiculaire pour décaler les chemins
                            float dx = end.X - start.X;
                            float dy = end.Y - start.Y;
                            float length = (float)Math.Sqrt(dx * dx + dy * dy);

                            if (length > 0)
                            {
                                // Normaliser et décaler
                                float offset = 10.0f; // Distance de décalage
                                offsetX = -dy / length * offset;
                                offsetY = dx / length * offset;
                            }
                        }

                        // Appliquer le décalage
                        SKPoint startOffset = new SKPoint(start.X + offsetX, start.Y + offsetY);
                        SKPoint endOffset = new SKPoint(end.X + offsetX, end.Y + offsetY);

                        // Déterminer si ce trajet fait partie du chemin à mettre en évidence
                        bool estDansChemin = false;
                        if (chemin != null)
                        {
                            foreach (Lien lienChemin in chemin)
                            {
                                if (lienChemin.Depart.Nom == trajet.Depart.Nom && lienChemin.Arrivee.Nom == trajet.Arrivee.Nom)
                                {
                                    estDansChemin = true;
                                    break;
                                }
                            }
                        }

                        // Dessiner la flèche avec la couleur appropriée
                        DrawArrow(canvas, startOffset, endOffset, estDansChemin ? cheminPaint : trajetPaint);

                        // Dessiner la distance au milieu du trajet
                        float midX = (startOffset.X + endOffset.X) / 2;
                        float midY = (startOffset.Y + endOffset.Y) / 2;

                        string distanceText = trajet.Distance.ToString();
                        SKRect textBounds = new SKRect();
                        textPaint.MeasureText(distanceText, ref textBounds);

                        // Ajouter un fond blanc pour améliorer la lisibilité
                        SKRect backRect = new SKRect(
                            midX - textBounds.Width / 2 - 2,
                            midY - textBounds.Height / 2 - 2,
                            midX + textBounds.Width / 2 + 2,
                            midY + textBounds.Height / 2 + 2
                        );
                        canvas.DrawRect(backRect, new SKPaint { Color = SKColors.White });

                        // Dessiner le texte de distance
                        canvas.DrawText(distanceText, midX - textBounds.Width / 2, midY + textBounds.Height / 2, textPaint);
                    }

                    // Enregistrer l'image
                    using (SKImage image = surface.Snapshot())
                    using (SKData data = image.Encode(SKEncodedImageFormat.Png, 100))
                    using (FileStream stream = File.OpenWrite("graphe.png"))
                    {
                        data.SaveTo(stream);
                    }
                }
            }

            Console.WriteLine("Graphe dessiné et enregistré dans graphe.png");
        }

        /// <summary>
        /// Dessine une flèche entre deux points
        /// </summary>
        private void DrawArrow(SKCanvas canvas, SKPoint start, SKPoint end, SKPaint paint)
        {
            // Dessiner la ligne principale
            canvas.DrawLine(start, end, paint);

            // Calculer les points pour la pointe de flèche
            float arrowSize = 10.0f;
            float dx = end.X - start.X;
            float dy = end.Y - start.Y;
            float length = (float)Math.Sqrt(dx * dx + dy * dy);

            if (length < 1)
                return; // Éviter la division par zéro

            // Normaliser
            dx /= length;
            dy /= length;

            // Point final légèrement en amont pour éviter de chevaucher le carré de destination
            float adjustedEndX = end.X - dx * 8;
            float adjustedEndY = end.Y - dy * 8;

            // Les deux points formant la pointe de flèche
            float x1 = adjustedEndX - arrowSize * dx + arrowSize * dy * 0.5f;
            float y1 = adjustedEndY - arrowSize * dy - arrowSize * dx * 0.5f;
            float x2 = adjustedEndX - arrowSize * dx - arrowSize * dy * 0.5f;
            float y2 = adjustedEndY - arrowSize * dy + arrowSize * dx * 0.5f;

            // Dessiner la pointe de flèche
            using (SKPath arrowHead = new SKPath())
            {
                arrowHead.MoveTo(adjustedEndX, adjustedEndY);
                arrowHead.LineTo(x1, y1);
                arrowHead.LineTo(x2, y2);
                arrowHead.Close();
                canvas.DrawPath(arrowHead, paint);
            }
        }

        #endregion
    }
}