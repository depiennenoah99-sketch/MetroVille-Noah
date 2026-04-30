using System;

namespace ConsoleApp15
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Véhicules
            Bus b1 = new Bus(1, 60, 300, true);
            Bus b2 = new Bus(2, 60, 300, false);
            Tram t1 = new Tram(3, 120, 450, 2);
            MetroAutomatique ma1 = new MetroAutomatique(4, 120, 500);

            // 2. Arrêts
            Arret a1 = new Arret("Gare Centrale", 10);
            Arret a2 = new Arret("Universite", 6);
            Arret a3 = new Arret("Marche", 8);

    

            // 3. Ligne
            Vehicule[] vehicules = { b1, b2, t1, ma1 };
            Arret[] arrets = { a1, a2, a3 };

            Ligne L42 = new Ligne(42, arrets, vehicules);

            // 4. Puissance max
            Console.WriteLine(Moteur.GetPuissanceMax());

            // 5. Lancer service
            L42.LancerService();

            // 6. Simulation
            L42.SimulerTour();

            // 7. Exception vitesse
            try
            {
                b1.Accelerer(40);
                b1.Accelerer(-50);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine("Erreur vitesse : " + ex.Message);
            }

            // 8. GPS
            ILocalisable loc = b1;
            loc.ActualiserPosition(50.85, 4.35);

            Console.WriteLine($"Position Bus 1 : {loc.Latitude}, {loc.Longitude}");

            // 9. Type des véhicules
            foreach (Vehicule v in vehicules)
            {
                Console.WriteLine(v.GetTypeVehicule());
            }

            // 10. Incident métro
            foreach (Vehicule v in vehicules)
            {
                if (v is MetroAutomatique metro)
                {
                    metro.SignalerIncident("Porte bloquée");
                }
            }
        }
    }
}