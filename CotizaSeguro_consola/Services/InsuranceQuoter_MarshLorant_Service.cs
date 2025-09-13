using CotizaSeguro_consola.Providers;

namespace CotizaSeguro_consola.Services
{
    class InsuranceQuoter_MarshLorant_Service
    {
        InsuranceQuoter_MarshLorant_Provider insuranceQuoter_MarshLorant_Provider = new InsuranceQuoter_MarshLorant_Provider();
        public bool InsuranceQuoter(int idCotizacion)
        {
            return insuranceQuoter_MarshLorant_Provider.InsuranceQuoter(idCotizacion);
        }
    }
}
