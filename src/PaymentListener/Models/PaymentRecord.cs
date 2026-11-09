namespace PaymentListener.Models;

public sealed record PaymentRecord(
    Guid Id,
    string Ppsn,
    string SchemeCode,
    decimal Amount,
    DateOnly EntitlementDate,
    DateTimeOffset ReceivedAtUtc);