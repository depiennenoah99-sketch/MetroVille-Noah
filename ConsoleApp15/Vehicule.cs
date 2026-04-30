using System;
using System.Runtime.CompilerServices;

namespace ConsoleApp15;

public abstract class Vehicule
{
    private int numero;
    protected int vitesse;
    private int capaciteMax;
    private Moteur moteur;

    public int Vitesse
    {
        get {return vitesse;}
        private set
        {
            
            if(value < 0 || value > 120)
            {
                throw new ArgumentOutOfRangeException(nameof (value), "La vitesse doit être entre 0 et 120");
            }

            vitesse = value;
        }
    }

    public int Numero
    {
        get {return numero;}
    }

    public Vehicule(int numero, int capaciteMax, int puissance)
    {
        this.numero = numero;
        this.capaciteMax = capaciteMax;
        this.moteur = new Moteur(puissance);
    }

    public void Accelerer(int increment)
    {
        Vitesse+= increment;
    }

    public void Freiner(int decrement)
    {
        if(Vitesse - decrement < 0)
            Vitesse = 0;

        else
        Vitesse -= decrement;
    }

    public abstract void Demarrer();

    public abstract string GetTypeVehicule();

    public void AfficherEtat()
    {
        Console.WriteLine(numero);
        Console.WriteLine(GetTypeVehicule());
        Console.WriteLine(vitesse);
        Console.WriteLine(moteur.EstAllumee());
    }
}
