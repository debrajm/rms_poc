using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class BillingArrearDetailViewModel
    {
        public long Id { get; set; }
        public long BillHeaderId { get; set; }
        public long? BillNo { get; set; }
        public long ArrearBillHeaderId { get; set; }
        public long? ArrearBillNo { get; set; }
        public decimal ArrearAmount { get; set; }
        public DateTime BillDate { get; set; }
    }
}
