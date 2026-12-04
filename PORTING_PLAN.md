# roots C# Porting Plan

Upstream: [vorot/roots](https://github.com/vorot/roots)  
Required baselines:
- 0.0.6 tag v0.0.6, commit d086482984f5cf6704130aa181ba4efaf87dadb5.
- 0.0.8 tag v0.0.8, commit 3caf9740f66aa213468136dea7a59d04a33cc0a7.

## Responsibilities and modules
A numerical root-finding library for real roots of one-variable equations. The source separates analytical polynomial solvers from iterative numerical methods and shared floating-point and convergence abstractions. Major modules include analytical linear, quadratic, cubic, biquadratic, and quartic solvers; numerical Brent, Newton-Raphson, secant, regula falsi, inverse quadratic, eigen/Sturm methods; intervals, samples, and convergence policies.

## Initial source scope
Original supplied snapshots (counting method unspecified): 0.0.6 — 2,058 production LOC, 695 test LOC, 36 tests; 0.0.8 — 2,049 production LOC, 711 test LOC, 36 tests. Static rechecking found 38 test attributes in each baseline.

Rechecked Rust source inventory at each pinned tag using raw physical line counts:

| Baseline | `src/` Rust files / physical lines | `tests/` Rust files / physical lines | Static test attributes |
|---|---:|---:|---:|
| 0.0.6 | 22 / 4,075 | 0 / 0 | 38 (all under `src/`) |
| 0.0.8 | 22 / 4,083 | 0 / 0 | 38 (all under `src/`) |

Physical lines include blank lines, comments, documentation, and inline unit tests; they are a transparent file-line inventory, not normalized production/test SLOC. Test attributes were counted statically; the Rust suites were not run. Confirm why the supplied snapshots report 36 tests before using those counts for parity planning.

Use both Rust suites as behavioral QA. Port root ordering, repeated-root behavior, convergence/failure cases, interval handling, and precision assertions. Keep tolerances and baseline-specific test groups explicit. Passing Rust tests alone does not establish C# parity.

## Dependencies and duplicated versions
roots 0.0.6 is used by flo_curves 0.3.1 through VisionCortex 0.9.3; roots 0.0.8 is used by flo_curves 0.8.0, which VTracer 1.0.0 uses directly. Maintain both roots baselines separately until API and numerical behavior are compared; source-size similarity does not establish equivalence.

## Licensing and attribution
The target applies BSD-2-Clause, matching both pinned manifests and identical source license texts. THIRD_PARTY_NOTICES.md records the reviewed third-party notice inventory and provenance limits.

## Proposed C# structure
## Proposed C# structure
- src/Roots/: floating-point helpers, analytical solvers, numerical methods, convergence contracts.
- tests/Roots.Tests/: analytical, iterative, edge-case, and baseline-specific parity suites.
- docs/baselines/: version comparison, precision policy, and behavior decisions.
- Roots.sln: library and test projects.

## Milestones
1. Inventory methods and compare 0.0.6 with 0.0.8.
2. Define numeric types, root ordering, convergence results, and precision policy.
3. Port analytical solvers with baseline-specific tests.
4. Port iterative methods and convergence/failure handling.
5. Compare C# behavior to both Rust suites and document differences.

## First-phase non-goals
No C# implementation yet; no alternate-precision or complex-root support; no algorithm redesign; no collapsing versions; no additional license changes without source and attribution review; no upstream changes.
## QA approach

Use the matching Rust release tests as behavioral reference while porting. Translate test intent and fixtures into C# tests, preserve edge cases, and compare numeric or geometric outputs with explicit, source-informed tolerances. Keep C# tests separate from the Rust suite; passing Rust tests alone does not establish C# parity.


## License and notice files applied

Applied profile: BSD-2-Clause. The repository now contains LICENSE and THIRD_PARTY_NOTICES.md. The notice file records the pinned source evidence and third-party material that must be carried forward. No C# implementation has been added.
