# Roots baseline comparison and C# parity status

The source checkouts remain unmodified at the required tags:

| Rust baseline | Tag commit | Rust test attributes in `src/` | Current C# status |
|---|---|---:|---|
| 0.0.6 | `d086482984f5cf6704130aa181ba4efaf87dadb5` | 38 | Analytical and numerical surface with source-derived fixtures |
| 0.0.8 | `3caf9740f66aa213468136dea7a59d04a33cc0a7` | 38 | Analytical and numerical surface with source-derived fixtures |

## Version differences to preserve

The exported analytical function names and signatures are otherwise the same across these tags. Version 0.0.8 newly re-exports `SearchError` at the crate root. Its iterative callback bounds changed from `Fn` to `FnMut` in Brent, inverse quadratic, Newton-Raphson, regula falsi, and secant. Rust's closure-call bound has no direct C# equivalent: `Func<T,T>` permits captured mutable state. The quartic implementation also removes debug output and changes the no-real-roots classification to `discriminant > 0 && (pp > 0 || dd > 0)`. The C# 0.0.6 path preserves its classification but omits the upstream `dbg!` stderr trace. A sensitive repeated-root fixture was added in 0.0.8.

Do not merge the baseline identities just because their source trees are similar. VTracer consumes roots 0.0.8 through flo_curves 0.8.0; VisionCortex consumes roots 0.0.6 through flo_curves 0.3.1.

## Current C# implementation

`src/Roots/Analytical.cs` contains shared generic real-root primitives and a public `Roots<T>` sorted/unique collection; versioned public wrappers live under `Roots.V0_0_6` and `Roots.V0_0_8`. It currently provides the linear, quadratic, cubic (depressed, normalized, and general), biquadratic, and quartic (depressed and general) analytical solver families for `float`/`double` via .NET generic math. The signed cube root follows upstream `powf(1/3)`. Results are sorted and exact-unique.

General quartic solvers now use distinct 0.0.6 and 0.0.8 discriminant paths and pass pinned difficult, repeated-root, and single-precision fixtures, including a test that demonstrates their classification difference. Recent fixture audits added the remaining pinned quadratic edge cases, f32 zero/no-root analytical cases, signed cube-root observations, every pinned parabola interpolation ordering, low-degree Sturm shortcuts, and both-sign secant/regula-falsi iteration checks. The C# suite has 29 xUnit methods; several methods group multiple Rust fixtures, so method count is not directly comparable with the 38 Rust test attributes per tag. See the [pinned test-fixture mapping](ROOTS_RUST_TEST_COVERAGE.md) for the test-by-test audit.

The numerical API now includes the public low-level eigen matrix and transformation routines as well as `Convergency<T>`, `SimpleConvergency<T>`, `DebugConvergency<T>`, `Sample<T>`/`Interval<T>`, secant, Newton-Raphson, regula falsi, Brent, inverse quadratic interpolation, `Parabola<T>`, recursive Sturm isolation, and eigen decomposition. Representative iteration counts match the pinned cases (secant 12, Newton-Raphson 8, Brent 10). The JAMA-derived companion-matrix eigen solver is implemented and passes all three pinned eigen fixtures, including its known numerical limitations. The Sturm tests include the upstream quartic fixture that intentionally finds no roots. Both tag-exact Rust inline test harnesses were compiled with Rust 1.100.1 using `rustc --test --edition=2015 --target wasm32-wasip1` and executed with Node WASI; each passed all 38 tests. Native `cargo test` was attempted for v0.0.6 but cannot link host build scripts because this environment lacks MSVC `link.exe`. The direct test run bypasses Cargo and Criterion, which is used only by the benchmark target.

## QA discipline

Translate fixture intent from each pinned tag into baseline-labeled C# tests. Preserve exact root ordering and uniqueness, repeated-root count, failure results, and tolerances. Where an algorithm changes across tags, test both versions independently. The supplied source-snapshot counts (2,058/695/36 and 2,049/711/36) still require a method-consistent recount at the exact tags; the 38 Rust test attributes reported above are a static attribute count, not a test-run count.
