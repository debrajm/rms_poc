namespace EsaySoft.Rms.API.Utilities.VoucherGeneration
{
    public interface IVoucherGeneration
    {
        string BillGeneration(string year, string month, int billid, long consumerId);
        string ReceiptGeneration(string year, string month, long billid);
    }
}
