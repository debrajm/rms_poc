using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Utilities.Helper
{
    public static class BatchHelper
    {
        public static IEnumerable<List<T>> Batch<T>(IEnumerable<T> source, int batchSize)
        {
            List<T> batch = new List<T>(batchSize);
            foreach (var item in source)
            {
                batch.Add(item);
                if (batch.Count == batchSize)
                {
                    yield return batch;
                    batch = new List<T>(batchSize);
                }
            }
            if (batch.Any())
            {
                yield return batch;
            }
        }
    }
}
