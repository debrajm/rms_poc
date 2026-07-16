using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS
{
    public class DemandNoteViewModel : BaseModel
    {
        public NewApplicationViewModel? NewApplicationViewModel { get; set; }
        public TariffConfigurationOldViewModel? TariffConfigurationViewModel { get; set; }
        
    }
}
