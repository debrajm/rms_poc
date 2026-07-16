using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class Tariffarchival : BaseEntity
{
    public int Tariffarchivalid { get; set; }

    public DateTime Startdate { get; set; }

    public DateTime Enddate { get; set; }

    public Guid Tariffararchivalaltid { get; set; }

    public int Serviceid { get; set; }
}
