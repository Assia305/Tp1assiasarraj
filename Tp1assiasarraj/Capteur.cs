using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Tp1assiasarraj
{
    internal class Capteur
    {
        public int Id;
        public string Nom;
        public string Type;
        public double ValeurMesuree;
        public string Unite;
        public double Seuil;

        public Capteur(int Id, string Nom, string type, string unite,double s)
        {
            this.Id = Id;
            this.Nom = Nom;
            Type = type;
            ValeurMesuree = 0;
            Unite = unite;
            Seuil = s;
        }

        public Capteur()
        {
            Id = 0;
            Nom = "";
            Type = "";
            ValeurMesuree = 0;
            Unite = "";
        }

        public void Mesurer(double valeur)
        {
            ValeurMesuree = valeur;
        }

        public bool EstActif()
        {
            if (ValeurMesuree == 0)
            {
                return false;
            }
            else return true;
        }

        public void Afficher()
        {
            Console.WriteLine("Capteur ID: " + Id);
            Console.WriteLine("Nom: " + Nom);
            Console.WriteLine("Type: " + Type);
            Console.WriteLine("Valeur Mesurée: " + ValeurMesuree + " " + Unite);
        }
        public int GetId()
        { return Id; }                                                                                                                            
            
       public string GetNom()
        { return Nom; }
        public string GetType()
        { return Type; }
        public double GetvaleurMesuree()
        { return ValeurMesuree; }
        public string GetUnite()
        { return Unite; }

        public void SetNom(string nom)
        { this.Nom = nom; }
        public void SetType(string type)
        { this.Type = type; }
        public void SetValeurMesuree(double ValeurMesuree)
        {

            if ((Type == "Tension" || Type == "courant") && ValeurMesuree < 0)
            {
                Console.WriteLine("Erreur:la valeur mesurée ne peut pas etre negative");
                Console.WriteLine("la valeur a ete remise a 0");
                this.ValeurMesuree = 0;
            }
            else this.ValeurMesuree = ValeurMesuree;
        }


        public void Reset() {

            ValeurMesuree = 0;


        }

        public bool Depasseseuil()
        {
            if (ValeurMesuree >= Seuil)
            {
                return true;
            }
            else return false;
            
        }


            
            



            






    }
}
