using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class HierarchyNomenclatureViewModel : BaseModel
    {
        public int Hierarchynomenclatureid { get; set; }
        public Guid Hierarchynomenclaturealtid { get; set; }
        public string? Hierarchynomenclaturesyscode { get; set; }
        public string? Hierarchynomenclatureshortdesc { get; set; }
        public string? Hierarchynomenclaturelongdesc { get; set; }
        public int? Hierarchynomenclatureparentid { get; set; }
        public string? HierarchyNomenclarureParentDesc { get; set; }
        public string? Hierarchynomenclatureparentname { get; set; }
        public string? Hierarchynomenclaturetype { get; set; }
        public int? Hierarchynomenclaturelookupid { get; set; }
        public int? Serviceid { get; set; }
        public int TotalRowNo { get; set; }
    }
}
