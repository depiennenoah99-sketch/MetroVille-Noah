using System;

namespace ConsoleApp15;

public class Bus : Vehicule, ILocalisable
{
    private bool estEnZonePayante;

    private double latitude;
    private double longitude;

    public Bus(int numero, int capaciteMax, int puissance, bool estEnZonePayante)
    : base(numero, capaciteMax, puissance )
    {
        this.estEnZonePayante = false;
    }

    public override void Demarrer()
    {
        string zone = estEnZonePayante ? "payante" : "gratuite";
        Console.WriteLine($"Bus {Numero} pret - zone {zone}");
    }

    public override string GetTypeVehicule()
    {
        return "Bus";
    }

    public string GetPosition()
    {
        return "Position inconnue";
    }

    public double Latitude => latitude;
    public double Longitude => Longitude;

    public void ActualiserPosition(double lat, double lon)
    {
        latitude = lat;
        longitude = lon;
    }
}
