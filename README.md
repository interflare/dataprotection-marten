# Marten Data Protection Persistence

[![NuGet version of Interflare.DataProtection.Marten](https://img.shields.io/nuget/v/Interflare.DataProtection.Marten?label=package)](https://www.nuget.org/packages/Interflare.DataProtection.Marten/)
[![Latest release version](https://enduringtech.dev/interflare/dataprotection-marten/badges/release.svg)](https://enduringtech.dev/interflare/dataprotection-marten/releases/latest)

[![Status of CI workflow](https://enduringtech.dev/interflare/dataprotection-marten/badges/workflows/ci.yml/badge.svg?label=ci)](https://enduringtech.dev/interflare/dataprotection-marten/actions?workflow=ci.yml)
[![Status of release workflow](https://enduringtech.dev/interflare/dataprotection-marten/badges/workflows/release.yml/badge.svg?label=release)](https://enduringtech.dev/interflare/dataprotection-marten/actions?workflow=release.yml)

ASP.NET Core Data Protection key persistence using [Marten](https://martendb.io/). Useful for projects already using Marten that want to store data protection keys in the same PostgreSQL database.

## Installation

```shell
dotnet add package Interflare.DataProtection.Marten
```

## Usage

Call `PersistKeysToMarten()` when configuring data protection. It merges with your existing Marten configuration.

```csharp
services.AddMarten(/* ... */);

services.AddDataProtection()
    .PersistKeysToMarten();
```

Keys are stored as `DataProtectionKey` documents in your Marten document store. The schema is created automatically when Marten runs its migrations.

## Requirements

- .NET 8, 9, or 10
- Marten 8.x

## License

MIT
