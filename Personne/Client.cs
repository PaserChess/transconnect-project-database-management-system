using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet.Personne
{
    public class Client : Personne
    {
        public double montantAchats;

        public Client(int numSS, string nom, string prenom, string dateNaissance, string adressePostale, string adresseMail, string tel, double montantAchats) : 
            base (numSS,nom,prenom,dateNaissance,adressePostale,adresseMail,tel)
        {
            this.montantAchats = montantAchats;
        }
        public double MontantAchats
        {
            get { return montantAchats; }
            set { this.montantAchats = value; }
        }
        public override string ToString()
        {
            return base.ToString() + $"\nMontant des achats {montantAchats}€";
        }
    }
}


    
        


