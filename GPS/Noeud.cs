using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet.GPS
{
    public class Noeud
    {
        #region Attributs + Propriétés + Constructeur
        private string nom;
        private bool visite;

        public Noeud(string nom)
        {
            this.nom = nom;
            this.visite = false;
        }
        public string Nom { get { return nom; } }
        public bool Visite { get { return visite; } set { this.visite = value; } }
        #endregion

        #region Méthodes
        public override string ToString()
        {
            return $"Ville : {this.nom} , Etat de visite : {this.visite}";
        }
        public static bool operator ==(Noeud v1, Noeud v2)
        {
            if (v1 is null && v2 is null) return true;
            if (v1 is null || v2 is null) return false;
            return v1.Nom == v2.Nom;
        }

        public static bool operator !=(Noeud v1, Noeud v2)
        {
            return !(v1 == v2); // Réutiliser l'opérateur == pour éviter la duplication de logique
        }
        #endregion
    }
}
