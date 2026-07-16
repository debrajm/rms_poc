namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class ConsumerViewModel
    {
        public int Consumerid { get; set; }

        public long? PersonId { get; set; }

        public Guid? Consumeraltid { get; set; }
        public string? ConsumerNo { get; set; }
        public string? LegacyConsumerCode { get; set; }

        public string? Firstname { get; set; }

        public string? Lastname { get; set; }

        public string? Fullname { get; set; }

        public string? Email { get; set; }

        public string? Phoneno { get; set; }

        public string? Accountno { get; set; }

        public string? Address { get; set; }

        public string? City { get; set; }

        public int? Stateid { get; set; }

        public int? Districtid { get; set; }

        public string? Pincode { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public int? Adminhierarchyid { get; set; }
        public int? NetworkHierarchyId { get; set; }

        public int? Divisionid { get; set; }

        public int? Subdivisionid { get; set; }

        public string? Dtno { get; set; }

        public string? Poleno { get; set; }

        public string? Mruno { get; set; }

        public string? Walkingsequence { get; set; }

        public string? Organizationtype { get; set; }

        public string? Connectiontype { get; set; }

        public string? Prvconsumerid { get; set; }

        public int Billinggroupid { get; set; }

        public long Billingcycleid { get; set; }
        public int BillDay { get; set; }

        public string? Meterid { get; set; }

        public decimal? Connectionload { get; set; }

        public decimal? Sanctionload { get; set; }

        /// <summary>
        /// value --> High, Medium, Low (from lookup table)
        /// </summary>
        public int ConsumerPriority { get; set; }

        public decimal? Initialmeterunits { get; set; }
        public int? AreaTypeid { get; set; }
        public bool? IsPublish { get; set; }
        public decimal? CreditBalence { get; set; }
    }

    public class ConsumerViewModel2
    {
        public long Consumerid { get; set; }
        public string? ConsumerNo { get; set; }
        public string? Meterid { get; set; }
        public string? Fullname { get; set; }
        public string? Phoneno { get; set; }
        public string? Email { get; set; }
        public string? FullAddress { get; set; }
        public string? Billinggroupshortdesc { get; set; }
        public string? Billingcycleshortdesc { get; set; }
        public long Billinggroupid { get; set; }
        public long Billingcycleid { get; set; }
    }

    public class ConsumerViewModel3
    {
        public int Consumerid { get; set; }
        public long? PersonId { get; set; }
        public string? Prvconsumerid { get; set; }
        public string? ConsumerNo { get; set; }
        public string? LegacyConsumerCode { get; set; }
        public string? Firstname { get; set; }
        public string? Lastname { get; set; }
        public string? Fullname { get; set; }
        public string? Email { get; set; }
        public string? Meterid { get; set; }
        public PersonViewModel? Person { get; set; }
    }

    public class TariffCateogryViewModelV2
    {
        public int Tariffcategoryid { get; set; }
        public string? Tariffcategorysyscode { get; set; }
        public string? Tariffcategoryshortdesc { get; set; }
        public string? Tariffcategorylongdesc { get; set; }
        public int? Supplytypeid { get; set; }
        public string? Supplytypesyscode { get; set; }
        public string? Supplytypeshortdesc { get; set; }
        public string? Supplytypelongdesc { get; set; }
    }

    // Lightweight DTOs and small helper models
    public class ConsumerUnitDto
    {
        public long ConsumerId { get; set; }
        public string PrvConsumerId { get; set; } = string.Empty;
        public string MeterId { get; set; } = string.Empty;
        public decimal ConsumeUnit { get; set; }
        public decimal CorrectionFactor { get; set; }
        public string ServiceType { get; set; } = string.Empty;
        public int? ValidationStatus { get; set; }
        public int ConsumerStatus { get; set; }
        public DateTime? StatusChangeDate { get; set; }
        public DateTime? ServiceStartDate { get; set; }
    }
}
