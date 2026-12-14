# roots-dotnet

A C# port of [vorot/roots](https://github.com/vorot/roots), preserving the 0.0.6 and 0.0.8 baselines as separate namespaces.

The port preserves the public analytical and numerical solver surfaces from both pinned Rust baselines, including their distinct versioned behavior. The library targets .NET 10 and uses generic math for `float` and `double` where the Rust API is generic.

The test suite maps all 38 inline Rust test functions from each baseline to 29 C# xUnit tests, with additional coverage for the public eigen matrix and helper APIs. Both pinned Rust test harnesses also pass 38/38 tests. Run the .NET build and tests with:

```powershell
dotnet test Roots.sln --configuration Release
```

The current .NET suite passes all 29 tests. See [the porting plan](PORTING_PLAN.md), [baseline comparison](docs/ROOTS_BASELINE_COMPARISON.md), and [test coverage map](docs/ROOTS_RUST_TEST_COVERAGE.md) for API scope and validation details.
