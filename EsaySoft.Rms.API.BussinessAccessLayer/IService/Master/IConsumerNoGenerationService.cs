namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IConsumerNoGenerationService
    {
        Task<(string consumerNo, string prefix, int currentNo)> GenerateConsumerNo(int adminHierarchyId, int companyId, int serviceId, int utilityId, int lastNo);
    }
}
