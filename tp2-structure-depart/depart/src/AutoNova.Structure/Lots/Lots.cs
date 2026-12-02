using AutoNova.Structure.Options;

namespace AutoNova.Structure.Lots;

/// <summary>Le composant : ce qu'on peut mettre dans une commande d'entreprise.</summary>
public interface IElementVendable
{
    string Nom { get; }
    decimal PrixHt { get; }
    int NombreVehicules { get; }
    IEnumerable<string> Lignes(int niveau = 0);
}

// Partie C.1 : la feuille
public class VehiculeVendu(IVehicule vehicule) : IElementVendable
{
    public string Nom => vehicule.Description;
    public decimal PrixHt => vehicule.PrixHt;
    public int NombreVehicules => 1;
    public IEnumerable<string> Lignes(int niveau = 0) =>
        throw new NotImplementedException();
        //pas compris

// Partie C.2 : le composite
public class Lot(string nom) : IElementVendable
{
    private readonly List<IElementVendable> _elements = [];

    public string Nom => nom;

    public IReadOnlyList<IElementVendable> Elements => _elements;

    public Lot Ajouter(IElementVendable element) {
         _elements.Add(element);
        return this;

    }

    public Lot Ajouter(IVehicule vehicule) => Ajouter(new VehiculeVendu(vehicule));

    public decimal PrixHt => _elements.Sum(e => e.PrixHt);

    public int NombreVehicules => _elements.Sum(e => e.NombreVehicules);

    // Partie C.3
    public IEnumerable<string> Lignes(int niveau = 0) => throw new NotImplementedException();
}
