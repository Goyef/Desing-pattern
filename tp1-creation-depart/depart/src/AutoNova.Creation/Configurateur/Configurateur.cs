using AutoNova.Creation.Domaine;
using AutoNova.Creation.Parametres;

namespace AutoNova.Creation.Configurateur;

/// <summary>Les étapes de configuration d'un véhicule (le Builder). TResultat : ce que produit le builder.</summary>
public interface IConfigurateur<out TResultat>
{
    void PourModele(Modele modele);
    void EnCouleur(string couleur);
    void AvecOption(Option option);
    TResultat Resultat();
}

public sealed record Configuration(Modele Modele, string Couleur, IReadOnlyList<Option> Options,
    decimal PrixHt, decimal PrixTtc);

// Partie B.1 : le builder qui produit une Configuration validée et chiffrée

public class ConfigurationBuilder(IParametresVente parametres) : IConfigurateur<Configuration>
//prix HT = prix du modèle + prix des options ; prix TTC = HT × (1 + TauxTva des paramètres reçus),arrondi au centime ;

{
    private string _couleur = "blanc";
    private Modele? _modele;
    private readonly List<Option> _options = [];

    public void PourModele(Modele modele) => _modele = modele;
    public void EnCouleur(string couleur) => _couleur = couleur;
    public void AvecOption(Option option)
    {
        if (!_options.Contains(option))
            _options.Add(option);
    }

    public Configuration Resultat()
    {
        var modele = _modele
            ?? throw new InvalidOperationException("Un modèle doit être choisi avant de créer la configuration.");

        var optionInvalide = _options.FirstOrDefault(option =>
            option.ReserveeA is not null && option.ReserveeA != modele.Type);
        if (optionInvalide is not null)
            throw new InvalidOperationException(
                $"L'option {optionInvalide.Libelle} n'est pas compatible avec le modèle {modele.Nom}.");

        var prixHt = modele.PrixHt + _options.Sum(option => option.PrixHt);
        var prixTtc = decimal.Round(
            prixHt * (1 + parametres.TauxTva),
            2);

        return new Configuration(
            modele,
            _couleur,
            _options.ToArray(),
            prixHt,
            prixTtc
        );
    }
}

// Partie B.3 : un second builder, autre représentation des mêmes étapes
public class FicheTexteBuilder : IConfigurateur<string>
{
    private Modele? _modele;
    private string _couleur = "blanc";
    private readonly List<Option> _options = [];

    public void PourModele(Modele modele) => _modele = modele;
    public void EnCouleur(string couleur) => _couleur = couleur;
    public void AvecOption(Option option)
    {
        if (!_options.Contains(option))
            _options.Add(option);
    }

    public string Resultat()
    {
        var modele = _modele
            ?? throw new InvalidOperationException("Un modèle doit être choisi avant de créer la fiche.");

        var lignes = new List<string> { $"{modele.Nom} · {_couleur}" };
        lignes.AddRange(_options.Select(option => $"+ {option.Libelle}"));
        return string.Join("\n", lignes);
    }
}

// Partie B.2 : le directeur
public class Packs
{
    public TResultat Famille<TResultat>(IConfigurateur<TResultat> configurateur, Modele modele)
    {
        configurateur.PourModele(modele);
        configurateur.EnCouleur("gris");
        configurateur.AvecOption(Catalogue.Gps);
        configurateur.AvecOption(Catalogue.Attelage);
        return configurateur.Resultat();
    }

    public TResultat Urbain<TResultat>(IConfigurateur<TResultat> configurateur, Modele modele)
    {
        configurateur.PourModele(modele);
        configurateur.EnCouleur("blanc");
        configurateur.AvecOption(Catalogue.Gps);
        configurateur.AvecOption(Catalogue.TopCase);
        return configurateur.Resultat();
    }
}
