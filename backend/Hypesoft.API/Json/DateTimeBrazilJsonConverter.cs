using System.Text.Json;
using System.Text.Json.Serialization;

namespace Hypesoft.API.Json;

/// <summary>
/// Converte DateTime UTC para o fuso horário do Brasil (America/Sao_Paulo, pt-BR) na serialização JSON.
/// Assim a API retorna datas no horário brasileiro em vez de UTC (+3h).
/// </summary>
public class DateTimeBrazilJsonConverter : JsonConverter<DateTime>
{
    private static readonly TimeZoneInfo BrazilTimeZone = GetBrazilTimeZone();

    private static TimeZoneInfo GetBrazilTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
        }
    }

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (string.IsNullOrEmpty(value))
            return default;

        if (DateTime.TryParse(value, null, System.Globalization.DateTimeStyles.RoundtripKind, out var dt))
        {
            if (dt.Kind == DateTimeKind.Unspecified)
                return DateTime.SpecifyKind(dt, DateTimeKind.Utc);
            if (dt.Kind == DateTimeKind.Local)
                return dt.ToUniversalTime();
            return dt;
        }

        return default;
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        if (value.Kind == DateTimeKind.Unspecified)
            value = DateTime.SpecifyKind(value, DateTimeKind.Utc);

        var utc = value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : value;
        var brazil = TimeZoneInfo.ConvertTimeFromUtc(utc, BrazilTimeZone);
        writer.WriteStringValue(brazil.ToString("yyyy-MM-ddTHH:mm:ss.fff", System.Globalization.CultureInfo.InvariantCulture));
    }
}
