# Posty5.QRCode

Generate and manage QR codes for seven content types with the .NET SDK: free text, email, WiFi, phone call, SMS, URL and map location, styled by your QR code templates.

---

## 🌟 What is Posty5?

**Posty5** is a comprehensive suite of free online tools designed to enhance your digital marketing and social media presence. With over 4+ powerful tools and counting, Posty5 provides everything you need to:

- 🔗 **Shorten URLs** - Create memorable, trackable short links
- 📱 **Generate QR Codes** - Turn URLs, text, email, WiFi, phone, SMS and map locations into scannable codes
- 🌐 **Host HTML Pages** - Deploy static HTML pages with dynamic variables and form submission handling
- 📢 **Automate Social Media** - Schedule and manage social media posts across multiple platforms
- 📊 **Track Performance** - Monitor and analyze your digital marketing efforts

Posty5 empowers businesses, marketers, and developers to streamline their online workflows—all from a unified control panel.

**Learn more:** [https://posty5.com](https://posty5.com)

---

## 📦 About This Package

`Posty5.QRCode` is a **specialized tool package** for generating and managing QR codes on the Posty5 platform. It enables developers to build QR code solutions for marketing campaigns, contactless interactions, WiFi sharing, and more.

### Key Capabilities

- **📱 7 QR Code Types** - URL, Free Text, Email, WiFi, SMS, Phone Call, and Geolocation
- **🎨 Template Support** - Style every code with one of your QR code templates
- **📊 Visit Counts** - `NumberOfVisitors` and `LastVisitorDate` count visits to the code's Posty5 page (`QrCodeLandingPageURL`). A downloaded QR image encodes its content directly, so scanning it is **not** counted
- **📈 Visit Analytics** - `GetAnalyticsAsync`: visits, unique visitors, a series and breakdowns by channel (scan vs click), country, device, OS, browser, referrer and language, bots counted apart
- **🏷️ Tag & Reference Support** - Organize QR codes with custom tags and reference IDs
- **🎯 Landing Pages** - `IsEnableLandingPage` + `PageInfo` put your title and description on the code's Posty5 page
- **🔍 Filtering** - By name, status, tag, reference ID, template or source
- **📝 CRUD Operations** - Complete create, read, update, delete operations
- **📈 Cursor Pagination** - `PaginationParams { Cursor, PageSize }`

The text a QR image encodes is built by the API from the content you send (`qrCodeTarget`); this SDK does not build it. From the API's link-qr truth pass on, the server also escapes it, so an `&` in an email subject or a `;` in a WiFi password encodes correctly.

### Role in the Posty5 Ecosystem

- Short links from `Posty5.ShortLink` get their own QR code, styled by the same templates
- Create URL QR codes pointing to `Posty5.HtmlHosting` hosted pages

---

## ⬆️ Upgrading to 3.2.0

- New: `GetAnalyticsAsync(id, query?)` - visit analytics (totals, series, breakdowns) for one QR code.
- New: `GetStatisticsAsync(query?)` - account-wide counts over all your QR codes, with visit totals in the range and a UTC daily list.
- Needs `Posty5.Core` 3.2.0 (the shared `LinkAnalytics*` / `LinkStatistics*` models).
- `TemplateId` is now `required` on every create and update request. The API refuses an API-key call without one, so code that left it out never succeeded.
- `IsEnableMonetization` is `[Obsolete]` everywhere and is never sent (the API never accepted it and answered 400).
- The typed methods no longer send `options.text`; the API builds it from `qrCodeTarget`. Free text still sends it.
- New: `IsEnableLandingPage` on every request.

---

## 📥 Installation

Install via NuGet Package Manager:

```bash
dotnet add package Posty5.QRCode
```

Or via Package Manager Console:

```powershell
Install-Package Posty5.QRCode
```

---

## 🚀 Quick Start

Here's a minimal example to get you started:

```csharp
using Posty5.Core.Configuration;
using Posty5.Core.Http;
using Posty5.QRCode;
using Posty5.QRCode.Models;

// Initialize the HTTP client with your API key
var options = new Posty5Options
{
    ApiKey = "your-api-key" // Get from https://studio.posty5.com/account/settings?tab=APIKeys
};
var httpClient = new Posty5HttpClient(options);

// Create the QR Code client
var qrCodes = new QRCodeClient(httpClient);

// Create a URL QR code
var qrCode = await qrCodes.CreateURLAsync(new QRCodeCreateURLRequestModel
{
    Name = "Website QR Code",
    TemplateId = "your-template-id", // Required for API-key calls
    Url = new QRCodeUrlTargetModel
    {
        Url = "https://posty5.com"
    },
    Tag = "marketing", // Optional: For organization
    RefId = "CAMPAIGN-001" // Optional: External reference
});

Console.WriteLine($"QR Code Page: {qrCode.QrCodeLandingPageURL}");
Console.WriteLine($"QR Code Image: {qrCode.QrCodeDownloadURL}");
Console.WriteLine($"QR Code ID: {qrCode.Id}");

// List QR codes (cursor pagination)
var page = await qrCodes.ListAsync(
    null,
    new PaginationParams { PageSize = 20 }
);

foreach (var qr in page.Items)
{
    Console.WriteLine($"{qr.Name}: {qr.NumberOfVisitors} page visits");
}
// Next page: new PaginationParams { Cursor = page.Pagination.NextCursor, PageSize = 20 }
```

---

## 📚 API Reference & Examples

### Creating QR Codes

The SDK supports 7 different QR code types. Each type has its own creation method with type-specific parameters.

---

#### CreateURLAsync

Create a URL QR code that redirects users to a website when scanned.

**Parameters:**

- `data` (QRCodeCreateURLRequestModel): QR code data
  - `TemplateId` (string, **required**): QR code template ID. The API answers "Template Id Is Required" to an API-key call without one; your template IDs are on the dashboard's QR code templates page
  - `Url` (QRCodeUrlTargetModel, **required**):
    - `Url` (string): Target website URL (`http://` or `https://` from the API's link-qr truth pass on)
  - `Name` (string?): Human-readable name
  - `Tag` (string?): Custom tag
  - `RefId` (string?): External reference ID
  - `CustomLandingId` (string?): Custom slug for the code's page, 4-32 lowercase letters, digits or hyphens (Starter plan and above)
  - `IsEnableLandingPage` (bool?): Show `PageInfo` on the code's Posty5 page
  - `PageInfo` (`QRCodePageInfoModel?`): `Title` (required when `IsEnableLandingPage` is `true`) and `Description`

Every create and update method takes these common properties; the type-specific ones are listed below.

**Returns:** `Task<QRCodeModel>` - Created QR code details

**Example:**

```csharp
var qrCode = await qrCodes.CreateURLAsync(new QRCodeCreateURLRequestModel
{
    Name = "Company Website",
    TemplateId = "template-123",
    Url = new QRCodeUrlTargetModel { Url = "https://example.com" }
});

Console.WriteLine($"Scan this: {qrCode.QrCodeLandingPageURL}");
```

---

#### CreateFreeTextAsync

Create a free text QR code with any custom text content.

**Parameters:**

- `data` (QRCodeCreateFreeTextRequestModel): QR code data
  - `Name`, `TemplateId`...
  - `Text` (string, **required**): Custom text to encode

**Returns:** `Task<QRCodeModel>`

**Example:**

```csharp
var textQR = await qrCodes.CreateFreeTextAsync(new QRCodeCreateFreeTextRequestModel
{
    Name = "Product Serial #12345",
    TemplateId = "template-123",
    Text = "SN:12345-ABCDE-67890",
    Tag = "inventory"
});
```

---

#### CreateEmailAsync

Create an email QR code that opens the default email client.

**Parameters:**

- `data` (QRCodeCreateEmailRequestModel): QR code data
  - `Email` (QRCodeEmailTargetModel):
    - `Email` (string): Recipient email
    - `Subject` (string): Subject line
    - `Body` (string): Email body

**Returns:** `Task<QRCodeModel>`

**Example:**

```csharp
var supportQR = await qrCodes.CreateEmailAsync(new QRCodeCreateEmailRequestModel
{
    Name = "Contact Support",
    TemplateId = "template-123",
    Email = new QRCodeEmailTargetModel
    {
        Email = "support@example.com",
        Subject = "Support Request",
        Body = "I need help with..."
    }
});
```

---

#### CreateWifiAsync

Create a WiFi QR code for network connection.

**Parameters:**

- `data` (QRCodeCreateWifiRequestModel): QR code data
  - `Wifi` (QRCodeWifiTargetModel):
    - `Name` (string): SSID
    - `AuthenticationType` (string): 'WPA', 'WEP', or 'nopass'
    - `Password` (string): Network password

**Returns:** `Task<QRCodeModel>`

**Example:**

```csharp
var wifiQR = await qrCodes.CreateWifiAsync(new QRCodeCreateWifiRequestModel
{
    Name = "Office WiFi",
    TemplateId = "template-123",
    Wifi = new QRCodeWifiTargetModel
    {
        Name = "OfficeNetwork-5G",
        AuthenticationType = "WPA",
        Password = "SecurePassword123!"
    }
});
```

---

#### CreateCallAsync

Create a phone call QR code.

**Parameters:**

- `data` (QRCodeCreateCallRequestModel): QR code data
  - `Call` (QRCodeCallTargetModel):
    - `PhoneNumber` (string): Phone number to call

**Returns:** `Task<QRCodeModel>`

**Example:**

```csharp
var hotlineQR = await qrCodes.CreateCallAsync(new QRCodeCreateCallRequestModel
{
    Name = "Customer Service",
    TemplateId = "template-123",
    Call = new QRCodeCallTargetModel
    {
        PhoneNumber = "+1-800-123-4567"
    }
});
```

---

#### CreateSMSAsync

Create an SMS QR code.

**Parameters:**

- `data` (QRCodeCreateSMSRequestModel): QR code data
  - `Sms` (QRCodeSmsTargetModel):
    - `PhoneNumber` (string): Recipient number
    - `Message` (string): Message text

**Returns:** `Task<QRCodeModel>`

**Example:**

```csharp
var smsQR = await qrCodes.CreateSMSAsync(new QRCodeCreateSMSRequestModel
{
    Name = "Join Contest",
    TemplateId = "template-123",
    Sms = new QRCodeSmsTargetModel
    {
        PhoneNumber = "+1-555-CONTEST",
        Message = "ENTER 2026"
    }
});
```

---

#### CreateGeolocationAsync

Create a map location QR code.

**Parameters:**

- `data` (QRCodeCreateGeolocationRequestModel): QR code data
  - `Geolocation` (QRCodeGeolocationTargetModel):
    - `Latitude` (string/double): Latitude
    - `Longitude` (string/double): Longitude

**Returns:** `Task<QRCodeModel>`

**Example:**

```csharp
var mapQR = await qrCodes.CreateGeolocationAsync(new QRCodeCreateGeolocationRequestModel
{
    Name = "Office Location",
    TemplateId = "template-123",
    Geolocation = new QRCodeGeolocationTargetModel
    {
        Latitude = "40.7128",
        Longitude = "-74.0060"
    }
});
```

---

### vCard, Event, WhatsApp, Review and Social QR Codes (3.4.0)

`CreateVCardAsync`, `CreateEventAsync`, `CreateWhatsAppAsync`, `CreateReviewAsync`,
`CreateSocialAsync` and their `Update*Async(id, …)` twins send `qrCodeTarget`
only; the API builds the encoded content. Platforms and phone kinds are string
constants (`QRCodeSocialPlatforms`, `QRCodeReviewPlatforms`, `QRCodeVCardPhoneKinds`).

```csharp
await qrCodes.CreateVCardAsync(new QRCodeCreateVCardRequestModel
{
    Name = "My card", TemplateId = "template-123",
    VCard = new QRCodeVCardTargetModel
    {
        FirstName = "Ada", Organization = "Posty5",
        Phones = new() { new QRCodeVCardPhoneModel { Kind = QRCodeVCardPhoneKinds.Mobile, Number = "+201000000000" } },
        Emails = new() { "ada@example.com" }
    }
});

await qrCodes.CreateEventAsync(new QRCodeCreateEventRequestModel
{
    Name = "Launch", TemplateId = "template-123",
    Event = new QRCodeEventTargetModel
    {
        Title = "Launch party",
        StartsAt = new DateTimeOffset(2026, 11, 1, 18, 0, 0, TimeSpan.Zero), // sent as ISO 8601
        Timezone = "Africa/Cairo"
    }
});

await qrCodes.CreateWhatsAppAsync(new QRCodeCreateWhatsAppRequestModel
{
    Name = "Chat", TemplateId = "template-123",
    WhatsApp = new QRCodeWhatsAppTargetModel { PhoneNumber = "+201000000000", Message = "Hi" }
});

await qrCodes.CreateReviewAsync(new QRCodeCreateReviewRequestModel
{
    Name = "Review us", TemplateId = "template-123",
    Review = new QRCodeReviewTargetModel { Platform = QRCodeReviewPlatforms.Google, PlaceId = "ChIJ..." }
});

await qrCodes.CreateSocialAsync(new QRCodeCreateSocialRequestModel
{
    Name = "Follow us", TemplateId = "template-123",
    Social = new QRCodeSocialTargetModel
    {
        Profiles = new() { new QRCodeSocialProfileModel { Platform = QRCodeSocialPlatforms.Instagram, Handle = "posty5" } }
    }
});
```

---

### Static and Dynamic QR Codes (3.3.0)

Every request model takes `Mode` (`QRCodeMode.Static` or `QRCodeMode.Dynamic`).
A static code encodes its content in the image. A dynamic code encodes its
`QrCodeLandingPageURL`, which redirects to the target, so you can change where
it goes later without reprinting. Leave `Mode` unset to get the API default:
static on create, unchanged on update. Responses carry `Mode` and
`DynamicSince` (`null` for a static code).

Wi-Fi codes cannot be dynamic: `CreateWifiAsync` and `UpdateWifiAsync` throw
`ArgumentException` before any call when `Mode` is `Dynamic`.

```csharp
var qr = await qrCodes.CreateURLAsync(new QRCodeCreateURLRequestModel
{
    Name = "Menu",
    TemplateId = "template_123",
    Mode = QRCodeMode.Dynamic,
    Url = new QRCodeUrlTargetModel { Url = "https://example.com/menu" }
});

// Later: same printed image, new destination. Pass the version you hold.
qr = await qrCodes.UpdateURLAsync(qr.Id!, new QRCodeUpdateURLRequestModel
{
    Name = "Menu",
    TemplateId = "template_123",
    Url = new QRCodeUrlTargetModel { Url = "https://example.com/menu-autumn" }
}, qr.Version);
```

#### Scan rules (dynamic codes, Starter plan and above)

`Access` limits when and how often a dynamic code works: `ActiveFrom`,
`ExpiresAt` (UTC), `MaxVisits` (1 or more) and `FallbackUrl` (where gated scans
go). Leave `Access` null on an update to keep the stored rules; a sent object
replaces them as a whole. `ClearAccess = true` removes every rule. The API
answers 400 on a static code and 403 below Starter.

```csharp
await qrCodes.UpdateURLAsync(qr.Id!, new QRCodeUpdateURLRequestModel
{
    Name = "Menu",
    TemplateId = "template_123",
    Url = new QRCodeUrlTargetModel { Url = "https://example.com/menu" },
    Access = new QRCodeAccessModel
    {
        ExpiresAt = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
        FallbackUrl = "https://example.com/offer-ended"
    }
}, qr.Version);
```

#### Retargeting pixels (dynamic codes, Pro plan and above)

`Pixels` fires up to five ad-platform pixels, one per provider
(`QRCodePixelProviders`), when the code is scanned. The first time, set
`PixelsConsentAcknowledged = true`: you confirm a lawful basis for tracking your
visitors. Leave `Pixels` null on an update to keep the stored ones; an empty
list removes them. Pixels do not fire for visitors in the EU, the UK and
Switzerland, or for browsers that send Global Privacy Control.

```csharp
await qrCodes.CreateURLAsync(new QRCodeCreateURLRequestModel
{
    Name = "Menu",
    TemplateId = "template_123",
    Mode = QRCodeMode.Dynamic,
    Url = new QRCodeUrlTargetModel { Url = "https://example.com/menu" },
    Pixels = [new QRCodePixelModel { Provider = QRCodePixelProviders.Meta, Id = "1234567890" }],
    PixelsConsentAcknowledged = true
});
```

---

### Retrieving QR Codes

#### GetAsync

Retrieve complete details of a specific QR code by ID.

**Example:**

```csharp
var qrCode = await qrCodes.GetAsync("qr-code-id-123");
Console.WriteLine($"Page visits: {qrCode.NumberOfVisitors}");
```

---

#### ListAsync

Search and filter QR codes.

**Parameters:**

- `listParams` (QRCodeListParamsModel?, optional): Filter criteria
  - `Name`, `QrCodeId`, `TemplateId`, `Tag`, `RefId`, `CreatedFrom` (string?)
  - `Status` (`QRCodeStatusType?`): `New`, `Pending`, `Approved`, `Rejected`
  - `Mode` (`QRCodeMode?`): `Static`, `Dynamic`
  - `IsEnableMonetization` is obsolete and not sent
  - `FromDate` / `ToDate` (`DateTime?`): Created-at window, sent as `yyyy-MM-dd` (date part only). Applied only when both are set, in whole UTC days.
- `pagination` (PaginationParams?, optional): `Cursor` and `PageSize`

The `RefId` filter works from the API's link-qr truth pass on (an older API ignored it and returned every record). List items carry the SMS message, `IsEnableLandingPage` and `Status` from the same release.

**Example:**

```csharp
var marketingQRs = await qrCodes.ListAsync(new QRCodeListParamsModel
{
    Tag = "marketing",
    Status = QRCodeStatusType.Approved
});

foreach (var qr in marketingQRs.Items)
{
    Console.WriteLine($"{qr.Name} - {qr.QrCodeLandingPageURL}");
}
```

```csharp
// Created in a date window (both bounds; whole UTC days)
var lastWeekQRs = await qrCodes.ListAsync(new QRCodeListParamsModel
{
    FromDate = new DateTime(2026, 10, 1),
    ToDate = new DateTime(2026, 10, 7)
});
```

---

### Visit Analytics

#### GetStatisticsAsync

Account-wide counts over all your QR codes: `GET /api/qr-code/statistics`.

**Parameters:**

- `query` (`LinkStatisticsQuery?`): `Period` (`LinkStatisticsPeriod.Today`, `Last7Days`, `Last30Days`, `Month`, `Custom`; default last 30 days) or a custom `From` / `To` (sent as `yyyy-MM-dd`). Setting `From`/`To` with a non-custom `Period`, or `From` after `To`, throws `ArgumentException` before sending.

**Returns:** `Task<QRCodeStatisticsModel>` - `Range { From, To, Period }` and `Data`:

- `Totals`: `TotalQRCodes`, `TotalVisitors` (lifetime counter, includes visits from before analytics launched), `AvgVisitorsPerQRCode`, and from visit analytics `VisitsInRange`, `UniqueVisitorsInRange` (sum of daily uniques), `BotVisitsInRange`
- `Daily`: one row per **UTC day** - `Day` (`yyyy-MM-dd`), `CreatedCount` (QR codes created), `VisitorsSum` (visits by people, bots excluded)
- `TopQRCodes`: the ten QR codes with the most visits in the range, each with `VisitsInRange`

Visits are visits to the codes' Posty5 pages; a scan of a static code opens its content directly and is not counted.

**Example:**

```csharp
using Posty5.Core.Models;

var stats = await qrCodes.GetStatisticsAsync(new LinkStatisticsQuery { Period = LinkStatisticsPeriod.Last7Days });
Console.WriteLine($"{stats.Data.Totals.VisitsInRange} visits ({stats.Data.Totals.BotVisitsInRange} bots)");
foreach (var day in stats.Data.Daily)
    Console.WriteLine($"{day.Day}: {day.VisitorsSum} visits, {day.CreatedCount} created");
```

#### GetAnalyticsAsync

Visits, unique visitors, a series and breakdowns (country, device, OS, browser, referrer, channel, language) for one QR code: `GET /api/qr-code/{id}/analytics`. Needs an API with link + QR visit analytics.

**Parameters:**

- `id` (string): QR code ID
- `query` (`LinkAnalyticsQuery?`): Range, interval, time zone and breakdowns; `null` for the API defaults

**`LinkAnalyticsQuery`** (every property optional):

| Property | Sent as | API default |
| --- | --- | --- |
| `From`, `To` (`DateTime?`) | `from` / `to`, `yyyy-MM-dd` (date part only) | last 30 days, up to today |
| `Interval` (`LinkAnalyticsInterval.Day` / `Week` / `Month`) | `interval` | `day` |
| `Tz` (IANA name, e.g. `Africa/Cairo`) | `tz` | your account time zone, else UTC |
| `Breakdown` (`LinkAnalyticsBreakdown.Country`, `Device`, `Os`, `Browser`, `Referrer`, `Channel`, `Language`, `Variant`, `Rule`) | `breakdown`, comma list | every breakdown your plan allows |
| `AllBreakdowns` (`bool`) | `breakdown=all` (same answer as leaving `Breakdown` unset) - cannot be combined with `Breakdown` | `false` |
| `Limit` (`int?`, 1-50; outside that range throws `ArgumentOutOfRangeException` before sending) | `limit`: rows per breakdown; the overflow comes back as key `other`, a missing value as `unknown` | 10 |

**Returns:** `Task<LinkAnalyticsModel>` - `Totals { Visits, UniqueVisitors, BotVisits }`, `Series` (`{ Date, Visits, UniqueVisitors }` per bucket, `Date` as `yyyy-MM-dd`), `Breakdowns` (keyed by wire name: `"country"`, `"device"`, ...; rows `{ Key, Visits, UniqueVisitors }`) and `Meta { From, To, Interval, Timezone, Source, AnalyticsStartedAt, Locked, MaxHistoryDays }`. The models live in `Posty5.Core.Models`.

**Example:**

```csharp
using Posty5.Core.Models;

var analytics = await qrCodes.GetAnalyticsAsync("qr-code-id-123", new LinkAnalyticsQuery
{
    From = new DateTime(2026, 10, 1),
    To = new DateTime(2026, 10, 31),
    Interval = LinkAnalyticsInterval.Week,
    AllBreakdowns = true
});

Console.WriteLine($"{analytics.Totals.Visits} visits, {analytics.Totals.BotVisits} bot visits");
foreach (var point in analytics.Series)
    Console.WriteLine($"{point.Date}: {point.Visits}");
foreach (var row in analytics.Breakdowns.GetValueOrDefault("channel") ?? new())
    Console.WriteLine($"{row.Key}: {row.Visits}"); // click / scan
foreach (var locked in analytics.Meta.Locked)
    Console.WriteLine($"{locked.Breakdown} needs {locked.RequiredPlan}");
```

**What the numbers mean:**

- Bots and link-preview crawlers are excluded from every `Visits` and counted only in `Totals.BotVisits`.
- `UniqueVisitors` over more than one day is the **sum of daily uniques** (the visitor hash rotates daily, so one person on two days counts twice).
- Data starts on `Meta.AnalyticsStartedAt`, when Posty5 started recording visits; nothing earlier exists.
- Days are counted in `Tz` (default: your account time zone). When part of the range is older than raw-event retention, the answer uses UTC days and `Meta.Timezone` says `UTC`.
- Reading analytics costs no credits. Your plan decides which breakdowns and how much history you get: unless you name breakdowns you get every one your plan allows, and the others are listed in `Meta.Locked` with `RequiredPlan` as a plan key (e.g. `basic` = Starter). `Meta.MaxHistoryDays` is `30` on Free and `null` (unlimited) on Starter and up. Naming a locked breakdown in `Breakdown`, or a `From` older than your plan's history, throws `Posty5Exception` with `StatusCode == 403` and the API's message (`This feature is not available on your current plan.`) in `ResponseBody`; a QR code you may not read answers 403 `You Have Not Permission`.
- `Meta.Source` is `events`, `rollup` or `mixed`.
- A missing QR code answers **400**, not 404: `Posty5ValidationException` whose message contains `The QR Code Is Not Found`.
- A static QR code (text, Wi-Fi, ...) counts visits to its Posty5 page only; scanning a downloaded image that encodes its content directly never reaches Posty5 and is not counted. The `channel` breakdown tells scans from clicks.

---

### Updating QR Codes

Each type has a corresponding Update method.

- `UpdateURLAsync(id, request)`
- `UpdateFreeTextAsync(id, request)`
- `UpdateEmailAsync(id, request)`
- `UpdateWifiAsync(id, request)`
- `UpdateCallAsync(id, request)`
- `UpdateSMSAsync(id, request)`
- `UpdateGeolocationAsync(id, request)`
- `UpdateVCardAsync`, `UpdateEventAsync`, `UpdateWhatsAppAsync`, `UpdateReviewAsync`, `UpdateSocialAsync` (3.4.0)
- `UpdateAppStoreAsync`, `UpdateFileAsync(id, request, Stream? content = null, string? contentType = null)` (3.4.0, dynamic-only). Without a stream, the stored file is kept.

#### App store and file codes (3.4.0)

Both are dynamic-only (`Mode = QRCodeMode.Static` throws `ArgumentException`). `CreateFileAsync`
asks for a signed upload URL, PUTs the file (PDF, JPEG, PNG or WebP; see `QRCodeFileMimeTypes`),
retries the PUT once on a network error, then creates the code. If the 60-second URL expires first,
`QRCodeFileUploadExpiredException` is thrown: call again for a fresh URL. A non-seekable stream needs
`File.SizeBytes`. Social codes take 1 to 12 profiles (more than one requires a dynamic code).

```csharp
await using var pdf = File.OpenRead("menu.pdf");
var qr = await qrCodeClient.CreateFileAsync(
    new QRCodeCreateFileRequestModel { Name = "Menu", TemplateId = "template_id", File = new() { FileName = "menu.pdf" } },
    pdf, QRCodeFileMimeTypes.Pdf);

await qrCodeClient.CreateAppStoreAsync(new QRCodeCreateAppStoreRequestModel
{
    Name = "App", TemplateId = "template_id",
    AppStore = new() { AndroidUrl = "https://play.google.com/...", IosUrl = "https://apps.apple.com/...", FallbackUrl = "https://example.com/app" }
});
```

**Example (Update URL):**

```csharp
var current = await qrCodes.GetAsync("qr-code-id-123");
await qrCodes.UpdateURLAsync("qr-code-id-123", new QRCodeUpdateURLRequestModel
{
    Name = "Summer Sale - Extended",
    TemplateId = "template-123",
    Url = new QRCodeUrlTargetModel { Url = "https://example.com/extended" },
    Tag = "summer-sale"
}, current.Version);
```

---

### Deleting QR Codes

#### DeleteAsync

**Example:**

```csharp
var qrCode = await qrCodes.GetAsync("qr-code-id-123");
await qrCodes.DeleteAsync("qr-code-id-123", qrCode.Version);
```

---

### Templates — QRCodeTemplateClient (3.1.0+, designs 4.1.0)

The template ids every create method takes as `TemplateId`, and (4.1.0) your own
designs: create, update, render, the design catalogue and logo upload.

```csharp
var templates = new QRCodeTemplateClient(httpClient);

var mine = await templates.ListUserTemplatesAsync();              // your own
var shared = await templates.ListPublicTemplatesAsync("classic"); // Posty5's public ones (no API key needed)
var templateId = mine.Items.FirstOrDefault()?.Id ?? shared.Items.First().Id;
```

| Method | Route |
| --- | --- |
| `ListUserTemplatesAsync(term?, pagination?)` | `GET /api/qr-code-template/user-lookup` |
| `ListPublicTemplatesAsync(term?, schemeType?, pagination?)` | `GET /api/qr-code-template/public-lookup` |
| `CreateAsync(request)` | `POST /api/qr-code-template` |
| `UpdateAsync(id, request, version)` | `PUT /api/qr-code-template` (`_id` in the body, `If-Match`) |
| `GetAsync(id)` | `GET /api/qr-code-template/{id}` (yours, with its design) |
| `ListAsync(name?, pagination?)` | `GET /api/qr-code-template` (yours, with usage counts) |
| `DeleteAsync(id, version)` | `DELETE /api/qr-code-template/{id}` (refused while in use) |
| `RenderAsync(id, QrRenderOptions?)` | `GET /api/qr-code-template/{id}/render` -> `FileResponse` (yours or public) |
| `GetDesignCatalogueAsync()` | `GET /api/qr-code-template/design-catalogue` (no API key needed) |
| `GetLogoUploadUrlAsync(fileType, fileSize)` | `POST /api/qr-code-template/logo-upload-url` |
| `UploadLogoAsync(stream, fileType)` | the above, then the PUT; returns the logo URL |

The lists page by cursor (`PaginationParams`, `Pagination.NextCursor`).

### Designs, rendering and print export (4.1.0)

A design (`QRCodeOptionsModel`) keeps the classic fields and adds dot and eye
shapes, a solid or gradient `Fill`, a `Frame` with a call to action, a transparent
background and the logo source. Any of them makes the design v2; classic designs
render exactly as before. Shape, frame and preset values are strings (the known
ones are in `QrDotShapes`, `QrEyeFrameShapes`, `QrEyeBallShapes`, `QrFillTypes`,
`QrFrameIds`, `QrLogoSources`, `QrRenderFormats`, `QrPrintPresetIds`), so a value a
newer API adds reads back unchanged. Keys the model does not name are kept in
`AdditionalProperties` and sent back on update.

```csharp
await using var logo = File.OpenRead("logo.png");
var logoUrl = await templates.UploadLogoAsync(logo, QrLogoMimeTypes.Png); // paid plans

var created = await templates.CreateAsync(new QRCodeTemplateRequestModel
{
    Name = "Menu card",
    Options = new QRCodeOptionsModel
    {
        CorrectLevel = 2, // H (EasyQRCode numbering: L=1 M=0 Q=3 H=2)
        DotShape = QrDotShapes.Rounded,
        EyeFrameShape = QrEyeFrameShapes.Leaf,
        EyeBallShape = QrEyeBallShapes.Circle,
        Fill = new QrFillModel
        {
            Type = QrFillTypes.Linear,
            Rotation = 45,
            Stops = { new() { Offset = 0, Color = "#0059f7" }, new() { Offset = 1, Color = "#7a00f7" } }
        },
        Frame = new QrFrameModel { Id = QrFrameIds.BannerBottom, Text = "Scan for menu" },
        Logo = logoUrl,
        LogoSource = QrLogoSources.Upload
    }
});

// Will it scan? Warns only; nothing is blocked.
var report = await qrCodeClient.CheckScannabilityAsync(new QrScannabilityRequest
{
    TemplateId = created.Id,
    PresetId = QrPrintPresetIds.Sticker3cm
});
Console.WriteLine(report.Verdict); // good | warning | poor

// Render a QR code: PNG (every plan), SVG / PDF / print PNG (vector export)
var pdf = await qrCodeClient.RenderAsync("qr-id", new QrRenderOptions
{
    Format = QrRenderFormats.Pdf,
    PresetId = QrPrintPresetIds.Flyer5cm,
    Download = true
});
await File.WriteAllBytesAsync(pdf.FileName ?? "qr.pdf", pdf.Data);

var png300 = await qrCodeClient.RenderAsync("qr-id", new QrRenderOptions
{
    PresetId = QrPrintPresetIds.Sticker3cm,
    Dpi = 300
});

// A signed link (1 hour) for a browser, an email or a workflow step
var link = await qrCodeClient.GetExportUrlAsync("qr-id", new QrExportUrlOptions { Format = QrRenderFormats.Svg });
```

| Method | Route |
| --- | --- |
| `RenderAsync(id, QrRenderOptions?)` | `GET /api/qr-code/{id}/render` -> `FileResponse` (`Data`, `ContentType`, `FileName`) |
| `GetExportUrlAsync(id, QrExportUrlOptions?)` | `GET /api/qr-code/{id}/export-url` -> `{ Url, ExpiresAt }` |
| `CheckScannabilityAsync(request)` | `POST /api/qr-code/scannability-check`: exactly one of `QrCodeId`, `TemplateId`, `Options` + `Text` |

- Render options: `Format` (`png`/`svg`/`pdf`), `PresetId` (`sticker-3cm` 30 mm,
  `business-card` 25 mm, `flyer-5cm` 50 mm, `table-tent-8cm` 80 mm, `poster-15cm`
  150 mm, `custom` + `CustomMm` 20-500), `Dpi` (150/300/600, with a preset),
  `SizePx` (64-6000), `Download` (attachment name in `FileName`). A PDF defaults to
  `flyer-5cm`. The largest raster edge is 6000 px; the file is buffered in memory.
- SVG, PDF, a print preset, a DPI or a PNG over 2048 px need vector export on the
  account's plan; otherwise a `Posty5Exception` with `StatusCode` 403 carries the
  API's message (`This feature is not available on your current plan.`). Logo
  upload also needs a paid plan. Shapes, gradients and frames work on every plan.
  Rendering, export links, scannability and logo upload use no credits.
- A QR code renders only for the API key that created it (as `GetAsync`); a
  template renders when it is yours or public.

---

## 🔒 Error Handling

Methods throw exceptions from `Posty5.Core.Exceptions`.

```csharp
try
{
    await qrCodes.GetAsync("invalid-id");
}
catch (Posty5NotFoundException)
{
    Console.WriteLine("QR Code not found");
}
```

---

## 📖 Resources

- **Official Guides**: [https://guide.posty5.com](https://guide.posty5.com)
- **API Reference**: [https://docs.posty5.com](https://docs.posty5.com)
- **Source Code**: [https://github.com/Posty5/dotnet-sdk](https://github.com/Posty5/dotnet-sdk)

---

## 📦 Packages

This SDK ecosystem contains the following tool packages:

| Package                                                                 | Description                   | Version | NuGet                                                                       |
| ----------------------------------------------------------------------- | ----------------------------- | ------- | --------------------------------------------------------------------------- |
| [Posty5.Core](../Posty5.Core)                                           | Core HTTP client and models   | 1.0.0   | [📦 NuGet](https://www.nuget.org/packages/Posty5.Core)                      |
| [Posty5.ShortLink](../Posty5.ShortLink)                                 | URL shortener client          | 1.0.0   | [📦 NuGet](https://www.nuget.org/packages/Posty5.ShortLink)                 |
| [Posty5.QRCode](../Posty5.QRCode)                                       | QR code generator client      | 1.0.0   | [📦 NuGet](https://www.nuget.org/packages/Posty5.QRCode)                    |
| [Posty5.HtmlHosting](../Posty5.HtmlHosting)                             | HTML hosting client           | 1.0.0   | [📦 NuGet](https://www.nuget.org/packages/Posty5.HtmlHosting)               |
| [Posty5.HtmlHostingVariables](../Posty5.HtmlHostingVariables)           | Variable management           | 1.0.0   | [📦 NuGet](https://www.nuget.org/packages/Posty5.HtmlHostingVariables)      |
| [Posty5.HtmlHostingFormSubmission](../Posty5.HtmlHostingFormSubmission) | Form submission management    | 1.0.0   | [📦 NuGet](https://www.nuget.org/packages/Posty5.HtmlHostingFormSubmission) |
| [Posty5.SocialPublisherWorkspace](../Posty5.SocialPublisherWorkspace)   | Social workspace management   | 1.0.0   | [📦 NuGet](https://www.nuget.org/packages/Posty5.SocialPublisherWorkspace)  |
| [Posty5.SocialPublisherPost](../Posty5.SocialPublisherPost)             | Social publishing post client | 1.0.0   | [📦 NuGet](https://www.nuget.org/packages/Posty5.SocialPublisherPost)       |

---

## 📄 License

MIT License - see [LICENSE](../../LICENSE) file for details.

---

Made with ❤️ by the Posty5 team

## Bulk create, export and bulk jobs

Same methods as `ShortLinkClient` (`CreateManyAsync`, `ExportAsync`, bulk jobs).
Rows carry a type and that type's target:

```csharp
var result = await qrCodeClient.CreateManyAsync(new[]
{
    QRCodeBulkRow.ForUrl(new QRCodeUrlTargetModel { Url = "https://example.com" }),
    QRCodeBulkRow.ForWifi(new QRCodeWifiTargetModel { Name = "Cafe", AuthenticationType = "WPA", Password = "secret" }),
});

// A CSV job also builds a ZIP of images named by the fileName column
var job = await qrCodeClient.CreateBulkJobAsync(new CreateBulkJobRequest { Content = File.ReadAllText("qr.csv") });
job = await qrCodeClient.WaitForBulkJobAsync(job.Id);
var zip = await qrCodeClient.GetBulkJobResultUrlAsync(job.Id, BulkJobFile.Zip);
```

A static QR code encodes its content directly and produces no scan events.
