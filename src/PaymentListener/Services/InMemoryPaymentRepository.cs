using System.Collections.Concurrent;
using PaymentListener.Models;

namespace PaymentListener.Services;

public sealed class InMemoryPaymentRepository
{
    private readonly ConcurrentDictionary<PaymentKey, PaymentRecord> _payments = new();

    public bool TryAdd(string ppsn, string schemeCode, decimal amount, DateOnly entitlementDate)
    {
        var key = new PaymentKey(
            ppsn.Trim().ToUpperInvariant(),
            schemeCode.Trim().ToUpperInvariant(),
            entitlementDate);

        var payment = new PaymentRecord(
            Guid.NewGuid(),
            ppsn.Trim(),
            schemeCode.Trim(),
            amount,
            entitlementDate,
            DateTimeOffset.UtcNow);

        return _payments.TryAdd(key, payment);
    }

    public IReadOnlyList<PaymentRecord> GetAll() =>
        _payments.Values.OrderBy(payment => payment.ReceivedAtUtc).ToArray();

    private readonly record struct PaymentKey(string Ppsn, string SchemeCode, DateOnly EntitlementDate);
}