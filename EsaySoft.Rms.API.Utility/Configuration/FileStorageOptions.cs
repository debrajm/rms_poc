using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Utilities.Configuration
{
    public sealed class LocalStorageOptions
    {
        public string Path { get; init; } = default!;
        public string ConsumerDataPath { get; init; } = default!;
        public string MeterDataPath { get; init; } = default!;
        public string MeterReadingDataPath { get; init; } = default!;
        public string Directory2Path { get; init; } = default!;
        public string PaymentCollectionPath { get; init; } = default!;
        public string MeterBillsPath { get; init; } = default!;
        public string MeterBulkBillsPath { get; init; } = default!;
    }
}
