# Payment Listener

A .NET 8 application that watches a local folder for JSON payment batches, keeps accepted payments in memory, and exposes payment history over a loopback-only HTTP API.

## Requirements

- .NET 8 SDK

## Run

From the repository root:

```powershell
dotnet run --project src/PaymentListener
```

The application listens on `http://127.0.0.1:5080` by default. It creates `data/incoming`, `data/processed`, and `data/rejected` under the application content root. These paths can be changed in `src/PaymentListener/appsettings.json`.

Copy a `.json` file into `data/incoming`. The file must contain a JSON array, for example:

```json
[
  {
    "ppsn": "1234567T",
    "schemeCode": "SCHEME-A",
    "amount": 125.50,
    "entitlementDate": "2026-11-06"
  }
]
```

Rows are validated independently. Valid rows are retained even when other rows are invalid; validation failures are logged without including PPSNs. Malformed JSON or a non-array root is moved to `data/rejected`. Handled files, including partially valid batches, are moved to `data/processed`. Existing input files are scanned at startup, and files are read after their size and write time stabilize.

The duplicate key is PPSN + scheme code + entitlement date, compared case-insensitively for PPSN and scheme code. Amount is not part of the key, so a second payment with the same three key fields is skipped.

## API

- `GET http://127.0.0.1:5080/health`
- `GET http://127.0.0.1:5080/api/payments`
- Optional filters: `ppsn`, `schemeCode`, and `entitlementDate` (`yyyy-MM-dd`)

The API has no authentication and binds to loopback by default. Do not expose it to other machines without adding appropriate access controls. Payment history is held only in process memory and is lost when the application stops.

## Test

```powershell
dotnet test PaymentListener.sln
```