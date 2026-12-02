using PayFlux.Sdk;

namespace AutoNova.Structure.Paiement;

// Partie A.1

public class AdaptateurPayFlux(PayFluxClient payFlux) : IServicePaiement

{
    public ResultatPaiement Payer(string moyen, decimal montantEuros)
    {
        var montantCentimes = checked((long)decimal.Round(
            montantEuros * 100m,
            0,
            MidpointRounding.AwayFromZero));

        int code;
        try
        {
            code = payFlux.Debit(moyen, montantCentimes, "EUR");
        }
        catch (PayFluxException)
        {
            return new ResultatPaiement(
                StatutPaiement.Indisponible,
                "Service de paiement indisponible");
        }

        return code switch
        {
            0 => new ResultatPaiement(StatutPaiement.Accepte, "Paiement accepté"),
            51 => new ResultatPaiement(StatutPaiement.Refuse, "Plafond de la carte dépassé"),
            _ => new ResultatPaiement(StatutPaiement.Refuse, $"Paiement refusé (code {code})")
        };
    }
}
