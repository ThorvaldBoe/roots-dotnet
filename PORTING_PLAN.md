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

The pinned upstream manifests and license files identify BSD-2-Clause. The target contains the reviewed BSD-2-Clause license and a third-party notice inventory. This records source evidence and attribution handling; it is not a legal interpretation. Recheck notices if additional dependencies or copied algorithm material are introduced.

## C# structure and current implementation state

- `src/Roots/`: generic math and analytical solvers, with versioned namespaces.
- `tests/Roots.Tests/`: baseline-labeled behavioral fixtures.
- `docs/ROOTS_BASELINE_COMPARISON.md`: version changes and parity status.
- `Roots.sln`: library and test projects targeting .NET 8.

Analytical solver families have an initial implementation and representative fixtures. Shared convergence contracts, interval helpers, secant, Newton-Raphson, regula falsi, Brent, inverse quadratic, Sturm, parabola reconstruction, and debug iteration counts have starter parity coverage. General quartic behavior still needs baseline-specific classification parity; eigen and full Rust test translation remain outstanding. See the comparison document for details.

## Milestones

1. **Baseline/API inventory:** complete; tags and commits pinned, module/API differences documented.
2. **Analytical parity:** in progress; generic analytical solver surface exists; widen fixtures and reproduce both quartic algorithms/classifications.
3. **Numerical contracts and methods:** in progress; `SearchError`, convergence policies, sample/interval helpers, Newton-Raphson, regula falsi, secant, Brent, inverse quadratic, and Sturm are started. Complete eigen behavior in both namespaces and broaden numerical fixtures.
4. **Full behavioral QA:** translate and run both Rust baseline test suites; resolve or document every intentional difference.
5. **Release preparation:** review package metadata, docs, upstream attribution and downstream dual-version consumption.

## First-phase non-goals

No upstream edits, source copying into upstream, complex-root support, algorithm redesign, version collapse, or license change without reviewing actual source and attribution evidence. There is no claim of complete roots parity until all public APIs and baseline tests are addressed.
