using System.Globalization;
using System.Xml.Linq;

namespace TrueRate.UpdateCurrenyBackgroundService.Tools;

public record CurrencyRate(
    DateOnly RateDate,
    string ValuteId,
    string CharCode,
    string NumCode,
    string Name,
    int Nominal,
    decimal ValueRub
);

public static class CurrencyParser
{
    public static List<CurrencyRate> Parse(string xml)
    {
        var doc = XDocument.Parse(xml);
        var root = doc.Root ?? throw new InvalidOperationException("Empty XML");

        var dateStr = (string?)root.Attribute("Date")
                      ?? throw new InvalidOperationException("No Date attribute");

        var date = DateOnly.ParseExact(dateStr, "dd.MM.yyyy", CultureInfo.InvariantCulture);

        decimal ParseDecimal(string s)
            => decimal.Parse(s.Replace(',', '.'), CultureInfo.InvariantCulture);

        var rates = root.Elements("Valute")
            .Select(v => new CurrencyRate(
                RateDate: date,
                ValuteId: root.Attribute("ID")?.Value ?? "",
                CharCode: v.Element("CharCode")?.Value ?? "",
                NumCode: v.Element("NumCode")?.Value ?? "",
                Name: v.Element("Name")?.Value ?? "",
                Nominal: int.Parse(v.Element("Nominal")?.Value ?? "1", CultureInfo.InvariantCulture),
                ValueRub: ParseDecimal(v.Element("Value")?.Value ?? "0")
            ))
            .Where(r => !string.IsNullOrWhiteSpace(r.CharCode))
            .ToList();

        return rates;
    }
}
