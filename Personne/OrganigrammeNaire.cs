using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALIBA_SERRIER_TRAN_TransConnectProjet.Personne
{
    public class OrganigrammeNaire
    {
        private Salarie racine;

        // Constructeur avec un salarié racine
        public OrganigrammeNaire(Salarie racine)
        {
            this.racine = racine;
        }

        // Propriété Racine
        public Salarie Racine { get { return racine; } set { racine = value; } }

        
        // Ajouter un enfant (qui va être directement un successeur ou frère)
        public Salarie AjouterEnfant(Salarie parent, int num, string nom, string prenom, string dateNaissance, string adressePostale, string adresseMail, string tel, string poste, float anciennete)
        {
            Salarie nouvelEnfant = new Salarie(num, nom, prenom , dateNaissance, adressePostale, adresseMail, tel, poste, anciennete);

            if (parent.Successeur == null)
            {
                parent.Successeur = nouvelEnfant;
            }
            else
            {
                Salarie dernierFrere = parent.Successeur;
                while (dernierFrere.Frere != null)
                {
                    dernierFrere = dernierFrere.Frere;
                }
                dernierFrere.Frere = nouvelEnfant;
            }

            return nouvelEnfant;
        }


        // Affichage de l'arbre en pré-ordre
        public void Affichage1(Salarie start)
        {
            if (start != null)
            {
                Console.Write(start + " ");
                Affichage1(start.Frere);
                Affichage1(start.Successeur);
            }
        }

        // Affichage de l'arbre en in-ordre
        public void Affichage2(Salarie start)
        {
            if (start != null)
            {
                Affichage2(start.Frere);
                Console.Write(start + " ");
                Affichage2(start.Successeur);
            }
        }

        // Affichage de l'arbre en post-ordre
        public void Affichage3(Salarie start)
        {
            if (start != null)
            {
                Affichage3(start.Frere);
                Affichage3(start.Successeur);
                Console.Write(start + " ");
            }
        }
    }
}
