using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet.Locomotion
{
    public class Camion_Frigorifique : Camions, ICalculateurPrix
    {
        int nbgrpelec;

        public Camion_Frigorifique(string immat, string marque, float volume, List<string> matierestransportees, int nbgrpelec)
            : base(immat, marque, volume, matierestransportees)
        {
            this.nbgrpelec = nbgrpelec;
        }

        public int Nbgrpelec
        {
            get { return nbgrpelec; }
            set { nbgrpelec = value; }
        }
        public override string ToString()
        {

            return base.ToString() + ", Groupes électrogènes: " + nbgrpelec;
        }
        public double CalculerPrix(Vehicules vehicule, int distanceKm)
        {
            return distanceKm * 1.2;
        }

    }
}
