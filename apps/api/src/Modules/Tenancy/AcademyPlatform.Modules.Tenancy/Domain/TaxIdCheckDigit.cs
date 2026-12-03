namespace AcademyPlatform.Modules.Tenancy.Domain;

/// <summary>Check digit (DV) of a Colombian NIT: DIAN modulo 11.</summary>
public static class TaxIdCheckDigit
{
    private static readonly int[] Weights = [3, 7, 13, 17, 19, 23, 29, 37, 41, 43];

    /// <param name="taxId">1 to 10 digits.</param>
    public static char Compute(string taxId)
    {
        ArgumentNullException.ThrowIfNull(taxId);
        int sum = 0;
        for (int i = 0; i < taxId.Length; i++)
        {
            sum += (taxId[taxId.Length - 1 - i] - '0') * Weights[i];
        }

        int remainder = sum % 11;
        return (char)('0' + (remainder < 2 ? remainder : 11 - remainder));
    }
}
