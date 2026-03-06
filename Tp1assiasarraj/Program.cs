using System.Diagnostics;
using System.Runtime.Serialization.Formatters;
using System.Text.RegularExpressions;
using Tp1assiasarraj;

namespace Tp1assiasarraj
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*  bool ageValide = false;
           Console.WriteLine("Hello GE3 !!!");
           Console.WriteLine("Donnez votre nom : ");
           string nom = Console.ReadLine();
           while (ageValide == false)
           {
               {
                   Console.WriteLine("Donnez votre age : ");
                   try
                   {
                       int age = Int32.Parse(Console.ReadLine());
                       Console.WriteLine("Bonjour " + nom + ", vous avez " + age + " ans");  // Concaténation
                       ageValide = true;
                   }
                   catch (FormatException)
                   {
                       Console.WriteLine("L'âge doit être un nombre entier.");
                   }
               }
           }*/

            Capteur capteur1 = new Capteur(1, "Capteur de température", "Température", "°C", 12);
            Console.WriteLine(capteur1.Nom);
            capteur1.Mesurer(25.5);
            capteur1.Afficher();
            Console.WriteLine(capteur1.EstActif());

            Capteur capteur2 = new Capteur(2, "Capteur de pression", "Pression", "hPa", 22);
            capteur2.Mesurer(10);
            capteur2.Afficher();
            Console.WriteLine(capteur2.EstActif());

            Capteur capteur3 = new Capteur(3, "Capteur d'humidité", "Humidité", "%", 100);
            capteur3.Mesurer(30); //capteur3.ValeurMesuree = 30;
            capteur3.Afficher();
            Console.WriteLine(capteur3.EstActif());

            Capteur capteur4 = new Capteur(4, "Capteur de luminosité", "Luminosité", "lux", 36);
            capteur4.Afficher();
            Console.WriteLine(capteur4.EstActif());

            Capteur capteur5 = new Capteur();
            capteur5.Nom = "ABC";
            capteur5.Afficher();
            Console.WriteLine(capteur5.EstActif());

            List<Capteur> listCapteurs = new List<Capteur>();
            listCapteurs.Add(capteur1);
            listCapteurs.Add(capteur2);
            listCapteurs.Add(capteur3);
            listCapteurs.Add(capteur4);
            listCapteurs.Add(capteur5);
            listCapteurs.Add(new Capteur(6, "capteur de pression", "Pression", "PASCALE", 14));



            Console.WriteLine("/nAffiche de tous les capteurs de la liste:/n");
            for (int i = 0; i < listCapteurs.Count; i++)
            {
                listCapteurs[i].Afficher();
            }
            listCapteurs.Remove(capteur3);
            foreach (Capteur capteur in listCapteurs)
            {
                // if (capteur.Depasseseuil())
                capteur.Afficher();
                Console.WriteLine(capteur.Depasseseuil() ? "Seuil depasse" : "Seuil non depasse");
                // capteur.Reset();
                //capteur.Afficher();

            for (int i = 0; i < listCapteurs.Count; i++)
            {
                if (listCapteurs[i].GetId()%2==0)
                    {
                        listCapteurs.Remove(listCapteurs[i]);
                        i--;
                        Console.WriteLine("\n Afficher des capteurs restants apres suppression des capteurs :\n");
                        foreach (Capteur listCapteur in listCapteurs)
                        {
                            listCapteur.Afficher();
                        }

                    }
        }
    }
}




