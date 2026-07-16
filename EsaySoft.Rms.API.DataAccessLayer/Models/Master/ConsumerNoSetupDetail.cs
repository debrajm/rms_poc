using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class ConsumerNoSetupDetail : BaseEntity
    {
        public int Id { get; set; }
        public int ConsumerNoSetupId { get; set; }
        public int FieldTypeId { get; set; }
        public int FieldLength { get; set; }
        public int SequenceNo { get; set; }

        public virtual ConsumerNoSetup? ConsumerNoSetup { get; set; }
        public virtual Hierarchynomenclature? FieldType { get; set; }
    }
}
