using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Helper;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class ConsumerBillingSummaryRepository : Repository<ConsumerBillingSummary>, IConsumerBillingSummaryRepository
    {
        private readonly EsaysoftRmsContext _context;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly ISqlQueryExecutor _sqlExecutor;

        public ConsumerBillingSummaryRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService geneticDataProcessService, ISqlQueryExecutor sqlExecutor) : base(dbContext)
        {
            _context = dbContext;
            _genericMethodUtility = geneticDataProcessService;
            _sqlExecutor = sqlExecutor;
        }

        /// <summary>
        /// Method to update consumer billing summary info
        /// </summary>
        /// <returns></returns>
        public async Task UpdateConsumerBillingSummmaryInfo()
        {
            await GenerateNewConsumerData();
        }

        /// <summary>
        /// Method to get total record count
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetTotalRecordCount()
        {
            return await _context.ConsumerBillingSummaries.CountAsync();
        }

        /// <summary>
        /// Method to get consumer ids batch
        /// </summary>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <returns></returns>
        public async Task<IEnumerable<long>> GetConsumerIdsBatch(int skip, int take)
        {
            return await _context.ConsumerBillingSummaries
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .Skip(skip)
                .Take(take)
                .Select(c => c.ConsumerId)
                .ToListAsync();
        }

        /// <summary>
        /// Method to fetch consumer related view data
        /// </summary>
        /// <param name="consumerIds"></param>
        /// <returns></returns>
        public async Task<List<ConsumerBillingSummaryViewModel>> GetUpdatedConsumerSummaryData(List<long> consumerIds)
        {
            const string sql = @"select     cbs.id, c.consumer_id as ConsumerId, mr.meter_current_reading as LastMeterReading, 
                                            mr.last_reading_date as LastMeterReadingDate, mr.meter_consume_units as LastConsumeUnit,
                                            bh.id as BillingHeaderId, bh.bill_no as LastBillNo, bh.current_due_amount as LastBillAmount,
                                            pcd.payment_collection_detail_id as PaymentCollectionDetailId, pcd.paid_amount as LastPaidAmount, 
                                            pcd.payment_collection_date as LastPaymentDate,
                                            case when pcd.payment_collection_detail_id is null then bh.current_due_amount 
            	                                 when pcd.finyear_detail_id != bh.finyear_detail_id then cbs.due_amount  + bh.current_due_amount 
                                                 when pcd.due_amount >=0 then pcd.due_amount else cbs.due_amount  end as DueAmount,
                                            case when pcd.due_amount <0 then pcd.due_amount * -1 else cbs.advance_amount  end as AdvanceAmount
                                    from master.consumer c
                                    inner join trans.consumer_billing_summary cbs on cbs.consumer_id = c.consumer_id 
                                    left join (select mr.meter_id, mr.meter_consume_units, mr.meter_current_reading, mr.meter_current_reading_date last_reading_date from trans.meter_reading mr 
                                                where mr.meter_current_reading_date = (select max(x.meter_current_reading_date) from trans.meter_reading x where x.meter_id = mr.meter_id)) mr on mr.meter_id = c.meter_id 
                                    left join (select bh.consumer_id, bh.id, bh.bill_no, bh.current_due_amount, bh.finyear_detail_id  
                                                from trans.billing_header bh 
                                                where bh.bill_status !='Cancelled' and bill_date = (select max(bill_date) from trans.billing_header x 
                                                where x.consumer_id = bh.consumer_id and x.bill_status !='Cancelled')) bh on bh.consumer_id = c.consumer_id 
                                    left join (select pcd.consumer_id, pcd.payment_collection_detail_id, pcd.paid_amount + coalesce(cad.paid_amount,0) as paid_amount, pcd.due_amount, pcd.payable_amount, pcd.payment_collection_date,
                                                    pcd.finyear_detail_id 
                                                from trans.payment_collection_detail pcd 
                                                left join trans.consumer_advance_detail cad on cad.consumer_id = pcd.consumer_id and cad.payment_collection_detail_id = pcd.payment_collection_detail_id 
                                                where pcd.payment_collection_status !='Cancelled'
                                                and pcd.created_on  = (select max(created_on) from trans.payment_collection_detail x 
                                                                             where x.consumer_id = pcd.consumer_id and x.payment_collection_status !='Cancelled'))	pcd on pcd.consumer_id  = c.consumer_id  
  
                                    where c.consumer_id = ANY(@consumerIds);";

            var parameters = new Dictionary<string, object?>
            {
                ["consumerIds"] = consumerIds.ToArray()
            };

            var data = await _sqlExecutor.ExecuteAsync<ConsumerBillingSummaryViewModel>(sql, parameters);
            return data;
        }

        /// <summary>
        /// Method for Fetch Consumer Billing Summary Data
        /// </summary>
        /// <param name="consumerIds"></param>
        /// <returns></returns>
        public async Task<IEnumerable<ConsumerBillingSummary>> GetSummaryRecordsByConsumerIds(List<long> consumerIds)
        {
            return await _context.ConsumerBillingSummaries.Where(c => consumerIds.Contains(c.ConsumerId)).ToListAsync();
        }

        /// <summary>
        /// Method for Fetch Consumer Billing Summary Data by ConsumerId
        /// </summary>
        /// <param name="consumerid"></param>
        /// <returns></returns>
        public async Task<ConsumerBillingSummary> GetConsumerBillSummaryByConsumerId(long consumerid)
        {
            return await _context.ConsumerBillingSummaries.FirstOrDefaultAsync(c => c.ConsumerId == consumerid);
        }

        /// <summary>
        /// Method for Fetch consumer connection history with status mismatch
        /// </summary>
        /// <returns></returns>
        public async Task<List<ConsumerConnectionStatusMismatchViewModel>> GetConsumerConnectionStatusMismatch()
        {
            var today = DateTime.UtcNow.Date;

            var result = await (from cch in _context.ConsumerConnectionHistories
                                join c in _context.Consumers on cch.ConsumerId equals c.Consumerid
                                where today >= cch.FromDate.Date
                                      && today <= (cch.ToDate).Date
                                      && cch.ConnectionStatusId != c.ConsumerStatus
                                select new ConsumerConnectionStatusMismatchViewModel
                                {
                                    ConnectionHistoryId = cch.Id,
                                    ConsumerId = c.Consumerid,
                                    CurrentStatusId = c.ConsumerStatus,
                                    NewStatusId = cch.ConnectionStatusId
                                }).ToListAsync();

            return result;
        }

        #region Private Methods
        /// <summary>
        /// Method to generate new consumer billing summary data
        /// </summary>
        /// <returns></returns>
        private async Task GenerateNewConsumerData()
        {
            const string sql = @"insert into trans.consumer_billing_summary(consumer_id, last_meter_reading, last_meter_reading_date, last_consume_unit, billing_header_id,
			                                last_bill_no, last_bill_amount, payment_collection_detail_id, last_paid_amount, last_payment_date, due_amount, advance_amount,
			                                created_by)
                               select 	c.consumer_id, mr.meter_current_reading, mr.last_reading_date, mr.meter_consume_units, 
                                        bh.id as billing_header_id, bh.bill_no, bh.current_due_amount,
                                        pcd.payment_collection_detail_id, pcd.paid_amount, pcd.payment_collection_date ,
                                        case when pcd.payment_collection_detail_id is null then bh.current_due_amount 
                                             when pcd.finyear_detail_id != bh.finyear_detail_id then bh.current_due_amount         
                                             when pcd.due_amount >=0 then pcd.due_amount else 0 end as due_amount,
                                        case when pcd.due_amount <0 then pcd.due_amount * -1 else 0 end as advance_amount, 1
                                from master.consumer c
                                left join (select mr.meter_id, mr.meter_consume_units, mr.meter_current_reading, mr.meter_current_reading_date last_reading_date from trans.meter_reading mr 
                                            where mr.meter_current_reading_date = (select max(x.meter_current_reading_date) from trans.meter_reading x where x.meter_id = mr.meter_id)) mr on mr.meter_id = c.meter_id 
                                left join (select bh.consumer_id, bh.id, bh.bill_no, bh.current_due_amount, bh.finyear_detail_id 
                                            from trans.billing_header bh 
                                            where bh.bill_status !='Cancelled' and bill_date = (select max(bill_date) from trans.billing_header x 
                                            where x.consumer_id = bh.consumer_id and x.bill_status !='Cancelled')) bh on bh.consumer_id = c.consumer_id 
                                left join (select pcd.consumer_id, pcd.payment_collection_detail_id, pcd.paid_amount, pcd.due_amount, pcd.payable_amount, pcd.payment_collection_date,
                                            pcd.finyear_detail_id
                                            from trans.payment_collection_detail pcd 
                                            where pcd.payment_collection_status !='Cancelled'
                                            and pcd.payment_collection_date = (select max(payment_collection_date) from trans.payment_collection_detail x 
											                                 where x.consumer_id = pcd.consumer_id and x.payment_collection_status !='Cancelled'))	pcd on pcd.consumer_id  = c.consumer_id 	
                                where c.consumer_id not in (select consumer_id from trans.consumer_billing_summary);";

            var parameters = new Dictionary<string, object?>
            {
                ["id"] = 0
            };

            var data = await _sqlExecutor.ExecuteNonQueryAsync(sql, parameters);
        }
        #endregion
    }
}
