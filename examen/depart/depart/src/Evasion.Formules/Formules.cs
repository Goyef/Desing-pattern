namespace Evasion.Formules;

// Ne modifiez pas ce fichier.

public interface IFormule
{
    string Description { get; }
    int Nuits { get; }
    int Voyageurs { get; }
    decimal Prix();
}

public abstract class Option (IFormule formule) : IFormule
{
    private readonly decimal _prixParNuit;
    protected IFormule Formule {get;} = formule;
    public virtual string Description => Formule.Description;
    public virtual int Nuits => Formule.Nuits;
    public virtual int Voyageurs => Formule.Voyageurs;

    public virtual decimal Prix() => Formule.Prix();
}

public class Assurance(IFormule formule) : Option(formule)
{
    public override string Description => $"{Formule.Description} + assurance";
    public override decimal Prix() => Formule.Prix() * 1.04m;
}

public class Transfert(IFormule formule) : Option(formule)
{
    
    public override string Description => $"{Formule.Description} + transfert aéroport";
    public override decimal Prix() => Formule.Prix() + Voyageurs * 40m ;
}

public class DemiPension(IFormule formule) : Option(formule)
{
    
    public override string Description => $"{Formule.Description} + demi-pension";
    public override decimal Prix() => Formule.Prix() + ((Formule.Voyageurs + Formule.Nuits)* 22m)  ;
}

// Le séjour de base, sans option.
public class SejourSimple : IFormule
{
    private readonly string _destination;
    private readonly decimal _prixParNuit;

    public SejourSimple(string destination, int nuits, int voyageurs, decimal prixParNuit)
    {
        _destination = destination;
        Nuits = nuits;
        Voyageurs = voyageurs;
        _prixParNuit = prixParNuit;
    }

    public virtual string Description => $"Séjour à {_destination}";
    public int Nuits { get; }
    public int Voyageurs { get; }
    public virtual decimal Prix() => _prixParNuit * Nuits;
}

