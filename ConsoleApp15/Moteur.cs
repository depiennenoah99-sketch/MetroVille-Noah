using System;
using System.Reflection;

namespace ConsoleApp15;


public class Moteur
{
    private int puissance;
    private bool allume;
    private static int PuissanceMax = 500;

    public Moteur(int puissance)
    {
        this.puissance = puissance;
        allume = false;
    }

    public void Demarrer()
    {
        allume = true;
    }

    public void Arreter()
    {
        allume = false;
    }

    public bool EstAllumee()
    {
        return allume;
    }

    public int Getpuissance()
    {
        return puissance;
    }

    public static int GetPuissanceMax()
    {
        return PuissanceMax;
    }

    public int Puissance
    {
        get {return puissance;}
    }
}

