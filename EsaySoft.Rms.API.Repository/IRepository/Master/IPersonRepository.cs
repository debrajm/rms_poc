using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IPersonRepository : IRepository<Person>
    {
        Task<Person?> GetById(long personId);
        Task BulkInsertAsync(List<Person> lstPersonDump, BulkConfig bulkConfig, CancellationToken cancellationToken);
    }
}
