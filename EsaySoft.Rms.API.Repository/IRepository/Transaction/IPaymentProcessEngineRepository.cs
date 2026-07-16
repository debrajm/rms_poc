using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Repository.IRepository.Transaction
{
    public interface IPaymentProcessEngineRepository
    {
        Task<FinancialYearDetailViewModel> GetFinYearDetailsAsync(DateTime current_date, CancellationToken cancellationToken = default);
        Task<List<PaymentCollectionDetailsViewModel>> GetAllPaymentCollectionAsync(DateTime current_date, CancellationToken cancellationToken = default);
        Task<List<BillingHdrDetailsViewModel>> GetAllBillingDetailsAsync(List<long?> billIds, CancellationToken cancellationToken = default);
        Task<List<PaymentPrecedenceViewModel>> GetAllPaymentPrecedenceAsync(List<int> categories, CancellationToken cancellationToken = default);
        Task InsertDailyProcessAsync(List<Monthlypaymentprocess> monthlyInserts,
                             List<(long BillNo, long TariffComponentId, decimal NewDue)> billingUpdates,
                             List<long> paymentCollectionDetailIds, int batchSize, 
                             CancellationToken cancellationToken = default);
        Task<List<BillingArrearDetailViewModel>> GetArrearAmountsAsync(List<long?> billHdrId, CancellationToken cancellationToken);
    }
}
