namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class ConsumerBankViewModel
    {
        public long Id { get; set; }
        public long ConsumerId { get; set; }
        public int BankId { get; set; }
        public string? BankName { get; set; }
        public int AccountTypeId { get; set; }
        public string? AccountType { get; set; }
        public string? AccountNo { get; set; }
        public string? AccountHolderName { get; set; }
        public string? MICR { get; set; }
    }
}
