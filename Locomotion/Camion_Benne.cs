using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet.Locomotion
{
    public class Camion_Benne : Camions, ICalculateurPrix
    {
        int nbbennes;
        string typematiere;

        public Camion_Benne(string immat, string marque, float volume, List<string> matierestransportees, int nbbennes, string typematiere)
            : base(immat, marque, volume, matierestransportees)
        {
            this.nbbennes = nbbennes;
            this.typematiere = typematiere;
        }

        public int Nbbennes
        {
            get { return nbbennes; }
            set { nbbennes = value; }
        }

        public string Typematiere
        {
            get { return typematiere; }
            set { typematiere = value; }
        }
        public override string ToString()
        {
            return base.ToString() + ", Nombre de bennes: " + Nbbennes + ", Type de matière: " + Typematiere;
        }
        public double CalculerPrix(Vehicules vehicule, int distanceKm)
        {
            
            return distanceKm * 1.4;
        }
    }
}