using Stripo.Api;

namespace AutoNova.Structure.Paiement;

// Partie A.2

public class AdaptateurStripo(StripoGateway stripo) : IServicePaiement {

    public ResultatPaiement Payer(string moyen, decimal montantEuros) {
    var requete = new ChargeRequest(
        (double)montantEuros,
        moyen,
        "Paiement AutoNova");

    var reponse = stripo.CreateCharge(requete);

    if (reponse.Status == "succeeded")
        return new ResultatPaiement(StatutPaiement.Accepte, "Paiement accepté");

    return new ResultatPaiement(
        StatutPaiement.Refuse,
        $"Paiement refusé ({reponse.FailureCode})");
}

}