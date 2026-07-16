using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Helper;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class LocationWiseProcessSummaryRepository : Repository<LocationWiseProcessSummary>, ILocationWiseProcessSummaryRepository
    {
        private readonly EsaysoftRmsContext _context;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly ISqlQueryExecutor _sqlExecutor;

        public LocationWiseProcessSummaryRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService geneticDataProcessService, ISqlQueryExecutor sqlExecutor) : base(dbContext)
        {
            _context = dbContext;
            _genericMethodUtility = geneticDataProcessService;
            _sqlExecutor = sqlExecutor;
        }

		/// <summary>
		/// Method for Generate month location wise summary data
		/// </summary>
		/// <param name="finyearId"></param>
		/// <param name="finyearDetailId"></param>
		/// <param name="startDate"></param>
		/// <returns></returns>
        public async Task<List<LocationWiseProcessSummaryViewModel>> GetLocationWiseProcessSummaryAsync(int finyearId, int finyearDetailId, DateTime startDate)
        {
            const string sql = @"select 	x.admin_hierarchy_id as AdminHierarchyId, x.billing_group_id as BillingGroupId, x.category_id as CategoryId, 
											@finyearId as FinyearId, @finyearDetailId as FinyearDetailId, x.tariff_id as TariffId,
											sum(case when x.consumer_status = @activeStatus then 1 else 0 end) ActiveConsumerCount,
											sum(case when x.consumer_status = @tempDisconnectStatus then 1 else 0 end) TempDisconnectConsumerCount,
											sum(case when x.consumer_status = @permDisconnectStatus then 1 else 0 end) PermDisconnetConsumerCount,
											sum(x.meterreading) TotalReadingReceiveCount,
											sum(x.valid_meter_reading) TotalValidReadingCount,
											sum(x.invalid_meter_reading) TotalInValidReadingCount,
											sum(meter_consume_units) TotalConsumerUnit,
											sum(x.billed) TotalBilledConsumerCount,
											sum(case when x.consumer_status = @activeStatus then 1 else 0 end) - sum(x.billed ) TotalUnBilledCounsumerCount,
											sum(x.valid_bill) TotalValidBillConsumerCount,
											sum(x.invalid_bill) TotalInvalidBillConsumerCount,
											sum(x.bill_amount) TotalBilledAmount,
											sum(x.full_paid) FullPaidConsumerCount,
											sum(x.partial_paid) PartialPaidConsumerCount,
											sum(x.paid_amount) TotalReceiveAmount,
											sum(x.defaulter) DefaulterCount,
											sum(x.defaulter_amount) TotalDefaulterAmount
									from (
										select c.admin_hierarchy_id, c.billing_group_id, c.consumer_id, tc.category_id, c.status_change_date, csi.service_start_date, csi.tariff_id,
												cch.connection_status_id as consumer_status,
												case when mr.meter_reading_id  is null then 0 else 1 end meterreading,
												case when mr.meter_consume_units is null then 0 else mr.meter_consume_units end as meter_consume_units,
												case when coalesce(mr.is_accept,false) = true or mr.validation_status in (355,357) then 1 else 0 end valid_meter_reading,
												case when mr.meter_reading_id  is not null and coalesce(mr.is_accept,false) = false and mr.validation_status in (356,358) then 1 else 0 end invalid_meter_reading,
												case when bh.id is null then 0 else 1 end billed,
												case when lower(bh.bill_status) ='validated' then 1 else 0 end as valid_bill,
												case when lower(bh.bill_status) !='validated' then 1 else 0 end as invalid_bill,
												case when bh.id is null then 1 else 0 end unbilled,
												case when bh.total_payable_amount is null then 0 else (bh.total_payable_amount - coalesce(bh.arrear_amount,0)) end as bill_amount,
												case when coalesce(pc.paid_amount,0) is null then 0 else coalesce(pc.paid_amount,0) end as paid_amount,
												case when bh.current_due_amount>0 and coalesce(pc.paid_amount,0) >= bh.current_due_amount then 1 else 0 end full_paid,
												case when bh.current_due_amount>0 and coalesce(pc.paid_amount,0)< bh.current_due_amount then 1 else 0 end partial_paid,
												case when bh.current_due_amount>0 and bh.current_due_amount >= coalesce(pc.paid_amount,0) and now()::date > bh.bill_due_date then 1 else 0 end defaulter,
												case when bh.current_due_amount>0 and bh.current_due_amount >= coalesce(pc.paid_amount,0) and now()::date > bh.bill_due_date then (bh.current_due_amount-coalesce(pc.paid_amount,0)) else 0 end defaulter_amount
											from master.financial_year_detail fd, master.consumer c
											inner join master.consumer_connection_history cch on cch.consumer_id = c.consumer_id
											inner join (SELECT *, ROW_NUMBER() OVER (PARTITION BY consumer_id ORDER BY tariff_applicable_on DESC) AS rn
    													FROM master.consumer_supply_info 
    													WHERE tariff_applicable_on::date <= (select end_date::date from master.financial_year_detail where id = @finyearDetailId)) csi on csi.consumer_id  = c.consumer_id 
											inner join master.consumer_meter_installation_info cmii on cmii.consumer_id = c.consumer_id 
											inner join master.tariff_category tc on tc.tariff_category_id = csi.tariff_id 
											inner join master.meter m on m.id  = cmii.meter_id 
											left join trans.meter_reading mr on mr.meter_id  = m.meter_id and mr.finyear_detail_id = @finyearDetailId
											left join trans.billing_header bh on bh.consumer_id = c.consumer_id and bh.finyear_detail_id  = @finyearDetailId and lower(bh.bill_status) !='cancelled'
											left join trans.payment_collection pc on pc.finyear_detail_id  = bh.finyear_detail_id and pc.billing_header_id   = bh.id 
											where fd.id = @finyearDetailId and  c.is_deleted =false and cmii.is_active =true
											and  csi.service_start_date::Date <= fd.end_date::date 
											and  csi.rn =1
											and fd.end_date::date between cch.from_date::date and coalesce(cch.to_date,fd.end_date::date)::date
										) x
									group by x.admin_hierarchy_id, x.billing_group_id, x.category_id, x.tariff_id";

            var parameters = new Dictionary<string, object?>
            {
                ["finyearId"] = finyearId,
                ["finyearDetailId"] = finyearDetailId,
				["activeStatus"] = (int)ConsumerStatusEnum.Active,
				["tempDisconnectStatus"] = (int)ConsumerStatusEnum.TemporarilyDisconnected,
				["permDisconnectStatus"] = (int)ConsumerStatusEnum.PermanentlyDisconnected
            };

            var data = await _sqlExecutor.ExecuteAsync<LocationWiseProcessSummaryViewModel>(sql, parameters);
            return data;
        }

		/// <summary>
		/// Method for Fetch Data by Month id
		/// </summary>
		/// <param name="monthId"></param>
		/// <returns></returns>
        public async Task<List<LocationWiseProcessSummary>> GetLocationWiseProcessSummaryByMonthId(int monthId)
        {
            return await _context.LocationWiseProcessSummaries.Where( s=> s.FinyearDetailId == monthId ).ToListAsync();
        }
    }
}