namespace EsaySoft.Rms.API.Utilities.VoucherGeneration.Impl
{
    public class VoucherGeneration : IVoucherGeneration
    {

        public string BillGeneration(string year, string month, int billid, long consumerId)
        {
            try
            {
                string billNo = string.Empty;               
                int paddingLen = 5;

                billNo = consumerId.ToString() + "/" + month + year + "/" + billid.ToString().PadLeft(paddingLen, '0');

                return billNo;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public string ReceiptGeneration(string year, string month, long billid)
        {
            try
            {
                string billNo = string.Empty;
                Random rnd = new Random();
                int rndNo = rnd.Next(1, 20);
                int paddingLen = 5;

                billNo = "RECEIPT" + "/" + month.PadLeft(2, '0') + year + "/" + rndNo.ToString().PadLeft(paddingLen, '0');

                return billNo;

            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
