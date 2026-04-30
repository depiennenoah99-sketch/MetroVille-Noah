using System;

namespace ConsoleApp15;

public class MetroAutomatique : Vehicule
{
    private bool modeAutonome = true;

    public MetroAutomatique(int numero, int capaciteMax, int puissance)
    : base(numero, capaciteMax, puissance)
    {
        
    }

    public override void Demarrer()
    {
        Console.WriteLine($"Metro {Numero} - activation du pilote automatique");
    }

    public override string GetTypeVehicule()
    {
        return "Metro Automatique";
    }

    public void SignalerIncident(string description)
    {
        Console.WriteLine($"[INCIDENT Metro {Numero}] : {description}");

    }
}
