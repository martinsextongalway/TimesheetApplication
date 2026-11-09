using PaymentListener.Models;
using PaymentListener.Services;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls(builder.Configuration["Urls"] ?? "http://127.0.0.1:5080");
builder.Services.AddSingleton<InMemoryPaymentRepository>();
builder.Services.AddSingleton<PaymentFileProcessor>();
builder.Services.Configure<FileWatcherOptions>(builder.Configuration.GetSection("FileWatcher"));
builder.Services.AddHostedService<PaymentFileWatcher>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/api/payments", (
	string? ppsn,
	string? schemeCode,
	DateOnly? entitlementDate,
	InMemoryPaymentRepository repository) =>
{
	IEnumerable<PaymentRecord> payments = repository.GetAll();

	if (!string.IsNullOrWhiteSpace(ppsn))
	{
		payments = payments.Where(payment => string.Equals(payment.Ppsn, ppsn.Trim(), StringComparison.OrdinalIgnoreCase));
	}

	if (!string.IsNullOrWhiteSpace(schemeCode))
	{
		payments = payments.Where(payment => string.Equals(payment.SchemeCode, schemeCode.Trim(), StringComparison.OrdinalIgnoreCase));
	}

	if (entitlementDate is not null)
	{
		payments = payments.Where(payment => payment.EntitlementDate == entitlementDate.Value);
	}

	return Results.Ok(payments.OrderBy(payment => payment.ReceivedAtUtc));
});

app.Run();

public partial class Program { }
