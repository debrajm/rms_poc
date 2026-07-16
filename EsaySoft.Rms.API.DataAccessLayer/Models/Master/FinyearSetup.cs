using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;
public  class FinyearSetup : BaseEntity
{
    public int Id { get; set; }
    public int Companyid { get; set; }
    public int Serviceid { get; set; }
    public int Startmonth { get; set; }
    public int Endmonth { get; set; }
}

