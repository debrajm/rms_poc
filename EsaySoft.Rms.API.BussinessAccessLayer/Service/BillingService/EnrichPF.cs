using EsaySoft.Rms.API.DataAccessLayer.Database;

namespace EsaySoft.Rms.API.Service.Service.BillingService
{
    public class EnrichPF
    {
        private readonly EsaysoftRmsContext _dbContext;
        public EnrichPF(EsaysoftRmsContext dbContext)
        {
            _dbContext = dbContext;
        }
        public decimal CalculatePFAmount(int categoryId, decimal powerFactorRuleVal)
        {
            decimal flatPrice = 0;
            var pfRuleDtls = (from pfr in _dbContext.Pfrules
                                    where pfr.Tariffcategoryid == categoryId && (powerFactorRuleVal >= pfr.Pfruleminval && powerFactorRuleVal <= pfr.Pfrulemaxval)
                                    select new
                                    {  
                                        flatPrice = pfr.Pfruleflatprice
                                    }).FirstOrDefault();

            flatPrice = Convert.ToDecimal(pfRuleDtls.flatPrice);

            return flatPrice;
        }

    }
}
