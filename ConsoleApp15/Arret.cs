using System;

namespace ConsoleApp15;

public class Arret
{
    private string nom;
    private int passagerEnAttente;

    public string Nom
    {
        get {return nom;}
    }

    public Arret(string nom, int passagerEnAttente)
    {
        this.nom = nom;
        this.passagerEnAttente = 0;
    }

    public void AjouterPassager (int nb)
    {
        if (nb < 0)
            throw new ArgumentOutOfRangeException(nameof(nb));

            passagerEnAttente += nb;
    }

    public int  FaireMonyer(int nb)
    {
        if (nb < 0)
            throw new ArgumentOutOfRangeException(nameof(nb));

        int montes = Math.Min(nb, passagerEnAttente);
        passagerEnAttente -= montes;

        return montes;
    }

    public int GetPassagerEnAttente()
    {
        return passagerEnAttente;
    }
}
