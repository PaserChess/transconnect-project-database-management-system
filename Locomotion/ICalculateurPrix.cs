using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet.Locomotion
{
    public interface ICalculateurPrix
    {
        double CalculerPrix(Vehicules Vehicule, int distanceKm);
    }
}
