using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet.Locomotion
{
    public abstract class Vehicules
    {
        
        protected string immat;
        protected string marque;
        public Vehicules(string immat, string marque)
        {
            this.immat = immat;
            this.marque = marque;
        }
        public string Immat
        {
            get { return immat; }
            set { immat = value; }
        }
        public string Marque
        {
            get { return marque; }
            set { marque = value; }
        }
        public override string ToString()
        {
            return "Marque: " + Marque + ", Immatriculation: " + Immat;
        }
    }
}
