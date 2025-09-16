using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet.Locomotion

{
    public class Camion_Citerne : Camions, ICalculateurPrix
    {
        bool transportliquide;
        string typecuve;

        public Camion_Citerne(string immat, string marque, float volume, List<string> matierestransportees, bool transportliquide, string typecuve)
            : base(immat, marque, volume, matierestransportees)
        {
            this.transportliquide = transportliquide;
            this.typecuve = typecuve;
        }

        public bool Transportliquide
        {
            get { return transportliquide; }
            set { transportliquide = value; }
        }

        public string Typecuve
        {
            get { return typecuve; }
            set { typecuve = value; }
        }
        public override string ToString()
        {

            return base.ToString() + ", Type de transport (true=liquide / false=gazeux): " + transportliquide+", Type de cuve: "+ typecuve ;
        }
        public double CalculerPrix(Vehicules vehicule, int distanceKm)
        {
            
            return distanceKm * 1.6;
        }
    }
}
