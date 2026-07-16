using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using FluentValidation;

namespace EsaySoft.Rms.API.Utilities.Validation
{
    public class CRMSPaymentInfoValidator : AbstractValidator<CRMSPaymentInfo>
    {
        public CRMSPaymentInfoValidator()
        {
            RuleFor(x => x.ConsumerApplicationNo)
                .NotEmpty().WithMessage("Consumer Application No is required.")
                .MaximumLength(50).WithMessage("Consumer Application No cannot exceed 50 characters.");

            RuleFor(x => x.CRMServiceRequestId)
                .GreaterThan(0).WithMessage("CRM Service Request Id must be greater than zero.");

            RuleFor(x => x.ApplicantName)
                .NotEmpty().WithMessage("Applicant Name is required.")
                .MaximumLength(100).WithMessage("Applicant Name cannot exceed 100 characters.");

            RuleFor(x => x.TariffCategory)
                .NotEmpty().WithMessage("Tariff Category is required.");

            RuleFor(x => x.TotalPayableAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Total Payable Amount must be greater than or equal to zero.");

        }
    }
}
