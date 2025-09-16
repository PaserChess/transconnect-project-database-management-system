using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet.Locomotion 
{
    public abstract class Camions : Vehicules
    {
        float volume;
        List<string> matierestransportees;
        public Camions(string immat, string marque,float volume, List<string> matierestransportees=null) : base(immat, marque)
        {
            this.volume = volume;
            this.matierestransportees = matierestransportees;
        }
        public float Volume
        {
            get { return this.volume; }
            set { this.volume = value; }    
        }
        public List<string> Matierestransportees
        {
            get { return this.matierestransportees; }
            set { this.matierestransportees = value; }
        }
        public override string ToString()
        {
            string matieres = string.Join(", ", Matierestransportees);
            return base.ToString() + ", Volume: " + Volume + "m³, Matières transportées: " + matieres;
        }
    }
}
