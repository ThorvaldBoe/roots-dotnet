# Roots.NET

A .NET port of [vorot/roots](https://github.com/vorot/roots), targeting .NET 10. The package preserves the 0.0.6 and 0.0.8 solver behavior in separate versioned namespaces.

## Package status

The candidate package is `Roots.NET 0.1.0-preview.1`. It has been built and validated from the coordinated local NuGet feed, but has not been published to nuget.org yet.

Planned package reference:

```xml
<PackageReference Include="Roots.NET" Version="0.1.0-preview.1" />
```

## Quick start

Solve `x² - 3x + 2 = 0` using the 0.0.8 API:

```csharp
var roots = Roots.V0_0_8.Analytical.FindRootsQuadratic(1.0, -3.0, 2.0);

foreach (var root in roots.Values)
{
    Console.WriteLine(root); // 1, then 2
}
```

Use `Roots.V0_0_6` when you need the earlier baseline's behavior. The API includes analytical and numerical root solvers, generic over `float` and `double` where the source API is generic.

## Build and validate from source

```powershell
dotnet test Roots.sln --configuration Release
```

The current Release suite passes 29 tests. See the [porting plan](https://github.com/ThorvaldBoe/roots-dotnet/blob/main/PORTING_PLAN.md), [baseline comparison](https://github.com/ThorvaldBoe/roots-dotnet/blob/main/docs/ROOTS_BASELINE_COMPARISON.md), [Rust test coverage map](https://github.com/ThorvaldBoe/roots-dotnet/blob/main/docs/ROOTS_RUST_TEST_COVERAGE.md), and [third-party notices](https://github.com/ThorvaldBoe/roots-dotnet/blob/main/THIRD_PARTY_NOTICES.md).

License metadata is `BSD-2-Clause AND MIT`; the separate MIT notice applies to the adapted Brent module. See [LICENSE](https://github.com/ThorvaldBoe/roots-dotnet/blob/main/LICENSE) and [third-party notices](https://github.com/ThorvaldBoe/roots-dotnet/blob/main/THIRD_PARTY_NOTICES.md).
