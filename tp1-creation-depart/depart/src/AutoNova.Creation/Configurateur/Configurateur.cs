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
    private readonly List<Option> _options = [];

    public void PourModele(Modele modele) => throw new NotImplementedException();
    public void EnCouleur(string couleur) => _couleur = couleur;
    public void AvecOption(Option option)
    {
        if (!_options.Contains(option))
            _options.Add(option);
    }

    public Configuration Resultat() => throw new NotImplementedException();
}

// Partie B.3 : un second builder, autre représentation des mêmes étapes
public class FicheTexteBuilder : IConfigurateur<string>
{
    public void PourModele(Modele modele) => throw new NotImplementedException();
    public void EnCouleur(string couleur) => throw new NotImplementedException();
    public void AvecOption(Option option) => throw new NotImplementedException();
    public string Resultat() => throw new NotImplementedException();
}

// Partie B.2 : le directeur
public class Packs
{
    public TResultat Famille<TResultat>(IConfigurateur<TResultat> configurateur, Modele modele) =>
        throw new NotImplementedException();

    public TResultat Urbain<TResultat>(IConfigurateur<TResultat> configurateur, Modele modele) =>
        throw new NotImplementedException();
}
