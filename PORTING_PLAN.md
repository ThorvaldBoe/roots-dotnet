# roots C# Porting Plan

Upstream: [vorot/roots](https://github.com/vorot/roots)

## Pinned Rust baselines

- 0.0.6 tag `v0.0.6`, commit `d086482984f5cf6704130aa181ba4efaf87dadb5`.
- 0.0.8 tag `v0.0.8`, commit `3caf9740f66aa213468136dea7a59d04a33cc0a7`.

## Responsibilities and modules

A generic real-root solver library. Its analytical modules solve linear, quadratic, biquadratic, cubic, and quartic polynomial equations. Its numerical modules provide Brent, inverse quadratic interpolation, Newton-Raphson, regula falsi, secant, eigenvalue, and Sturm-sequence approaches. Shared numerical abstractions include roots, samples, intervals, convergence policies, and search errors.

## Source scope and behavioral QA

The supplied source-code snapshot estimates are 2,058 production LOC / 695 test LOC / 36 tests for 0.0.6 and 2,049 production LOC / 711 test LOC / 36 tests for 0.0.8. Rechecking the pinned source trees found 38 `#[test]` attributes per baseline, all inline in `src/`; the definitions use a different counting method and should be reconciled before serving as port-completion metrics. See [baseline comparison](docs/ROOTS_BASELINE_COMPARISON.md).

Use both pinned Rust test suites as behavioral references. Translate tests into baseline-specific C# tests and retain the source-informed precision assertions, ordering, duplicate-root handling, and error conditions. The current parity suite has thirteen xUnit test methods and is not full parity coverage.

## Dependency and duplicated-version considerations

The larger port graph uses both roots releases: roots 0.0.6 is required under flo_curves 0.3.1 / VisionCortex 0.9.3; roots 0.0.8 is required under flo_curves 0.8.0 / VTracer 1.0.0. Keep both public surfaces available under `Roots.V0_0_6` and `Roots.V0_0_8`; do not collapse version identities without checking API and numeric behavior. In 0.0.8, `SearchError` is root-re-exported, five iterative callbacks accept Rust `FnMut`, and quartic debug/classification behavior changed. C# uses `Func<T,T>` and shared `IFloatingPointIeee754<T>` generic math for float/double; these language/runtime mappings need explicit parity review.

## Licensing and attribution

Both pinned manifests and root license files identify BSD-2-Clause; the repository retains that license. The Brent module has a separate file header offering Apache-2.0 or MIT; the isolated C# adaptation follows the MIT option and carries `LICENSES/MIT-Brent.txt`. The eigen module credits a JAMA-derived implementation; NIST states JAMA was released to the public domain, and the C# file preserves the upstream credits. See `THIRD_PARTY_NOTICES.md`; these are source-evidence notes, not legal advice.

## C# structure and current implementation state

- `src/Roots/`: generic math and analytical solvers, with versioned namespaces.
- `tests/Roots.Tests/`: baseline-labeled behavioral fixtures.
- `docs/ROOTS_BASELINE_COMPARISON.md`: version changes and parity status.
- `Roots.sln`: library and test projects targeting .NET 8.

Analytical solver families have an initial implementation and representative fixtures. Shared convergence contracts, interval helpers, secant, Newton-Raphson, regula falsi, Brent, inverse quadratic, Sturm, parabola reconstruction, and debug iteration counts have starter parity coverage. The main APIs and source-specific quartic classification are now implemented, but broader analytical fixtures and full Rust test translation remain outstanding. See the comparison document for details.

## Milestones

1. **Baseline/API inventory:** complete; tags and commits pinned, module/API differences documented.
2. **Analytical parity:** both baseline quartic classification paths and the Rust-compatible signed `powf(1/3)` cubic path are implemented; broaden analytical fixtures and verify all edge cases against tags.
3. **Numerical contracts and methods:** in progress; `SearchError`, convergence policies, sample/interval helpers, Newton-Raphson, regula falsi, secant, Brent, inverse quadratic, and Sturm are started. Broaden numerical fixtures and compare the complete API behaviors across both baseline wrappers.
4. **Full behavioral QA:** translate and run both Rust baseline test suites; resolve or document every intentional difference. The Rust suites could not be run in this environment because `cargo` is unavailable.
5. **Release preparation:** review package metadata, docs, upstream attribution and downstream dual-version consumption.

## First-phase non-goals

No upstream edits, source copying into upstream, complex-root support, algorithm redesign, version collapse, or license change without reviewing actual source and attribution evidence. There is no claim of complete roots parity until all public APIs and baseline tests are addressed.
