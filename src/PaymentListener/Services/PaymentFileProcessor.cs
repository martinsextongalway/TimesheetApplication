using System.Globalization;
using System.Text.Json;

namespace PaymentListener.Services;

public sealed class PaymentFileProcessor(InMemoryPaymentRepository repository)
{
    public async Task<PaymentFileProcessingResult> ProcessAsync(Stream stream, CancellationToken cancellationToken)
    {
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        if (document.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidDataException("The JSON root must be an array of payments.");
        }

        var acceptedCount = 0;
        var duplicateCount = 0;
        var rowErrors = new List<string>();
        var rowNumber = 0;

        foreach (var row in document.RootElement.EnumerateArray())
        {
            rowNumber++;
            if (!TryReadPayment(row, out var payment, out var error))
            {
                rowErrors.Add($"Row {rowNumber}: {error}");
                continue;
            }

            if (repository.TryAdd(payment.Ppsn, payment.SchemeCode, payment.Amount, payment.EntitlementDate))
            {
                acceptedCount++;
            }
            else
            {
                duplicateCount++;
            }
        }

        return new PaymentFileProcessingResult(acceptedCount, duplicateCount, rowErrors);
    }

    private static bool TryReadPayment(JsonElement row, out ParsedPayment payment, out string error)
    {
        payment = default;
        error = "The row must be a JSON object.";
        if (row.ValueKind != JsonValueKind.Object)
        {
            return false;
        }

        if (!TryGetProperty(row, "ppsn", out var ppsnElement) || ppsnElement.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(ppsnElement.GetString()))
        {
            error = "A non-empty string 'ppsn' is required.";
            return false;
        }

        if (!TryGetProperty(row, "schemeCode", out var schemeElement) || schemeElement.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(schemeElement.GetString()))
        {
            error = "A non-empty string 'schemeCode' is required.";
            return false;
        }

        if (!TryGetProperty(row, "amount", out var amountElement) ||
            amountElement.ValueKind != JsonValueKind.Number || !amountElement.TryGetDecimal(out var amount))
        {
            error = "A decimal number 'amount' is required.";
            return false;
        }

        if (!TryGetProperty(row, "entitlementDate", out var dateElement) || dateElement.ValueKind != JsonValueKind.String ||
            !DateOnly.TryParseExact(dateElement.GetString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var entitlementDate))
        {
            error = "A valid 'entitlementDate' in yyyy-MM-dd format is required.";
            return false;
        }

        payment = new ParsedPayment(ppsnElement.GetString()!, schemeElement.GetString()!, amount, entitlementDate);
        error = string.Empty;
        return true;
    }

    private static bool TryGetProperty(JsonElement element, string propertyName, out JsonElement value)
    {
        foreach (var property in element.EnumerateObject())
        {
            if (string.Equals(property.Name, propertyName, StringComparison.OrdinalIgnoreCase))
            {
                value = property.Value;
                return true;
            }
        }

        value = default;
        return false;
    }

    private readonly record struct ParsedPayment(string Ppsn, string SchemeCode, decimal Amount, DateOnly EntitlementDate);
}

public sealed record PaymentFileProcessingResult(
    int AcceptedCount,
    int DuplicateCount,
    IReadOnlyList<string> RowErrors);