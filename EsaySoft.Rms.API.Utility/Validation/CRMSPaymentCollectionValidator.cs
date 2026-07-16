using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using FluentValidation;

namespace EsaySoft.Rms.API.Utilities.Validation
{
    public class CRMSPaymentCollectionValidator : AbstractValidator<CRMSPaymentDetail>
    {
        public CRMSPaymentCollectionValidator()
        {
            RuleFor(x => x.CRMSPaymentInfoId)
                .NotEmpty().WithMessage("Missing CRM Demand Note Infor");

            RuleFor(x => x.Paymentcollectionmonth)
                .NotEmpty().WithMessage("Missing Payment Collection Month")
                .InclusiveBetween(1, 12).WithMessage("Payment Collection Month must be between 1 and 12");

            RuleFor(x => x.PaymentCollectionyear)
                .NotEmpty().WithMessage("Missing Payment Collection Year")
                .InclusiveBetween(2000, 2100).WithMessage("Payment Collection Year must be between 2000 and 2100");

            RuleFor(x => x.PaymentMode)
                .NotEmpty().WithMessage("Missing Payment Mode")
                .MaximumLength(50).WithMessage("Payment Mode cannot exceed 50 characters");

            RuleFor(x => x.PaymentCollectionDate)
                .NotEmpty().WithMessage("Missing Payment Collection Date")
                .Must(date => date.HasValue && date.Value.Date <= DateTime.UtcNow.Date)
                .WithMessage("Payment Collection Date cannot be in the future");

            RuleFor(x => x.PayableAmount)
                .NotEmpty().WithMessage("Missing Payable Amount")
                .GreaterThan(0).WithMessage("Payable Amount must be greater than 0");

            RuleFor(x => x.PaidAmount)
                .NotEmpty().WithMessage("Missing Paid Amount")
                .GreaterThan(0).WithMessage("Paid Amount must be greater than 0")
                .LessThanOrEqualTo(x => x.PayableAmount).WithMessage("Paid Amount cannot exceed Payable Amount");

            RuleFor(x => x.DueAmount)
                .NotNull().WithMessage("Missing Due Amount")
                .GreaterThanOrEqualTo(0).WithMessage("Due Amount cannot be negative");

            RuleFor(x => x.PaymentCollectionStatus)
                .NotEmpty().WithMessage("Missing Payment Collection Status")
                .MaximumLength(50).WithMessage("Payment Collection Status cannot exceed 50 characters");

            When(x => x.PaymentMode.ToLower().Equals("cheque", StringComparison.OrdinalIgnoreCase), () =>
            {
                RuleFor(x => x.ChequeNo)
                    .NotEmpty().WithMessage("Missing Cheque Number")
                    .MaximumLength(50).WithMessage("Cheque Number cannot exceed 50 characters");
                RuleFor(x => x.ChequeDate)
                    .NotEmpty().WithMessage("Missing Cheque Date")
                    .LessThanOrEqualTo(DateTime.Now).WithMessage("Cheque Date cannot be in the future");
                RuleFor(x => x.DraweeBank)
                    .NotEmpty().WithMessage("Missing Drawee Bank")
                    .MaximumLength(100).WithMessage("Drawee Bank cannot exceed 100 characters");
            });

            When(x => 
                !x.PaymentMode.ToLower().Equals("cash", StringComparison.OrdinalIgnoreCase) &&
                !x.PaymentMode.ToLower().Equals("cheque", StringComparison.OrdinalIgnoreCase),
            () =>
            {
                RuleFor(x => x.TrasactionNo)
                    .NotEmpty().WithMessage("Missing Transaction Number")
                    .MaximumLength(100).WithMessage("Transaction Number cannot exceed 100 characters");
                RuleFor(x => x.TrasactionDate)
                    .NotEmpty().WithMessage("Missing Transaction Date")
                    .LessThanOrEqualTo(DateTime.Now).WithMessage("Transaction Date cannot be in the future");
            });

            RuleFor(x => x.PaymentReceiptNo)
                .MaximumLength(100).WithMessage("Payment Receipt Number cannot exceed 100 characters");
        }
    }
}
