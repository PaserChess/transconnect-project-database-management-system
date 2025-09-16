using SALIBA_SERRIER_TRAN_TransConnectProjet.Personne;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet
{
    public class Tresorerie
    {
        // Liste des commandes payées
        private List<Commande> commandesPayees;

        // Constantes pour le système de remise
        private const double SEUIL_FIDELITE = 5000.0;
        private const double TAUX_REMISE_BASE = 0.05; // 5%
        private const double TAUX_REMISE_MAX = 0.20; // 20%

        /// <summary>
        /// Constructeur qui initialise la trésorerie
        /// </summary>
        /// <param name="commandes">Liste des commandes existantes</param>
        public Tresorerie(List<Commande> commandes)
        {
            // Filtre pour ne garder que les commandes payées
            commandesPayees = commandes.Where(c => c.EstPaye).ToList();
        }

        /// <summary>
        /// Calcule le chiffre d'affaires total de l'entreprise
        /// </summary>
        /// <returns>Le montant total des commandes payées</returns>
        public double CalculerChiffreAffaires()
        {
            return commandesPayees.Sum(c => c.Prix);
        }

        /// <summary>
        /// Ajoute une commande payée à la trésorerie
        /// </summary>
        /// <param name="commande">La commande à ajouter</param>
        public void AjouterCommandePayee(Commande commande)
        {
            if (commande.EstPaye)
            {
                commandesPayees.Add(commande);
            }
        }

        /// <summary>
        /// Calcule le taux de remise pour un client en fonction de son montant d'achats cumulés
        /// </summary>
        /// <param name="client">Le client concerné</param>
        /// <returns>Le taux de remise applicable (entre 0 et TAUX_REMISE_MAX)</returns>
        public double CalculerTauxRemise(Client client)
        {
            // Si le client n'a pas atteint le seuil de fidélité, pas de remise
            if (client.MontantAchats < SEUIL_FIDELITE)
                return 0;

            // Calcul du nombre de paliers de 5000€ atteints
            int nombrePaliers = (int)(client.MontantAchats / SEUIL_FIDELITE);

            // Calcul du taux de remise (5% par palier)
            double tauxRemise = nombrePaliers * TAUX_REMISE_BASE;

            // Limitation au taux maximum de 20%
            return Math.Min(tauxRemise, TAUX_REMISE_MAX);
        }

        /// <summary>
        /// Applique la remise à une commande en fonction de la fidélité du client
        /// </summary>
        /// <param name="commande">La commande concernée</param>
        /// <returns>Le nouveau prix après remise</returns>
        /// <summary>
        /// Applique la remise à une commande en fonction de la fidélité du client
        /// </summary>
        /// <param name="commande">La commande concernée</param>
        /// <returns>Le nouveau prix après remise</returns>
        public double AppliquerRemise(Commande commande)
        {
            // Calculer le taux de remise en fonction du montant d'achats cumulés du client
            double tauxRemise = CalculerTauxRemise(commande.Client);

            // Si pas de remise, retourner le prix original
            if (tauxRemise <= 0)
                return commande.Prix;

            // Calculer le montant de la remise
            double remise = commande.Prix * tauxRemise;

            // Appliquer la remise à la commande
            commande.AppliquerRemise(remise);

            // Retourner le nouveau prix après remise
            return commande.Prix;
        }

        /// <summary>
        /// Génère un rapport de trésorerie avec les informations financières importantes
        /// </summary>
        public void GenererRapportTresorerie()
        {
            double chiffreAffaires = CalculerChiffreAffaires();
            int nombreCommandesPayees = commandesPayees.Count;
            double moyenneParCommande = nombreCommandesPayees > 0 ? chiffreAffaires / nombreCommandesPayees : 0;
            double totalRemises = commandesPayees.Sum(c => c.MontantRemise);

            Console.WriteLine("\n----- RAPPORT DE TRÉSORERIE -----");
            Console.WriteLine($"Chiffre d'affaires total: {chiffreAffaires:F2}€");
            Console.WriteLine($"Remises accordées: {totalRemises:F2}€");
            Console.WriteLine($"Chiffre d'affaires net: {(chiffreAffaires - totalRemises):F2}€");
            Console.WriteLine($"Nombre de commandes payées: {nombreCommandesPayees}");
            Console.WriteLine($"Montant moyen par commande: {moyenneParCommande:F2}€");
            Console.WriteLine("------------------------------");
        }

        /// <summary>
        /// Identifie et affiche les clients éligibles à une remise
        /// </summary>
        /// <param name="clients">Liste des clients</param>
        public void AfficherClientsAvecRemise(List<Client> clients)
        {
            Console.WriteLine("\n----- CLIENTS ÉLIGIBLES À UNE REMISE -----");

            var clientsAvecRemise = clients.Where(c => CalculerTauxRemise(c) > 0)
                                           .OrderByDescending(c => c.MontantAchats)
                                           .ToList();

            if (clientsAvecRemise.Count == 0)
            {
                Console.WriteLine("Aucun client n'est éligible à une remise actuellement.");
                return;
            }

            foreach (var client in clientsAvecRemise)
            {
                double tauxRemise = CalculerTauxRemise(client);
                Console.WriteLine($"{client.Nom} {client.Prenom}: {client.MontantAchats:F2}€ d'achats - Remise: {tauxRemise * 100:F0}%");
            }

            Console.WriteLine("------------------------------");
        }
    }
}