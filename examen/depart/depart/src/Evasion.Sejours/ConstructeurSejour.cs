namespace Evasion.Sejours;

// Partie B : complétez ce constructeur de séjours.
// Chaque étape mémorise sa valeur et renvoie le constructeur lui-même, pour enchaîner les appels :
//     new ConstructeurSejour().Vers("Porto").Du(depart, retour).Pour(2).AvecAssurance().Construire()
// Construire vérifie les règles de l'énoncé, puis crée le Sejour.

public interface IContructeurSejour<out TResultat>
{
    IContructeurSejour<TResultat> Vers(string destination);
    IContructeurSejour<TResultat> Du(DateOnly depart, DateOnly retour);
    IContructeurSejour<TResultat> Pour(int voyageurs);
    IContructeurSejour<TResultat> AvecHotel(string nom, decimal prixNuit);
    IContructeurSejour<TResultat> AvecTransport(decimal prixParVoyageur);
    IContructeurSejour<TResultat> AvecAssurance();
    TResultat Construire();
}

public class ConstructeurSejour : IContructeurSejour<Sejour>
{
    private required string _destination;
    private DateOnly _depart;
    private DateOnly _retour;
    private bool _datesRenseignees;
    private int _voyageurs = 1;
    private string? _hotel;
    private decimal _prixNuit;
    private decimal _prixTransportParVoyageur;
    private bool _assurance = false;

    public ConstructeurSejour Vers(string destination)
    {
        _destination = destination;
        return this;
    }

    public ConstructeurSejour Du(DateOnly depart, DateOnly retour)
    {
        _depart = depart;
        _retour = retour;
        _datesRenseignees = true;
        return this;
    }

    public ConstructeurSejour Pour(int voyageurs)
    {
        _voyageurs = voyageurs;
        return this;
    }

    public ConstructeurSejour AvecHotel(string nom, decimal prixNuit)
    {
        _hotel = nom;
        _prixNuit = prixNuit;
        return this;
    }

    public ConstructeurSejour AvecTransport(decimal prixParVoyageur)
    {
        _prixTransportParVoyageur = prixParVoyageur;
        return this;
    }

    public ConstructeurSejour AvecAssurance()
    {
        _assurance = true;
        return this;
    }

    public Sejour Construire()
    {
        if (!_destination)
            throw new InvalidOperationException("La destination doit être renseignée.");

        if (!_datesRenseignees || !_depart || !_retour)
            throw new InvalidOperationException("Les dates de départ et de retour doivent être renseignées correctement.");

        if (_depart > _retour)
            throw new InvalidOperationException("Les dates de départ et de retour doivent être renseignées correctement.");    


        return new Sejour(_destination, _depart, _retour, _voyageurs, _hotel,
            _prixNuit, _prixTransportParVoyageur, _assurance);
    }
}
