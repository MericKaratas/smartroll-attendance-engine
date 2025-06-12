using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace AttendanceEngine.Common.Validation;

public class MacAddressAttribute(
    bool allowColons = true, 
    bool allowHyphens = true, 
    bool allowNoSeparators = false
    ) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null) return ValidationResult.Success;

        var macAddress = value.ToString();
        if (string.IsNullOrWhiteSpace(macAddress)) return ValidationResult.Success;

        var patterns = new List<string>();
        
        if (allowColons)
            patterns.Add("^([0-9A-Fa-f]{2}:){5}([0-9A-Fa-f]{2})$");
            
        if (allowHyphens)
            patterns.Add("^([0-9A-Fa-f]{2}-){5}([0-9A-Fa-f]{2})$");
            
        if (allowNoSeparators)
            patterns.Add("^[0-9A-Fa-f]{12}$");

        return patterns.Any(pattern => Regex.IsMatch(macAddress, pattern)) 
            ? ValidationResult.Success 
            : new ValidationResult("Invalid MAC address format.");
    }

}