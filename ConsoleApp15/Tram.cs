using System;

namespace ConsoleApp15;

public class Tram : Vehicule
{
    private int numeroRail;

    public Tram(int numero, int capaciteMax, int puissance, int numeroRail)
    : base (numero, capaciteMax, puissance)
    {
        this.numeroRail = numeroRail;
    }

    public override void Demarrer()
    {
        Console.WriteLine($"Tram {Numero} sur rail {numeroRail} - prêt");
    }

    public override string GetTypeVehicule()
    {
        return "Tram";
    }
}
