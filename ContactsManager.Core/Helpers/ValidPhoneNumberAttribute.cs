using System.ComponentModel.DataAnnotations;
using PhoneNumbers;

namespace ContactsManager.Core.Helpers;

public class ValidPhoneNumberAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is null)
            return true;

        var phoneUtil = PhoneNumberUtil.GetInstance();

        try
        {
            var phoneNumber = phoneUtil.Parse(value.ToString(), null);

            return phoneUtil.IsValidNumber(phoneNumber);
        }
        catch (NumberParseException)
        {
            return false;
        }
    }
}