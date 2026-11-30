using AutoNova.Creation.Parametres;

namespace AutoNova.Creation.Financement;

public record Proposition(string Client, string Financement, int DureeMois, decimal Mensualite, decimal CoutTotal);

// Partie A.1 : le créateur
public abstract class Conseiller
{
    public Proposition Proposer(string client, decimal montantTtc) => throw new NotImplementedException();
}

// Partie A.2 : les créateurs concrets
public class ConseillerParticulier : Conseiller
{
}

#pragma warning disable CS9113 // retirer cette ligne quand le paramètre est utilisé
public class ConseillerSociete(IParametresVente parametres) : Conseiller
#pragma warning restore CS9113
{
}

// Partie A.3
public class ConseillerLoa : Conseiller
{
}
