namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class RateSlabDetailViewModel
    {
        #region RateSlabDetails
        public int Rateslabdetailid { get; set; }

        public int? Rateslabid { get; set; }

        public string? Rateslabdesc { get; set; }

        public decimal? Minunit { get; set; }

        public decimal? Maxunit { get; set; }

        public decimal? Unitprice { get; set; }

        public bool Isactive { get; set; }

        public DateTime? Startdate { get; set; }

        public DateTime? Enddate { get; set; }

        public DateTime Createddate { get; set; }

        public string? Createdby { get; set; }

        public DateTime? Updateddate { get; set; }

        public string? Updatedby { get; set; }
        public bool Isdeleted { get; set; }
        public decimal? Unitpercentage { get; set; }
        public bool Validationapply { get; set; }
        public string? Validationrule { get; set; }
        public decimal? Validationvalue { get; set; }
        public long? PercentComponentId { get; set; }
        public string? Unittype { get; set; }
        public int? CalculationBasis { get; set; }

        #endregion RateSlabDetails
    }
    public class RateslabdetailVM
    {
        public int? Id { get; set; }
        public decimal? Minunit { get; set; }
        public decimal? Maxunit { get; set; }
        public decimal? Unitprice { get; set; }
        public string? Unittype { get; set; }
        public int? RateSlabId { get; set; }
        public int? ComponentId { get; set; }
        public decimal? UnitPercent { get; set; }
        public int? PercentComponentId { get; set; }
    }
    //Helper DTO class for returning slab details
    public class DetailSlabRate
    {
        public int slNo { get; set; }
        public int rateSlabId { get; set; }
        public decimal rateSlabMin { get; set; }
        public decimal rateSlabMax { get; set; }
        public decimal rateSlabPrice { get; set; }
        public decimal unitConsume { get; set; }
        public decimal calculatedSlabPrice { get; set; }
    }
}
