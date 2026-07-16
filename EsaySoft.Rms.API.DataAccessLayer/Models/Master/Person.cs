using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class Person : BaseEntity
    {
        public long PersonId { get; set; }
        public string Salutation { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName { set { }  get { return Salutation + " " + FirstName + " " + LastName; } }
        public string? GuardianName { get; set; }
        public string? HouseNo { get; set; }
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; }
        public string? Landmark { get; set; }
        public string PostalCode { get; set; } = string.Empty;
        public string TownVillage { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string StateName { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;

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
        public string MobileNo { get; set; } = string.Empty;
        public string? AlternateMobileNo { get; set; }
        public string? PhoneNo { get; set; }
        public string? EmailId { get; set; }
        public string? AlternateEmailId { get; set; }
        public int? StreetId { get; set; }
        public int? CityId { get; set; }
        public int? StateId { get; set; }
        public int? CountryId { get; set; }

        public virtual Street? Street { get; set; }
        public virtual City? City { get; set; }
        public virtual Country? Country { get; set; }
        public virtual State? State { get; set; }


        public ICollection<Consumer>? Consumers { get; set; }
    }
}
