using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet.Locomotion
{
    public class Flotte
    {
        private List<Vehicules> vehicules;

        public Flotte()
        {
            vehicules = new List<Vehicules>();
        }

        // Ajouter un véhicule
        public void AjouterVehicule(Vehicules v)
        {
            vehicules.Add(v);
            Console.WriteLine($"Véhicule {v.Marque} ajouté avec succès !");
        }

        // Afficher tous les véhicules
        public void AfficherFlotte()
        {
            Console.WriteLine("Voici la flotte actuelle :");
            foreach (Vehicules v in vehicules)
            {
                Console.WriteLine($"- Immat: {v.Immat}, Marque: {v.Marque}");
            }
        }

        // Supprimer un véhicule par immatriculation
        public void SupprimerVehicule(string immat)
        {
            Vehicules v = vehicules.FirstOrDefault(vh => vh.Immat == immat);
            if (v != null)
            {
                vehicules.Remove(v);
                Console.WriteLine($"Véhicule avec immatriculation {immat} supprimé.");
            }
            else
            {
                Console.WriteLine($"Aucun véhicule trouvé avec l'immatriculation {immat}.");
            }
        }
    }
}
