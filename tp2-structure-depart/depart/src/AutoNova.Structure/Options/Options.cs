namespace AutoNova.Structure.Options;

// Partie B.1 : le décorateur abstrait. Il EST un IVehicule ; à vous de faire qu'il en CONTIENNE un.
#pragma warning disable CS9113 // retirer cette ligne quand le paramètre est utilisé
public abstract class Option(IVehicule vehicule) : IVehicule
#pragma warning restore CS9113
{
    public virtual string Description => throw new NotImplementedException();
    public virtual decimal PrixHt => throw new NotImplementedException();
}

// Partie B.2 : les décorateurs concrets
public class Gps(IVehicule vehicule) : Option(vehicule)
{
}

public class ToitOuvrant(IVehicule vehicule) : Option(vehicule)
{
}

public class Attelage(IVehicule vehicule) : Option(vehicule)
{
}

// Partie B.3
public class ExtensionGarantie(IVehicule vehicule) : Option(vehicule)
{
}
