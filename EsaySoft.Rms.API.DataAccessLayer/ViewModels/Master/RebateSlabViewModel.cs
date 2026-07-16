using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class RebateSlabViewModel
    {
        public long RebateSlabId { get; set; }
        public long RebateId { get; set; }
        public string? SlabCode { get; set; }
        public string? SlabName { get; set; }
        public int SlabFrom { get; set; }
        public int SlabUpTo { get; set; }
        public decimal SlabValue { get; set; }

        /// <summary>
        /// Lookup Value
        /// 721 = Fixed Amount, 722 = Percentage
        /// </summary>
        public int SlabCalculationType { get; set; }


    }
}
