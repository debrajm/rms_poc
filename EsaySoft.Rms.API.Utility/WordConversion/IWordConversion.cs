namespace EsaySoft.Rms.API.Utilities.WordConversion
{
    public interface IWordConversion
    {
        string ConvertAmountToWords(decimal amount, string currencyCode, string majorUnit, string minorUnit);
    }
}
