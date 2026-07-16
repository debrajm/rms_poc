using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Repository.IRepository.Transaction
{
    public interface IDataCounterRepository : IRepository<DataCounter>
    {
        Task<DataCounter?> GetDataCounter(string profile);
    }
}
