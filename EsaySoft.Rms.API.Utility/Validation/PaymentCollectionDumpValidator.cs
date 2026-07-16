using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Utilities.Validation
{
    public class PaymentCollectionDumpValidator : AbstractValidator<PaymentCollectionImportDump>
    {
        public PaymentCollectionDumpValidator(string dataPattern,string paymentPattern, 
                                              string decimalPattern, string checkOnlyCharacter,
                                              Dictionary<string, object> adminDict, 
                                              Dictionary<string, object> billGrpDict)
        {
            RuleFor(x => x.ConsumerId).NotEmpty().WithMessage("Missing ConsumerId");

            RuleFor(x => x.BillNo).NotEmpty().WithMessage("Missing Bill No");

            RuleFor(x => x.BillDate).NotEmpty().WithMessage("Missing Bill Date");

            RuleFor(x => x.PaymentCollectionDate).NotEmpty().WithMessage("Missing Payment Collection date");

            RuleFor(x => x.PaymentMode).NotEmpty().WithMessage("Missing Payment Mode")
                .Matches(checkOnlyCharacter).WithMessage("Invalid Payment Mode");

            RuleFor(x => x.ReceiptNo).NotEmpty().WithMessage("Missing Receipt No");

            RuleFor(x => x.PayableAmount).NotEmpty().WithMessage("Missing Payable Amount")
                .Must(val => IsValidDecimal(val, decimalPattern)).WithMessage("Invalid Payable Amount");
            
            RuleFor(x => x.PaidAmount).NotEmpty().WithMessage("Missing Paid Amount")
                .Must(val => IsValidDecimal(val, decimalPattern)).WithMessage("Invalid Paid Amount");

            RuleFor(x => x.DivisionCode)
                .Must(code => string.IsNullOrWhiteSpace(code) || adminDict.ContainsKey(code.Trim()))
                .WithMessage("Invalid Division Code");

            RuleFor(x => x.SubDivisionCode)
                .Must(code => string.IsNullOrWhiteSpace(code) || adminDict.ContainsKey(code.Trim()))
                .WithMessage("Invalid SubDivision Code");

            // Billing Group
            RuleFor(x => x.BillingGroup)
                .Must(code => string.IsNullOrWhiteSpace(code) || billGrpDict.ContainsKey(code.Trim()))
                .WithMessage("Invalid Billing Group");
        }
        private bool IsValidDecimal(object? val, string pattern)
        {
            if (val == null) return true;
            return Regex.IsMatch(val.ToString() ?? "", pattern);
        }
    }
}
