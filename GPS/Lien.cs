using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet.GPS
{
    public class Lien
    {
        #region Attributs + Propriétés + Constructeurs avec toutes les combinaisons de Noeud/string pour depart et arrivee
        private Noeud depart;
        private Noeud arrivee;
        private int distance;
        public Lien(Noeud depart, Noeud arrivee, int distance)
        {
            this.depart = depart;
            this.arrivee = arrivee;
            this.distance = distance;
        }
        public Lien(string depart, string arrivee, int distance)
        {
            this.depart = new Noeud(depart);
            this.arrivee = new Noeud(arrivee);
            this.distance = distance;
        }
        public Lien(Noeud depart, string arrivee, int distance)
        {
            this.depart = depart;
            this.arrivee = new Noeud(arrivee);
            this.distance = distance;
        }
        public Lien(string depart, Noeud arrivee, int distance)
        {
            this.depart = new Noeud(depart);
            this.arrivee = arrivee;
            this.distance = distance;
        }
        public Noeud Depart { get { return depart; } }
        public Noeud Arrivee { get { return arrivee; } }
        public int Distance { get { return distance; } set { distance = value; } }
        #endregion

        #region Méthodes
        public override string ToString()
        {
            return $"Depart > {depart.ToString()}\n" +
                $"Arrivée > {arrivee.ToString()}\n" +
                $"Distance > {this.distance} km";
        }
        public static bool operator ==(Lien v1, Lien v2)
        {
            return v1.depart.Nom == v2.depart.Nom && v1.arrivee.Nom == v2.arrivee.Nom;
        }
        public static bool operator != (Lien v1, Lien v2)
        {
            return v1.depart.Nom != v2.depart.Nom || v1.arrivee.Nom != v2.arrivee.Nom;
        }
        #endregion
    }
}
