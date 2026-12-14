# roots C# Porting Plan

Upstream: [vorot/roots](https://github.com/vorot/roots)

## Pinned Rust baselines

- 0.0.6 tag `v0.0.6`, commit `d086482984f5cf6704130aa181ba4efaf87dadb5`.
- 0.0.8 tag `v0.0.8`, commit `3caf9740f66aa213468136dea7a59d04a33cc0a7`.

## Responsibilities and modules

A generic real-root solver library. Its analytical modules solve linear, quadratic, biquadratic, cubic, and quartic polynomial equations. Its numerical modules provide Brent, inverse quadratic interpolation, Newton-Raphson, regula falsi, secant, eigenvalue, and Sturm-sequence approaches. Shared numerical abstractions include roots, samples, intervals, convergence policies, and search errors.

## Source scope and behavioral QA

The supplied source-code snapshot estimates are 2,058 production LOC / 695 test LOC / 36 tests for 0.0.6 and 2,049 production LOC / 711 test LOC / 36 tests for 0.0.8. Rechecking the pinned source trees found 38 `#[test]` attributes per baseline, all inline in `src/`; the definitions use a different counting method and should be reconciled before serving as port-completion metrics. See [baseline comparison](docs/ROOTS_BASELINE_COMPARISON.md).

Use both pinned Rust test suites as behavioral references. Translate tests into baseline-specific C# tests and retain the source-informed precision assertions, ordering, duplicate-root handling, and error conditions. The C# suite has 29 xUnit methods, and the test-function map covers all 38 inline Rust test functions found in each pinned tag. Both tag-exact Rust test harnesses also pass under a direct `rustc --test` WASI build; native `cargo test` remains unavailable because the machine has no MSVC linker. See [the coverage map](docs/ROOTS_RUST_TEST_COVERAGE.md).

## Dependency and duplicated-version considerations

The larger port graph uses both roots releases: roots 0.0.6 is required under flo_curves 0.3.1 / VisionCortex 0.9.3; roots 0.0.8 is required under flo_curves 0.8.0 / VTracer 1.0.0. For the first combined build, the stack currently needs both Roots baselines. The shared roadmap in ../vtracer-dotnet/PORTING_PLAN.md schedules later dependency convergence; simplify the .NET public surface where consumer needs and compatibility evidence allow it. Full historical parity is not a goal by itself. In 0.0.8, `SearchError` is root-re-exported, five iterative callbacks accept Rust `FnMut`, and quartic debug/classification behavior changed. C# uses `Func<T,T>` and shared `IFloatingPointIeee754<T>` generic math for float/double; these language/runtime mappings need explicit parity review.

## Licensing and attribution

Both pinned manifests and root license files identify BSD-2-Clause; the repository retains that license. The Brent module has a separate file header offering Apache-2.0 or MIT; the isolated C# adaptation follows the MIT option and carries `LICENSES/MIT-Brent.txt`. The eigen module credits a JAMA-derived implementation; NIST states JAMA was released to the public domain, and the C# file preserves the upstream credits. See `THIRD_PARTY_NOTICES.md`; these are source-evidence notes, not legal advice.

## C# structure and current implementation state

- `src/Roots/`: generic math and analytical solvers, with versioned namespaces.
- `tests/Roots.Tests/`: baseline-labeled behavioral fixtures.
- `docs/ROOTS_BASELINE_COMPARISON.md`: version changes and parity status.
- `docs/ROOTS_RUST_TEST_COVERAGE.md`: pinned Rust test-function to C# fixture mapping.
- `Roots.sln`: library and test projects targeting .NET 10.

All public analytical and numerical APIs, including the low-level eigen Matrix/Orthes/Hqr2 surface, are represented in the C# target. The 29-test C# suite maps the inline source fixtures, including numerical errors, iteration counts, both quartic classifications, Sturm, and eigen limitations. The two pinned Rust test harnesses each pass 38/38 tests. See the comparison and coverage documents for validation details.

Current runtime status: both Roots projects target `net10.0`; the Release suite passes 29/29 on SDK 10.0.401 / .NET 10.0.12 (2026-12-14).

## Milestones

1. **Baseline/API inventory:** complete; tags and commits pinned, module/API differences documented.
2. **Analytical parity:** both baseline quartic classification paths and the Rust-compatible signed `powf(1/3)` cubic path are implemented; broaden analytical fixtures and verify all edge cases against tags.
3. **Numerical contracts and methods:** all public method families are implemented in both namespaces. Broaden numerical fixtures and compare complete API behavior across both baseline wrappers.
4. **Full behavioral QA:** fixture mapping is complete and both tag-exact Rust test harnesses pass 38/38 under Rust 1.100.1 using `rustc --test --target wasm32-wasip1` and Node WASI. Native Cargo linking remains blocked by missing MSVC `link.exe`; compare any future C# behavior changes against these baseline fixtures.
5. **Release preparation:** review package metadata, docs, upstream attribution and downstream dual-version consumption.

## First-phase non-goals

No upstream edits, source copying into upstream, or complex-root support are in scope. API simplification and version convergence are allowed where they support the .NET dependency stack; record intentional compatibility changes and retain applicable source attribution. Review source provenance and notices before license changes. Release scope is driven by required downstream APIs and validated behavior; full upstream parity is not required by itself.

## NuGet packaging — 2026-12-14

`Roots.NET` is configured as `0.1.0-preview.1` for local-feed validation. Its package declares `BSD-2-Clause AND MIT` and includes the project README, root BSD license, the isolated Brent MIT license, and `THIRD_PARTY_NOTICES.md`. The `net10.0` package was created successfully; its Release suite passes 29/29. It has not been published.
