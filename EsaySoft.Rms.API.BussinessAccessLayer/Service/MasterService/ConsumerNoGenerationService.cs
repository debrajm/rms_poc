using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.Master;

namespace EsaySoft.Rms.API.Service.Service.MasterService
{
    public class ConsumerNoGenerationService : IConsumerNoGenerationService
    {
        private IAdminHierarchyRepository _adminHierarchyRepository;
        private IConsumerNoSetupRepository _consumerNoSetupRepository;

        public ConsumerNoGenerationService(IAdminHierarchyRepository adminHierarchyRepository, IConsumerNoSetupRepository consumerNoSetupRepository)
        {
            _adminHierarchyRepository = adminHierarchyRepository;
            _consumerNoSetupRepository = consumerNoSetupRepository;
        }

        /// <summary>
        /// Method for generating consumer number based on the setup defined in the system. 
        /// It will generate consumer number based on the admin hierarchy and sequence defined in the consumer number setup.
        /// </summary>
        /// <param name="adminHierarchyId"></param>
        /// <param name="companyId"></param>
        /// <param name="serviceId"></param>
        /// <param name="utilityId"></param>
        /// <param name="lastNo"></param>
        /// <returns></returns>
        public async Task<(string consumerNo, string prefix, int currentNo)> GenerateConsumerNo(int adminHierarchyId, int companyId, int serviceId, int utilityId, int lastNo)
        {
            var _consumerNoSetupInfo = await _consumerNoSetupRepository.GetConsumerSetupData(companyId, serviceId, utilityId);
            var consumerNo = string.Empty;
            var prefix = string.Empty;
            int nextSequenceNo = 0;
            if (_consumerNoSetupInfo != null && _consumerNoSetupInfo.ConsumerNoSetupDetails != null)
            {
                var _adminHierarchy = await _adminHierarchyRepository.GetAllParentAdminHierarchyListById(adminHierarchyId);
                if (_adminHierarchy != null)
                {
                    if (_consumerNoSetupInfo.ConsumerNoSetupDetails.Any())
                    {
                        foreach (var item in _consumerNoSetupInfo.ConsumerNoSetupDetails.OrderBy(s => s.SequenceNo).ToList())
                        {
                            var _data = _adminHierarchy.FirstOrDefault(x => x.Hierarchynomenclatureid == item.FieldTypeId);
                            if (_data != null && !string.IsNullOrEmpty(_data.Adminhierarchysyscode))
                            {
                                var code = _data.Adminhierarchysyscode.Length > item.FieldLength
                                    ? _data.Adminhierarchysyscode.Substring(0, item.FieldLength)
                                    : _data.Adminhierarchysyscode;
                                prefix = prefix + code;
                            }
                        }
                    }

                    if (lastNo == 0)
                        nextSequenceNo = _consumerNoSetupInfo.StartNumber;
                    else
                        nextSequenceNo = lastNo + _consumerNoSetupInfo.IncrementedBy;

                    string sequenceNumber;
                    if (_consumerNoSetupInfo.IsZeroPadding)
                        sequenceNumber = nextSequenceNo.ToString().PadLeft(_consumerNoSetupInfo.TotalLength, '0');
                    else
                        sequenceNumber = nextSequenceNo.ToString();

                    consumerNo = prefix + sequenceNumber;
                }
            }
            return (consumerNo, prefix, nextSequenceNo);
        }
    }
}