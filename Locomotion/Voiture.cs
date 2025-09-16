using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet.Locomotion
{
    public class Voiture : Vehicules, ICalculateurPrix
    {
        int nbpassagers;
        public Voiture(int nbpassagers, string immat, string marque): base(immat, marque) 
        {
            this.nbpassagers = nbpassagers;
        }   
        public int Nbpassagers
        {
            get { return this.nbpassagers; }
            set { this.nbpassagers = value; }
        }

        public override string ToString()
        {
            return base.ToString() + ", Nombre de passagers: " + Nbpassagers;
        }
        public double CalculerPrix(Vehicules vehicule, int distanceKm)
        {
            return distanceKm;
        }
    }
}
