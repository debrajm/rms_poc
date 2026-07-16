using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Utilities.Validation
{
    public class MeterDumpValidator : AbstractValidator<Meterimportdump>
    {
        public MeterDumpValidator(
            string dataPattern, string meterPattern, string checkOnlyCharacter,
            Dictionary<string, Meter> msnDict
        )
        {
            //MSN
            RuleFor(x => x.Msn)
                .NotEmpty().WithMessage("Missing MSN")
                .Matches(meterPattern).WithMessage("Invalid MSN format")
                .Must( msn =>
                {
                    if(string.IsNullOrWhiteSpace(msn)) return false;
                    var trimmed = msn.Trim();
                    return !msnDict.ContainsKey(trimmed);
                }).WithMessage("Duplicate MSN");

            RuleFor(x => x.Accuracyclass)
                .NotNull().WithMessage("Missing Accuracy Class")
                //.GreaterThan(0).WithMessage("Accuracy Class must be greater than 0.")
                //.LessThanOrEqualTo(1).WithMessage("Accuracy Class cannot exceed 1.")
                .Must(v => v == null || decimal.Round(v.Value, 2) == v)
                .WithMessage("Invalid Accuracy Class");

            RuleFor(x => x.Makeofmeter).NotEmpty().WithMessage("Missing Make of Meter");

            RuleFor(x => x.Volume).NotEmpty().WithMessage("Missing Volume")
                .Matches(dataPattern).WithMessage("Invalid Volume").When(x => !string.IsNullOrEmpty(x.Volume));

            RuleFor(x => x.Qmin).NotEmpty().WithMessage("Missing Qmin")
                .Matches(dataPattern).WithMessage("Invalid Qmin").When(x => !string.IsNullOrEmpty(x.Qmin));

            RuleFor(x => x.Qt).NotEmpty().WithMessage("Missing Qt")
                .Matches(dataPattern).WithMessage("Invalid Qt").When(x => !string.IsNullOrEmpty(x.Qt));

            RuleFor(x => x.Qmax).NotEmpty().WithMessage("Missing Qmax")
                .Matches(dataPattern).WithMessage("Invalid Qmax").When(x => !string.IsNullOrEmpty(x.Qmax));

            RuleFor(x => x.Pmax).NotEmpty().WithMessage("Missing Pmax")
                .Matches(dataPattern).WithMessage("Invalid Pmax").When(x => !string.IsNullOrEmpty(x.Pmax));

            RuleFor(x => x.Communicationtype).NotEmpty().WithMessage("Missing Communication Type")
                .Matches(checkOnlyCharacter).WithMessage("Invalid Communication Type");

            RuleFor(x => x.Protocol).NotEmpty().WithMessage("Missing Protocol")
                .Matches(checkOnlyCharacter).WithMessage("Invalid Protocol");

            RuleFor(x => x.MF).NotNull().WithMessage("Missing MF")
                .Must(v => v == null || decimal.Round(v.Value, 2) == v)
                .WithMessage("Invalid MF");

            RuleFor(x => x.InitialReading).NotNull().WithMessage("Missing Initial Reading")
                .Must(v => v == null || decimal.Round(v.Value, 3) == v)
                .WithMessage("Invalid Initial Reading");
        }
    }
}
