# Pluggy .NET SDK - Claude Code Knowledge Base

## Project Overview

This is the official Pluggy .NET SDK for the Pluggy financial data API. The SDK provides strongly-typed access to Pluggy's REST API for financial data aggregation, payments, and Open Finance in Brazil.

- **Target Framework**: .NET Standard 2.0
- **Package**: Pluggy.SDK (NuGet)
- **License**: MIT

## Project Structure

```
/Pluggy.SDK/           # Main SDK library
  ├── PluggyAPI.cs     # Main API client with all public methods
  ├── HTTP/            # HTTP communication layer (APIService.cs)
  ├── Model/           # Data models and enums
  ├── Errors/          # Exception classes
  ├── Helpers/         # Utility classes
  └── Utils/           # JSON converters (TolerantEnumConverter)
/Pluggy.Tests/         # Test project
/Pluggy.Client/        # Sample client application
```

## API Reference

- **OpenAPI Spec**: https://api.pluggy.ai/oas3.json
- **Documentation**: https://docs.pluggy.ai
- **Base URL**: https://api.pluggy.ai/

## SDK Sync Process

When syncing the SDK with the API, follow these steps:

### 1. Fetch Current API Specification
```
GET https://api.pluggy.ai/oas3.json
```

### 2. Compare Endpoints

Current SDK endpoints in `PluggyAPI.cs`:

| Resource | SDK Method | API Endpoint |
|----------|------------|--------------|
| Connectors | `FetchConnectors()`, `FetchConnector()` | GET /connectors |
| Connector Validation | `ValidateCredentials()` | POST /connectors/{id}/validate |
| Items | `CreateItem()`, `FetchItem()`, `UpdateItem()`, `DeleteItem()` | /items |
| Items (list, opt-in) | `FetchItemsCursor()`, `FetchAllItems()` | GET /v2/items (cursor; filters `clientUserId`, `connectorId`, `after`). **Opt-in, paid plans only**: disabled by default, enabled per team on request to Pluggy support; otherwise 403 `LIST_ITEMS_FEATURE_NOT_ENABLED`. Prefer storing the itemId at creation and `FetchItem(id)`. |
| Item MFA | `UpdateItemMFA()` | POST /items/{id}/mfa |
| Item Resources | `FetchItemResources()` | GET /items/{id}/resources |
| Item SCR (opt-in) | `FetchItemScr()` | GET /items/{id}/scr |
| Accounts | `FetchAccounts()`, `FetchAccount()` | /accounts |
| Transactions | `FetchTransactions()`, `FetchTransaction()` | /transactions |
| Investments | `FetchInvestments()`, `FetchInvestment()` | /investments |
| Investment Transactions | `FetchInvestmentTransactions()` | GET /investments/{id}/transactions |
| Exchange Operations | `FetchExchangeOperations()`, `FetchAllExchangeOperations()`, `FetchExchangeOperation()` | GET /exchange-operations (cursor; `itemId`, `after`), /exchange-operations/{id} |
| Identity | `FetchIdentity()`, `FetchIdentityByItemId()` | /identity |
| Categories | `FetchCategories()`, `FetchCategory()` | /categories |
| Category Rules | `FetchCategoryRules()`, `CreateCategoryRule()`, `DeleteCategoryRule()` | /categories/rules |
| Webhooks | Full CRUD (create/update/delete opt-in per team, else 403 with `ApiException.ApiError.CodeDescription` = `WEBHOOKS_API_FEATURE_NOT_ENABLED`; without it, GET masks `Webhook.Headers` values as `****`) | /webhooks |
| Webhook signature | `WebhookSignature.Verify()`, `WebhookSignature.Validate()` (`Pluggy.SDK.Webhooks`) | n/a (client-side check of `X-Pluggy-Signature`) |
| PIX por biometria | `CreatePaymentRequestPixBiometric()`, `FetchPixBiometricEnrollments()`, `FetchPixBiometricEnrollment()`, `FetchPixBiometricEnrollmentBalance()`, `RevokePixBiometricEnrollment()`, `CancelPixBiometricEnrollmentDataConsent()` | POST /payments/requests/pix-biometric, /pix-biometric/enrollments (+ /{id}, /balance, /revoke, /data-consent) |
| Connect Token | `CreateConnectToken()` | POST /connect_token |

### 3. Known API Endpoints (for gap analysis)

