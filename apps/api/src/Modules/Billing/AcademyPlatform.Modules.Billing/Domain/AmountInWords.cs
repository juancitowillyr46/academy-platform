namespace AcademyPlatform.Modules.Billing.Domain;

/// <summary>Whole pesos in upper case, as a Colombian receipt writes them: «CIEN MIL PESOS M/CTE».</summary>
public static class AmountInWords
{
    private const long Million = 1_000_000;

    private static readonly string[] UpToTwentyNine =
    [
        "", "UN", "DOS", "TRES", "CUATRO", "CINCO", "SEIS", "SIETE", "OCHO", "NUEVE", "DIEZ", "ONCE", "DOCE", "TRECE", "CATORCE", "QUINCE",
        "DIECISÉIS", "DIECISIETE", "DIECIOCHO", "DIECINUEVE", "VEINTE", "VEINTIÚN", "VEINTIDÓS", "VEINTITRÉS", "VEINTICUATRO", "VEINTICINCO",
        "VEINTISÉIS", "VEINTISIETE", "VEINTIOCHO", "VEINTINUEVE",
    ];

    private static readonly string[] Tens = ["", "", "", "TREINTA", "CUARENTA", "CINCUENTA", "SESENTA", "SETENTA", "OCHENTA", "NOVENTA"];

    private static readonly string[] Hundreds =
        ["", "CIENTO", "DOSCIENTOS", "TRESCIENTOS", "CUATROCIENTOS", "QUINIENTOS", "SEISCIENTOS", "SETECIENTOS", "OCHOCIENTOS", "NOVECIENTOS"];

    public static string Of(decimal amount)
    {
        long pesos = (long)decimal.Truncate(amount);
        string currency = pesos switch
        {
            1 => "PESO",
            >= Million when pesos % Million == 0 => "DE PESOS",
            _ => "PESOS",
        };
        return $"{Number(pesos)} {currency} M/CTE";
    }

    private static string Number(long value) => value == 0 ? "CERO" : Join(Millions(value / Million), BelowAMillion((int)(value % Million)));

    private static string Millions(long millions) => millions switch
    {
        0 => "",
        1 => "UN MILLÓN",
        _ => $"{BelowAMillion((int)millions)} MILLONES",
    };

    private static string BelowAMillion(int value) => Join(Thousands(value / 1000), BelowAThousand(value % 1000));

    private static string Thousands(int thousands) => thousands switch
    {
        0 => "",
        1 => "MIL",
        _ => $"{BelowAThousand(thousands)} MIL",
    };

    private static string BelowAThousand(int value) => value == 100 ? "CIEN" : Join(Hundreds[value / 100], BelowAHundred(value % 100));

    private static string BelowAHundred(int value) =>
        value < UpToTwentyNine.Length ? UpToTwentyNine[value] : string.Join(" Y ", NotEmpty(Tens[value / 10], UpToTwentyNine[value % 10]));

    private static string Join(params string[] words) => string.Join(' ', NotEmpty(words));

    private static IEnumerable<string> NotEmpty(params string[] words) => words.Where(w => w.Length > 0);
}
