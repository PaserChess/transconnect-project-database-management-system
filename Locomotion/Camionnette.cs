using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet.Locomotion
{
    public class Camionnette : Vehicules, ICalculateurPrix
    {
        string usage;

        public Camionnette(string immat, string marque, string usage)
            : base(immat, marque)
        {
            this.usage = usage;
        }

        public string Usage
        {
            get { return usage; }
            set { usage = value; }
        }
        public override string ToString()
        {
            return base.ToString() + ", Usage: " + Usage;
        }
        public double CalculerPrix(Vehicules vehicule, int distanceKm)
        {
            return distanceKm * 1.1;
        }
    }
}
