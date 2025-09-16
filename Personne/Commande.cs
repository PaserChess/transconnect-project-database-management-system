using SALIBA_SERRIER_TRAN_TransConnectProjet.Locomotion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet.Personne
{
    public class Commande 
    {
        #region attributs, constructeurs et fonctions associées
        public Client client;
        public string villeDepart;
        public string villeArrivee;
        public DateTime date;
        public double prix;
        public Salarie chauffeur;
        public Vehicules vehicule;
        public bool estPaye;
        public double montantRemise=0;


            public Commande(Client client, string villeDepart, string villeArrivee, DateTime date, double prix, Salarie chauffeur, Vehicules vehicule, bool estPaye)
            {
                this.client = client;
                this.villeDepart = villeDepart;
                this.villeArrivee = villeArrivee;
                this.date = date;
                this.prix = prix;
                this.chauffeur = chauffeur;
                this.vehicule = vehicule;
                this.estPaye = estPaye;
            }
        
        public Client Client
        {
            get { return client; }
            set { this.client = value; }
        }

        public string VilleDepart
        {
            get { return villeDepart; }
            set { this.villeDepart = value; }
        }

        public string VilleArrivee
        {
            get { return villeArrivee; }
            set { this.villeArrivee = value;}
        }

        public DateTime Date
        {
            get { return date; }
            set { this.date = value; }
        }

        public double Prix
        {
            get { return prix; }
            set { this.prix = value; }
        }
        public Vehicules Vehicule
        {
            get{ return vehicule; }
            set { vehicule = value; }
            
        }

        public Salarie Chauffeur
        {
            get { return chauffeur; }
            set { this.chauffeur = value;}
        }
        public bool EstPaye
        {
            get { return estPaye;}
            set { this.estPaye = value;}
        }
        public double MontantRemise
        {
            get { return montantRemise; }
            set { montantRemise = value;}
        }
        #endregion

        /// <summary>
        /// Applique une remise à la commande
        /// </summary>
        /// <param name="montantRemise">Le montant de la remise à appliquer</param>
        /// <summary>
        /// Applique une remise à la commande
        /// </summary>
        /// <param name="montantRemise">Le montant de la remise à appliquer</param>
        public void AppliquerRemise(double montantRemise)
        {
            // Vérification que la remise n'a pas déjà été appliquée
            // ou que le montant n'est pas nul ou négatif
            if (MontantRemise > 0 || montantRemise <= 0)
                return;

            MontantRemise = montantRemise;
            prix -= montantRemise;
        }

        /// <summary>
        /// Marque la commande comme payée et met à jour le montant d'achats du client
        /// </summary>
        /// <param name="tresorerie">La trésorerie qui va traiter le paiement</param>
        /// <summary>
        /// Marque la commande comme payée et met à jour le montant d'achats du client et la trésorerie
        /// </summary>
        /// <param name="tresorerie">La trésorerie qui va traiter le paiement</param>
        public void Payer(Tresorerie tresorerie)
        {
            if (!estPaye)
            {
                // Sauvegarder le prix avant remise pour le calcul
                double prixAvantRemise = prix;

                // Application de la remise si le client est éligible
                double prixFinal = tresorerie.AppliquerRemise(this);

                // Marquer comme payée
                estPaye = true;

                // Ajouter à la trésorerie
                tresorerie.AjouterCommandePayee(this);

                // Mettre à jour le montant d'achats du client
                // Important: on ajoute le prix après remise
                client.MontantAchats += prixFinal;

                // Mise à jour du prix final après remise
                prix = prixFinal;
            }
        }

    }

}

