# Veryfi C# Client Library


[![Language](https://img.shields.io/badge/language-C%23-blue.svg?style=flat-square)](https://github.com/veryfi/veryfi-csharp/search?l=C%23&o=desc&s=&type=Code) 
[![License](https://img.shields.io/github/license/veryfi/veryfi-csharp.svg?label=License&maxAge=86400)](LICENSE) 
[![Requirements](https://img.shields.io/badge/Requirements-.NET%20Standard%202.0-blue.svg)](https://github.com/dotnet/standard/blob/master/docs/versions/netstandard2.0.md) 
[![Requirements](https://img.shields.io/badge/Requirements-.NET%20Framework%204.5-blue.svg)](https://github.com/microsoft/dotnet/tree/master/releases/net45) 
[![Build Status](https://github.com/veryfi/veryfi-csharp/workflows/.NET/badge.svg?branch=master)](https://github.com/veryfi/veryfi-csharp/actions/workflows/dotnet.yml)

**Veryfi** is a C# Client Library for communicating with the [Veryfi OCR API](https://veryfi.com/api/)

## Getting Started

### Obtaining Client ID and user keys
If you don't have an account with Veryfi, please go ahead and 
register here: [https://hub.veryfi.com/signup/api/](https://hub.veryfi.com/signup/api/)

### Documentation
[OpenAPI 3 Specification](https://app.swaggerhub.com/apis/Veryfi/verify-api/)

## Nuget

[![NuGet](https://img.shields.io/nuget/dt/Veryfi.svg?style=flat-square&label=Veryfi)](https://www.nuget.org/packages/Veryfi/)

```
Install-Package Veryfi
```

## Usage

```cs
using Veryfi;

using var client = new HttpClient();
var api = new VeryfiApi(null, "vrfk_yourClientScopedKey", "clientId", client, "clientSecret");

// Get Documents
var documentsResponse = await api.DocumentsAsync();

// Process Document URL.
var documentResponse = await api.Documents2Async(
    new DocumentPOSTJSONRequest
    {
        File_url = url
    });

// Process Document Base64
var documentResponse = await api.Documents2Async(
    new DocumentPOSTJSONRequest
    {
        File_name = file.FileName,
        File_data = Convert.ToBase64String(file.AsBytes())
    });
```

Run thinking on the line items with `Thinking` (`Light` or `Deep`; leave it `null` to turn it off). `Deep` takes longer than `Light`. It only takes effect if thinking mode is enabled for your account.

```cs
var documentResponse = await api.Documents2Async(
    new DocumentPOSTJSONRequest
    {
        File_url = url,
        Thinking = DocumentPOSTJSONRequestThinking.Light
    });
```

### Authentication

The client picks the `Authorization` header from the API key you pass. The `CLIENT-ID` header and,
when you pass a client secret, the `X-Veryfi-Request-Signature` request signature are sent with
both kinds of key.

#### Client-scoped keys (recommended)

Client-scoped keys start with `vrfk_`. They belong to your client, not to a user, so no username is
needed: pass `null`. They are sent as `Authorization: Bearer <key>`.

```cs
var api = new VeryfiApi(null, "vrfk_yourClientScopedKey", "clientId", client, "clientSecret");
```

Client-scoped keys work with the v8 API only. Use the v8 methods: `DocumentsAsync`,
`Documents2Async`–`Documents5Async` and the line-item methods without a `V7` suffix. The v7 methods
(`GetDocumentsAsync`, `ProcessDocumentAsync`, `GetDocumentAsync`, `UpdateDocumentAsync`,
`DeleteDocumentAsync` and the `...V7Async` line-item methods) throw `NotSupportedException` with a
client-scoped key, before any request is sent. To call them, use a standard key.

#### Standard keys (legacy)

Any key that does not start with `vrfk_` is a standard key. Standard keys need your username and are
sent as `Authorization: apikey <username>:<key>`. They keep working.

```cs
var api = new VeryfiApi("username", "apiKey", "clientId", client, "clientSecret");
```

## Live Example

C# .NET Fiddle - https://dotnetfiddle.net/voU3yG  
VB.NET .NET Fiddle - https://dotnetfiddle.net/4B8z6n  

## Developers
The code is generated using https://github.com/RicoSuter/NSwag  
NuGet packages are released and versioned automatically. 
Any commit with the `feat:`/`fix:`/`perf:` prefix will release a new version of the package 
(according to https://www.conventionalcommits.org/en/v1.0.0/).

## Need help?
If you run into any issue or need help installing or using the library, please contact support@veryfi.com.

If you found a bug in this library or would like new features added, then open an issue or pull requests against this repo!

To learn more about Veryfi visit https://www.veryfi.com/
