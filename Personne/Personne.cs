using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet.Personne
{
    public class Personne
    {
        protected int numSS;
        protected string nom;
        protected string prenom;
        protected string dateNaissance;
        protected string adressePostale;
        protected string adresseMail;
        protected string tel;

        public int NumSS
        {
            get { return numSS; }
            set { numSS = value; }
        }
        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }
        public string Prenom
        {
            get { return prenom; }
            set { prenom = value; }
        }
        public string DateNaissance
        {
            get { return dateNaissance; }
            set { dateNaissance = value; }
        }
        public string AdressePostale
        {
            get { return adressePostale; }
            set { adressePostale = value; }
        }
        public string AdresseMail
        {
            get { return adresseMail; }
            set { adresseMail = value; }
        }
        public string Tel
        {
            get { return tel; }
            set { tel = value; }
        }
        public Personne(int numSS, string nom, string prenom, string dateNaissance, string adressePostale, string adresseMail="", string tel="")
        {
            this.numSS = numSS;
            this.nom = nom;
            this.prenom = prenom;
            this.dateNaissance = dateNaissance;
            this.adressePostale = adressePostale;
            this.adresseMail = adresseMail;
            this.tel = tel;
        }

        public override string ToString()
        {
            return $"{nom} {prenom} né(e) le {dateNaissance}\n" +
                $"Numéro de sécurité sociale {numSS}\n" +
                $"Adresse postale {adressePostale}\n" +
                $"E-mail {adresseMail}\n" +
                $"Téléphone {tel}";
        }
    }
}