#### Core Data Endpoints
- GET /connectors, GET /connectors/{id}, POST /connectors/{id}/validate
- POST /items, GET /items/{id}, PATCH /items/{id}, DELETE /items/{id}
- GET /v2/items (cursor-paginated listing; opt-in, paid plans only, 403 LIST_ITEMS_FEATURE_NOT_ENABLED otherwise)
- POST /items/{id}/mfa, PATCH /items/{id}/disable-auto-sync, GET /items/{id}/resources, GET /items/{id}/scr
- GET /accounts, GET /accounts/{id}, GET /accounts/{id}/statements
- GET /transactions, GET /transactions/{id}, PATCH /transactions/{id}
- GET /investments, GET /investments/{id}, GET /investments/{id}/transactions
- GET /identity, GET /identity/{id}
- GET /consents, GET /consents/{id}
- GET /loans, GET /loans/{id}
- GET /exchange-operations (cursor-paginated), GET /exchange-operations/{id}
- GET /categories, GET /categories/{id}
- GET /categories/rules, POST /categories/rules, DELETE /categories/rules/{id}
- Full CRUD /webhooks (POST/PATCH/DELETE opt-in per team, 403 WEBHOOKS_API_FEATURE_NOT_ENABLED otherwise)
- POST /auth, POST /connect_token

#### Payment Initiation Endpoints
- /payments/recipients (CRUD + /pix-qr)
- /payments/requests (CRUD)
- /payments/intents (Create, Get)
- /payments/customers (CRUD)
- /payments/schedules
- POST /payments/requests/pix-biometric, /pix-biometric/enrollments (list, get, balance, revoke, data-consent)

#### Boleto Management (Beta)
- POST /boletos, GET /boletos/{id}, POST /boletos/{id}/cancel

### 4. Model Patterns

When creating new models, follow existing patterns:

```csharp
using System;
using Newtonsoft.Json;

namespace Pluggy.SDK.Model
{
    public class ModelName
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("propertyName")]
        public string PropertyName { get; set; }

        // Use nullable types for optional fields
        [JsonProperty("optionalField")]
        public DateTime? OptionalField { get; set; }
    }
}
```

### 5. Enum Patterns

```csharp
using Newtonsoft.Json;
using Pluggy.SDK.Utils;

namespace Pluggy.SDK.Model
{
    [JsonConverter(typeof(TolerantEnumConverter))]
    public enum EnumName
    {
        VALUE_ONE,
        VALUE_TWO
    }
}
```

For enums with custom serialization:
```csharp
using System.Runtime.Serialization;

[JsonConverter(typeof(TolerantEnumConverter))]
public enum ProductType
{
    [EnumMember(Value = "ACCOUNTS")]
    Accounts,

    [EnumMember(Value = "CREDIT_CARDS")]
    CreditCards
}
```

### 6. API Method Patterns

```csharp
// GET with path parameter
public async Task<Model> FetchModel(Guid id)
{
    return await httpService.GetAsync<Model>(URL_PATH + "/{id}", HTTP.Utils.GetSegment(id.ToString()));
}

// GET with query parameters
public async Task<PageResults<Model>> FetchModels(Guid itemId, ModelParameters pageParams = null)
{
    var queryStrings = pageParams != null ? pageParams.ToQueryStrings() : new Dictionary<string, string>();
    queryStrings.Add("itemId", itemId.ToString());
    return await httpService.GetAsync<PageResults<Model>>(URL_PATH, null, queryStrings);
}

// POST with body
public async Task<Model> CreateModel(ModelRequest request)
{
    return await httpService.PostAsync<Model>(URL_PATH, request.ToBody());
}

// PATCH with body and path parameter
public async Task<Model> UpdateModel(Guid id, ModelRequest request)
{
    return await httpService.PatchAsync<Model>(URL_PATH + "/{id}", request.ToBody(), null, HTTP.Utils.GetSegment(id.ToString()));
}

// DELETE
public async Task DeleteModel(Guid id)
{
    await httpService.DeleteAsync<dynamic>(URL_PATH + "/{id}", HTTP.Utils.GetSegment(id.ToString()), null);
}
```

## Current SDK Gap Summary (Last Updated: 2026-06-10, OAS v1.0.0)

The SDK covers the public API surface of the OAS.

### Beta
- **Boleto Management** (`/boletos/*`, `/boleto-connections/*`) is implemented but marked beta in code (BETA comments on the models and API methods). Shapes may change upstream.

## Build and Test

```bash
# Build
dotnet build

# Test
dotnet test

# Pack
dotnet pack -c Release
```

## CI and required checks

Pull requests to `master` run `Build & Test` (`.github/workflows/build.yml`) and `PR title` (`.github/workflows/pr-title.yml`, Conventional Commits). The `main` ruleset requires the `build (6.0.x)` status check to merge. The check is matched by name, and the name comes from the job plus the `dotnet-version` matrix value: changing either one renames the check and leaves every PR blocked until the ruleset is updated in the same change. Integration tests run only on the daily schedule, since they need secrets that PR runs never get.

## Version Management

Version is managed in `Pluggy.SDK/Pluggy.SDK.csproj` and follows semantic versioning.
Release workflow in `.github/workflows/` handles automated releases.
