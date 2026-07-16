using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IUploadedFileDetailRepository : IRepository<UploadedFileDetail>
    {
        Task<UploadedFileDetail?> GetUploadedFileDetailByFileUtilityType(string fileUtilityTpe);
    }
}
