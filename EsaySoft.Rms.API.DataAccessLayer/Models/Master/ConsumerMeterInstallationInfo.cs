using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class ConsumerMeterInstallationInfo : BaseEntity
    {
        public long ConsumerMeterInstallationInfoId { get; set; }
        public long ConsumerId { get; set; }
        public int MeterId { get; set; }
        public string? HouseNo { get; set; }
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; }
        public string? Landmark { get; set; }
        public string PostalCode { get; set; } = string.Empty;
        public string TownVillage { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string StateName { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
        public string? PremiseId { get; set; }

        public string FullAddress
        {
            set { }
            get
            {
                var addressParts = new List<string?>
                {
                    AddressLine1,
                    AddressLine2,
                    Landmark,
                    TownVillage,
                    District,
                    StateName,
                    PostalCode,
                    CountryName
                };

                return string.Join(", ", addressParts.Where(part => !string.IsNullOrWhiteSpace(part)));
            }
        }
        public int? StreetId { get; set; }
        public int? CityId { get; set; }
        public int? StateId { get; set; }
        public int? CountryId { get; set; }
        public Consumer? Consumer { get; set; }
        public Meter? Meter { get; set; }
        public virtual Street? Street { get; set; }
        public virtual City? City { get; set; }
        public virtual Country? Country { get; set; }
        public virtual State? State { get; set; }
    }
}
