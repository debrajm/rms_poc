using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class RebateSlab : BaseEntity
    {
        public long RebateSlabId { get; set; }
        public long RebateId { get; set; }
        public string SlabCode { get; set; } = string.Empty;   
        public string SlabName { get; set; } = string.Empty;
        public int SlabFrom { get; set; }
        public int SlabUpTo { get; set; }
        public decimal SlabValue { get; set; }

        /// <summary>
        /// Lookup Value
        /// 721 = Fixed Amount, 722 = Percentage
        /// </summary>
        public int SlabCalculationType { get; set; }

        public  virtual RebateMaster? Rebate { get; set; }

    }
}
