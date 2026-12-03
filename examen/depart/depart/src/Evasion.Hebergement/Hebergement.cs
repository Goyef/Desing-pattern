using Evasion.Hebergement.Externe;

namespace Evasion.Hebergement;

// Ne modifiez pas ce fichier.

public record Offre(string Hebergement, decimal PrixTotal);

// Ce que l'agence attend de tout fournisseur d'hébergement.
public interface IFournisseurHebergement
{
    IReadOnlyList<Offre> Rechercher(string ville, DateOnly arrivee, int nuits);
}

// Un fournisseur déjà branché, qui parle directement la langue de l'agence.
public class HebergementsPartenaires : IFournisseurHebergement
{
    public IReadOnlyList<Offre> Rechercher(string ville, DateOnly arrivee, int nuits) =>
        ville == "Lisbonne" ? [new Offre("Pensão Alfama", 70m * nuits)] : [];
}

public class Comparateur
{
    private readonly IEnumerable<IFournisseurHebergement> _fournisseurs;

    public Comparateur(IEnumerable<IFournisseurHebergement> fournisseurs) => _fournisseurs = fournisseurs;

    public Offre? MeilleureOffre(string ville, DateOnly arrivee, int nuits) =>
        _fournisseurs
            .SelectMany(f => f.Rechercher(ville, arrivee, nuits))
            .OrderBy(o => o.PrixTotal)
            .FirstOrDefault();
}

public class AdaptateurHotelio(HotelioClient hotelioClient) : IFournisseurHebergement
{
    public IReadOnlyList<Offre> Rechercher(string ville, DateOnly arrivee, int nuits)
    {
        try
        {
            var hotels = hotelioClient.Search(ville, arrivee.ToString("yyyy-MM-dd"), nuits);
            var offres = new List<Offre>();

            foreach (var hotel in hotels)
            {
                var prixTotal = hotel.NightlyRateCents * nuits / 100m;
                offres.Add(new Offre(hotel.Name, prixTotal));
            }

            return offres;
        }
        catch (HotelioUnavailableException)
        {
            return [];
        }
    }
}
