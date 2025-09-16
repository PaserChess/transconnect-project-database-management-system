using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet.Personne
{
    public class Salarie : Personne
    {
        private string poste;
        private float anciennete;
        private Salarie successeur;
        private Salarie frere;

        // Constructeur avec des valeurs par défaut
        public Salarie(int numSS, string nom, string prenom, string dateNaissance, string adressePostale, string adresseMail, string tel, string poste, float anciennete=float.MinValue, Salarie successeur = null, Salarie frere = null) :
            base(numSS, nom, prenom, dateNaissance, adressePostale, adresseMail, tel)
        {
            this.successeur = successeur;
            this.frere = frere;
            this.poste = poste;
            this.anciennete = anciennete;
        }


        // Propriétés
        public string Poste { get { return poste; } set { poste = value; } }
        public float Anciennete { get { return anciennete; } set { anciennete = value; } }
        public Salarie Successeur { get { return successeur; } set { successeur = value; } }
        public Salarie Frere { get { return frere; } set { frere = value; } }
        // Affichage des informations du salarié
        public override string ToString()
        {
            return $"{nom} / {poste}";
        }
    }
}
