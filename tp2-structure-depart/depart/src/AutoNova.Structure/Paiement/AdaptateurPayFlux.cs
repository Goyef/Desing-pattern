using PayFlux.Sdk;

namespace AutoNova.Structure.Paiement;

// Partie A.1

public class AdaptateurPayFlux(PayFluxClient payFlux) : IServicePaiement

{
    public ResultatPaiement Payer(string moyen, decimal montantEuros)
    {
        return ResultatPaiement();
    }
}
