using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using FluentValidation;

namespace EsaySoft.Rms.API.Utilities.Validation
{
    public class ConsumerDumpValidator : AbstractValidator<ConsumerImportDump>
    {
        public ConsumerDumpValidator(
            string mobilePattern,
            string landlinePattern,
            string emailPattern,
            string decimalPattern,
            Dictionary<string, int> lookupDict,
            Dictionary<string, object> adminDict,
            Dictionary<string, object> billGrpDict,
            Dictionary<string, object> tariffCatDict,
            Dictionary<long, List<BillingGroupMappingInfoViewModel>> billingGroupMappingDict,
            Dictionary<string, Meter> meterDict,
            HashSet<string> assignedMsns,
            HashSet<string> validatedMsns,
            Dictionary<string, Consumer> consumerLegacyCodeDict,
            Dictionary<string, int> countryByName,
            Dictionary<int, List<State>> statesByCountry,
            Dictionary<int, List<City>> citiesByState,
            Dictionary<int, List<Street>> streetsByCity
        )
        {
            //Legacy Consumer Code
            RuleFor(x => x.LegacyConsumerCode)
                .NotEmpty().WithMessage("Missing Legacy Consumer Code")
                .Must(legacyConsumerCode =>
                {
                    if (string.IsNullOrWhiteSpace(legacyConsumerCode)) return false;
                    var trimmed = legacyConsumerCode.Trim();
                    return !consumerLegacyCodeDict.ContainsKey(trimmed);
                }).WithMessage("Duplicate Legacy Consumer Code");

            // Mobile
            RuleFor(x => x.MobileNumber)
                .Matches(mobilePattern).When(x => !string.IsNullOrWhiteSpace(x.MobileNumber))
                .WithMessage("Invalid Mobile Number");

            RuleFor(x => x.AlternateMobileNumber)
                .Matches(mobilePattern).When(x => !string.IsNullOrWhiteSpace(x.AlternateMobileNumber))
                .WithMessage("Invalid Alternate Mobile Number");

            // Landline
            RuleFor(x => x.LandlineNumber.ToString())
                .Matches(landlinePattern)
                .When(x => x.LandlineNumber != null && !string.IsNullOrWhiteSpace(x.LandlineNumber.ToString()))
                .WithMessage("Invalid Landline Number");

            // Emails
            RuleFor(x => x.EmailID)
                .Matches(emailPattern).When(x => !string.IsNullOrWhiteSpace(x.EmailID))
                .WithMessage("Invalid Email");

            RuleFor(x => x.AlternateEmailID)
                .Matches(emailPattern).When(x => !string.IsNullOrWhiteSpace(x.AlternateEmailID))
                .WithMessage("Invalid Alternate Email");

            // Decimals
            RuleFor(x => x.MeterCTRatio)
                .Must(val => IsValidDecimal(val, decimalPattern)).WithMessage("Invalid MeterCTRatio");

            RuleFor(x => x.MeterPTRatio)
                .Must(val => IsValidDecimal(val, decimalPattern)).WithMessage("Invalid MeterPTRatio");

            RuleFor(x => x.MF)
                .Must(val => IsValidDecimal(val, decimalPattern)).WithMessage("Invalid MF");

            RuleFor(x => x.ConnectedCTRatio)
                .Must(val => IsValidDecimal(val, decimalPattern)).WithMessage("Invalid ConnectedCTRatio");

            RuleFor(x => x.ConnectedPTRatio)
                .Must(val => IsValidDecimal(val, decimalPattern)).WithMessage("Invalid ConnectedPTRatio");

            // Service Start Date
            RuleFor(x => x.ServiceStartDate)
                .NotNull().WithMessage("Missing Service Start Date");

            //Meter Install Date
            RuleFor(x => x.MeterInstallDate)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Missing Meter Install Date")
                .Must(x => x <= DateTime.UtcNow).WithMessage("Meter Install Date cannot be a future date");

            RuleFor(x => x)
                .Must(x =>
                {
                    if (x.MeterInstallDate == null || x.ServiceStartDate == null) return true;
                    return x.MeterInstallDate <= x.ServiceStartDate;
                })
                .WithMessage("Meter Install Date cannot be greater than Service Start Date");

            // Billing Group
            RuleFor(x => x.BillingGroup)
                .Must(code => string.IsNullOrWhiteSpace(code) || billGrpDict.ContainsKey(code.Trim()))
                .WithMessage("Invalid Billing Group");

            // Admin Hierarchy
            RuleFor(x => x.OfficeCode)
                .Must((consumer, officeCode) =>
                {
                    if (string.IsNullOrWhiteSpace(consumer.BillingGroup) ||
                        string.IsNullOrWhiteSpace(officeCode))
                        return false;

                    if (!billGrpDict.TryGetValue(consumer.BillingGroup.Trim(), out var bgObj))
                        return false;

                    var billingGroup = (BillingGroupViewModel)bgObj;
                    if (!billingGroupMappingDict.TryGetValue(billingGroup.Billinggroupid, out var mapping))
                        return false;

                    return mapping.Any(m =>
                        !string.IsNullOrWhiteSpace(m.AdminHierarchySyscode) &&
                        string.Equals( m.AdminHierarchySyscode?.Trim(), 
                        officeCode?.Trim(), StringComparison.OrdinalIgnoreCase));
                })
                .WithMessage("Invalid Office Code for selected Billing Group.");

            // Tariff
            RuleFor(x => x.TariffCode)
                .Must(code => string.IsNullOrWhiteSpace(code) || tariffCatDict.ContainsKey(code.Trim()))
                .WithMessage("Invalid Tariff Code");

            // MSN
            RuleFor(x => x.MSN)
                .NotEmpty().WithMessage("Missing MSN")
                .Must(msn => {
                    if (string.IsNullOrWhiteSpace(msn)) return false;
                    return meterDict.ContainsKey(msn.Trim());
                }).WithMessage("Invalid MSN")
                .Must(msn => {
                    if (string.IsNullOrWhiteSpace(msn)) return true;
                    var trimmed = msn.Trim();
                    return !(assignedMsns.Contains(trimmed) || validatedMsns.Contains(trimmed));
                }).WithMessage("MSN already assigned");

            // Supply Type
            RuleFor(x => x.ConnectionType)
                .Must((consumer, connectionType) =>
                {
                    if (string.IsNullOrWhiteSpace(consumer.BillingGroup) ||
                        string.IsNullOrWhiteSpace(connectionType))
                        return false;

                    if (!billGrpDict.TryGetValue(consumer.BillingGroup.Trim(), out var bgObj))
                        return false;

                    var billingGroup = (BillingGroupViewModel)bgObj;
                    if (!billingGroupMappingDict.TryGetValue(billingGroup.Billinggroupid, out var mapping))
                        return false;

                    return mapping.Any(m =>
                        !string.IsNullOrWhiteSpace(m.Supplytypesyscode) &&
                        string.Equals(
                            m.Supplytypesyscode.Trim(),
                            connectionType?.Trim(),
                            StringComparison.OrdinalIgnoreCase
                        ));
                })
                .WithMessage("Invalid Connection Type for selected Billing Group.");

            // Lookup fields
            //RuleFor(x => x.ConnectionType)
            //    .Must(val => string.IsNullOrWhiteSpace(val) || lookupDict.ContainsKey(val.Trim()))
            //    .WithMessage("Invalid ConnectionType");

            RuleFor(x => x.Category)
                .Must(val => string.IsNullOrWhiteSpace(val) || lookupDict.ContainsKey(val.Trim()))
                .WithMessage("Invalid Category");

            RuleFor(x => x.PaymentType)
                .Must(val => string.IsNullOrWhiteSpace(val) || lookupDict.ContainsKey(val.Trim()))
                .WithMessage("Invalid PaymentType");

            RuleFor(x => x.ConnectionStatus)
                .Must(val => string.IsNullOrWhiteSpace(val) || lookupDict.ContainsKey(val.Trim()))
                .WithMessage("Invalid ConnectionStatus");

                RuleFor(x => x.LoadType)
                .Must(val => string.IsNullOrWhiteSpace(val) || lookupDict.ContainsKey(val.Trim()))
                .WithMessage("Invalid LoadType");

            RuleFor(x => x.MeterLocation)
                .Must(val => string.IsNullOrWhiteSpace(val) || lookupDict.ContainsKey(val.Trim()))
                .WithMessage("Invalid MeterLocation");

            RuleFor(x => x.AreaType)
                .Must(val => string.IsNullOrWhiteSpace(val) || lookupDict.ContainsKey(val.Trim()))
                .WithMessage("Invalid AreaType");

            //Billing Address
            RuleFor(x => x)
               .Custom((input, context) =>
               {
                   //Country
                   if (string.IsNullOrWhiteSpace(input.BillingCountry) || !countryByName.TryGetValue(input.BillingCountry, out int countryId))
                   {
                       context.AddFailure("Billing Country is required and must be valid");
                       return;
                   }

                   //State
                   if (!statesByCountry.TryGetValue(countryId, out var states))
                   {
                       context.AddFailure("Billing State is required and must be valid");
                       return;
                   }
                   State? state = states.FirstOrDefault(s => s.StateName != null && s.StateName.Equals(input.BillingStateRegion, StringComparison.OrdinalIgnoreCase));
                   if (state == null)
                   {
                       context.AddFailure("Billing State is required and must be valid");
                       return;
                   }

                   //City
                   if (!citiesByState.TryGetValue(state.StateId, out var cities))
                   {
                       context.AddFailure("Billing City is required and must be valid");
                       return;
                   }
                   City? city = cities.FirstOrDefault(c => c.CityName != null && c.CityName.Equals(input.BillingDistrict, StringComparison.OrdinalIgnoreCase));
                   if (city == null)
                   {
                       context.AddFailure("Billing City is required and must be valid");
                       return;
                   }

                   //Street
                   if (!streetsByCity.TryGetValue(city.CityId, out var streets))
                   {
                       context.AddFailure("Billing Street is required and must be valid");
                       return;
                   }
                   Street? street = streets.FirstOrDefault(st => st.StreetName != null && st.StreetName.Equals(input.BillingTownVillage, StringComparison.OrdinalIgnoreCase));
                   if (street == null)
                   {
                       context.AddFailure("Billing Street is required and must be valid");
                       return;
                   }
               });

            //Installation Address
            RuleFor(x => x)
                .Custom((input, context) =>
                {
                    //Country
                    if (string.IsNullOrWhiteSpace(input.InstallationCountry) || !countryByName.TryGetValue(input.InstallationCountry, out int countryId))
                    {
                        context.AddFailure("Installation Country is required and must be valid");
                        return;
                    }

                    //State
                    if (!statesByCountry.TryGetValue(countryId, out var states))
                    {
                        context.AddFailure("Installation State is required and must be valid");
                        return;
                    }
                    State? state = states.FirstOrDefault(s => s.StateName != null && s.StateName.Equals(input.InstallationStateRegion, StringComparison.OrdinalIgnoreCase));
                    if (state == null)
                    {
                        context.AddFailure("Installation State is required and must be valid");
                        return;
                    }

                    //City
                    if (!citiesByState.TryGetValue(state.StateId, out var cities))
                    {
                        context.AddFailure("Installation City is required and must be valid");
                        return;
                    }
                    City? city = cities.FirstOrDefault(c => c.CityName != null && c.CityName.Equals(input.InstallationDistrict, StringComparison.OrdinalIgnoreCase));
                    if (city == null)
                    {
                        context.AddFailure("Installation City is required and must be valid");
                        return;
                    }

                    //Street
                    if (!streetsByCity.TryGetValue(city.CityId, out var streets))
                    {
                        context.AddFailure("Installation Street is required and must be valid");
                        return;
                    }
                    Street? street = streets.FirstOrDefault(st => st.StreetName != null && st.StreetName.Equals(input.InstallationTownVillage, StringComparison.OrdinalIgnoreCase));
                    if (street == null)
                    {
                        context.AddFailure("Installation Street is required and must be valid");
                        return;
                    }
                });
        }

        private bool IsValidDecimal(object? val, string pattern)
        {
            if (val == null) return true;
            return Regex.IsMatch(val.ToString() ?? "", pattern);
        }
    }
}
