using System.Text.RegularExpressions;

namespace AttendanceEngine.Common.Extensions;

public static partial class MacAddressExtension
{
    public static string NormalizeMacAddress(this string macAddress, string separator = ":")
    {
        if (string.IsNullOrWhiteSpace(macAddress))
            return string.Empty;

        var cleanMac = Regex.Replace(macAddress, "[^0-9A-Fa-f]", "").ToUpper();

        if (cleanMac.Length != 12)
            return macAddress;

        return Regex.Replace(cleanMac, ".{2}", "$0" + separator).TrimEnd(separator.ToCharArray());
    }
    
    public static bool IsValidMacAddress(this string macAddress)
    {
        if (string.IsNullOrWhiteSpace(macAddress))
            return false;

        return SeperatedMacRegex().IsMatch(macAddress) ||
               MacRegex().IsMatch(macAddress);
    }

    [GeneratedRegex(@"^([0-9A-Fa-f]{2}[:-]){5}([0-9A-Fa-f]{2})$")]
    private static partial Regex SeperatedMacRegex();
    [GeneratedRegex(@"^[0-9A-Fa-f]{12}$")]
    private static partial Regex MacRegex();
}