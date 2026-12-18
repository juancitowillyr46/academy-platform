namespace AcademyPlatform.Modules.Billing.Domain;

internal static class MoneyColumn
{
    public const int Precision = 12;
    public const int Scale = 2;
    public const decimal LargestValue = 9_999_999_999.99m;
    public const decimal LargestWholeValue = 9_999_999_999m;
}
