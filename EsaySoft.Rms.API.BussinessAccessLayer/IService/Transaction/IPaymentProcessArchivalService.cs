using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Service.IService.Transaction
{
    public interface IPaymentProcessArchivalService
    {
        Task<BaseViewModel> InsertPaymentProcessArchivalAndDetail(int billId, int cancelReasonId, string? cancelReason, string? cancelOtherReason);
    }
}
