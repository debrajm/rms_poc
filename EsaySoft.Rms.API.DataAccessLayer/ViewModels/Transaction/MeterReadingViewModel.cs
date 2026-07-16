//using Microsoft.AspNetCore.Http.HttpResults;
using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using static System.Net.Mime.MediaTypeNames;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    /// <summary>
    /// Class for MeterReading on 23/05/2024
    /// </summary>
    public class MeterReading
    {
        public List<MeterReadingViewModel>? MeterReadingViewModels { get; set; }
    }

    public class MeterReadingViewModel
    {
        #region meterreading
        public int Finyeardetailid { get; set; }
        public int Finyearid { get; set; }
        public decimal pastmtrunit { get; set; }
        public decimal curmtrunit { get; set; }
        public decimal diffmtrunit { get; set; }
        public DateTime pastmtrdt { get; set; }
        public DateTime curmtrdt { get; set; }
        public decimal kwhval { get; set; }
        public decimal kvahval { get; set; }
        public decimal? pf { get; set; }
        #endregion

        #region meter
        public string? mtrslno { get; set; }
        public int mtrtype { get; set; }
        #endregion
    }

    public class MeterReadingDataViewModel
    {
        #region Meterreading
        public long Id { get; set; }
        public string? Meterid { get; set; }
        public int? Meterreadingmonth { get; set; }
        public int? Meterreadingyear { get; set; }
        public decimal? Meterpastreading { get; set; }
        public decimal? Metercurrreading { get; set; }
        public decimal? Meterconsumeunits { get; set; }
        public DateTime? Meterpastreadingdate { get; set; }
        public DateTime? Metercurrentreadingddate { get; set; }
        public DateTime? Meterreadingprocessdate { get; set; }
        public decimal? Powerfactorrefvalue { get; set; }
        public int? Meterphasetype { get; set; }
        public int? Validationstatus { get; set; }
        public bool isaccept { get; set; }
        public bool ismodification { get; set; }
        public bool isassessment { get; set; }

        public decimal? Rkvah { get; set; }
        public string? Status { get; set; }
        public decimal? Mdkva { get; set; }
        public decimal? Reliabilityindex { get; set; }
        public decimal? Avgmeterreading { get; set; }
        public decimal? Mdkw { get; set; }
        public DateTime? Mdkwts { get; set; }
        public DateTime? Mdkvats { get; set; }
        public int? Pwrondur { get; set; }
        #endregion
    }
    public class PostMeterReading
    {
        public List<TransTConsumptionMonthlyModel>? Postmtrreadings { get; set; }
    }

    public class TransTConsumptionMonthlyModel
    {
        [JsonPropertyName("mdmid")]
        public int MDMId { get; set; }

        [Required]
        [StringLength(50)]
        [JsonPropertyName("msn")]
        public string MSN { get; set; } = default!;

        [Required]
        [JsonPropertyName("rtc")]
        public DateTime RTC { get; set; }

        [JsonPropertyName("monthYear")]
        public int? MonthYear { get; set; }

        [Required]
        [Range(0.0000, double.MaxValue)]
        [JsonPropertyName("totalVB")]
        public decimal TotalVB { get; set; }

        [JsonPropertyName("consumerNo")]
        public string? ConsumerNo { get; set; }

        [JsonPropertyName("readingObservation")]
        public string? ReadingObservation { get; set; }
    }


    public class TransTConsumptionMonthlyModelResult
    {
        public bool IsSuccess => TotalFailed == 0;
        public int TotalProcessed { get; set; }
        public int TotalInserted { get; set; }
        public int TotalUpdated { get; set; }
        public int TotalFailed { get; set; }
        public string? Message { get; set; }
        public List<MeterReadingFailed> Failures { get; set; } = new();
    }
}
