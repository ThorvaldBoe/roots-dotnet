# Pinned Roots test-fixture mapping

This map is derived from the inline `#[test]` functions in the exact `v0.0.6` and `v0.0.8` tags. Both tags contain the same 38 test-function names in `src/`; some test inputs or implementation outcomes differ by tag, particularly for quartics. C# methods group several Rust assertions, so counts are not one-to-one.

The C# fixture suite currently has 29 xUnit methods. “Mapped” means the Rust fixture intent and key asserted values/behaviors are represented in C# tests. Both tag-exact inline Rust test harnesses have also been compiled with Rust 1.100.1 using `rustc --test --edition=2015 --target wasm32-wasip1` and executed with Node WASI; each passed 38/38 tests. The source checkout is newer than the two pinned tags, so these mappings and temporary test builds use extracted `git archive <tag>` contents, not the moving checkout files.

## Analytical fixtures (17 per baseline)

| Pinned Rust test function | C# fixture mapping |
|---|---|
| `analytical/biquadratic::test_find_roots_biquadratic` | `AnalyticalParityTests.QuarticMethodsCoverBiquadraticAndDepressedCases` — zero, no-real-root, two-root, and four-root cases |
| `analytical/cubic::test_find_roots_cubic` | `AnalyticalParityTests.CubicMethodsReturnSortedDistinctRealRoots` — zero and three-root cases |
| `analytical/cubic::test_find_roots_cubic_small_discriminant` | `AnalyticalEdgeParityTests.LargeDiscriminantCubicFixturesMatchRustFloat64Results` |
| `analytical/cubic_depressed::test_find_roots_cubic_depressed` | `AnalyticalParityTests.CubicMethodsReturnSortedDistinctRealRoots` and `AnalyticalEdgeParityTests.QuadraticAndCubicDegenerateCasesMatchBothRustBaselines` |
| `analytical/cubic_normalized::test_find_roots_cubic_normalized` | `AnalyticalParityTests.CubicMethodsReturnSortedDistinctRealRoots` and `AnalyticalEdgeParityTests.QuadraticAndCubicDegenerateCasesMatchBothRustBaselines` |
| `analytical/cubic_normalized::test_find_roots_cubic_normalized_huge_discriminant` | `AnalyticalEdgeParityTests.LargeDiscriminantCubicFixturesMatchRustFloat64Results` |
| `analytical/linear::test_find_roots_linear` | `AnalyticalParityTests.LinearAndQuadraticMatchBothBaselines` — zero, no-root, and ordinary root |
| `analytical/quadratic::test_find_roots_quadratic` | `AnalyticalParityTests.LinearAndQuadraticMatchBothBaselines` — zero, no-real-root, and two-root cases |
| `analytical/quadratic::test_find_roots_quadratic_small_a2` | `AnalyticalEdgeParityTests.QuadraticSmallLeadingCoefficientsRetainStableRoots` and `QuadraticAndCubicDegenerateCasesMatchBothRustBaselines` |
| `analytical/quadratic::test_find_roots_quadratic_big_a1` | `AnalyticalEdgeParityTests.QuadraticSmallLeadingCoefficientsRetainStableRoots` |
| `analytical/quartic::test_find_roots_quartic` | `QuarticBaselineParityTests.QuarticMatchesPinnedOrdinaryAndMultipleRootFixtures` and `QuarticMatchesDifficultAndSinglePrecisionFixtures` |
| `analytical/quartic::test_find_roots_quartic_tim_luecke` | `QuarticBaselineParityTests.QuarticMatchesDifficultAndSinglePrecisionFixtures` |
| `analytical/quartic::test_find_roots_quartic_triple_root` | `QuarticBaselineParityTests.QuarticMatchesPinnedOrdinaryAndMultipleRootFixtures` and `QuarticMatchesDifficultAndSinglePrecisionFixtures` |
| `analytical/quartic::test_find_roots_quartic_quadruple_root` | `QuarticBaselineParityTests.QuarticMatchesPinnedOrdinaryAndMultipleRootFixtures` and `QuarticMatchesDifficultAndSinglePrecisionFixtures` |
| `analytical/quartic_depressed::test_find_roots_quartic_depressed` | `AnalyticalParityTests.QuarticMethodsCoverBiquadraticAndDepressedCases` and `AnalyticalEdgeParityTests.DepressedQuarticFourRootFixtureMatchesRust` |
| `analytical/roots::test_roots` | `AnalyticalParityTests.RootsCollectionStaysSortedUniqueAndTracksCountKind` |
| `float::test_float_cbrt` | Signed cube-root results are observed through `AnalyticalParityTests.CubicMethodsReturnSortedDistinctRealRoots` using depressed cubics with inputs `q=8` and `q=-8`; zero is also covered |

## Numerical fixtures (21 per baseline)

| Pinned Rust test function | C# fixture mapping |
|---|---|
| `numerical/brent::test_find_root_brent` | `BracketingParityTests.DebugConvergencyMatchesPinnedIterationCounts`, `RemainingIterationCountsMatchBothSignsAndRegulaFalsi`, and `BracketingMethodsRejectIntervalsWithoutSignChange` |
| `numerical/brent::test_find_root_brent_simple` | `BracketingParityTests.BrentAndInverseQuadraticFindBracketedRoots` and `BracketingMethodsRejectIntervalsWithoutSignChange` use `SimpleConvergency<T>` |
| `numerical/eigen::test_find_roots_eigen` | `EigenParityTests.EigenSolverMatchesPinnedCubicOrder` |
| `numerical/eigen::test_find_roots_eigen_huge_discriminant` | `EigenParityTests.EigenSolverRetainsKnownHugeDiscriminantBehavior` |
| `numerical/eigen::test_find_roots_eigen_tim_lueke` | `EigenParityTests.EigenSolverMatchesPinnedDifficultQuarticFixture` |
| `numerical/inverse_quadratic::test_find_root_inverse_quadratic` | `BracketingParityTests.BrentAndInverseQuadraticFindBracketedRoots`, `RemainingIterationCountsMatchBothSignsAndRegulaFalsi`, and `BracketingMethodsRejectIntervalsWithoutSignChange` |
| `numerical/inverse_quadratic::test_from_three_points` | `BracketingParityTests.ParabolaReconstructionMatchesQuadraticFixture` and `SharedNumericalContractsTests.SamplesIntervalsAndParabolasMatchPinnedUtilityFixtures` — all three point orderings |
| `numerical::sample_bracketed` | `SharedNumericalContractsTests.SamplesIntervalsAndParabolasMatchPinnedUtilityFixtures` — complete pair matrix |
| `numerical::root_interval_bracketed` | `SharedNumericalContractsTests.SamplesIntervalsAndParabolasMatchPinnedUtilityFixtures` — all seven source cases, including `float` |
| `numerical::root_interval_not_bracketed` | `SharedNumericalContractsTests.SamplesIntervalsAndParabolasMatchPinnedUtilityFixtures` — both source cases |
| `numerical::root_interval_middle` | `NumericalParityTests.IntervalUsesBracketedSecantOrBisectionMiddle` |
| `numerical/newton_raphson::test_find_root_newton_raphson` | `BracketingParityTests.DebugConvergencyMatchesPinnedIterationCounts` and `RemainingIterationCountsMatchBothSignsAndRegulaFalsi` |
| `numerical/polynom::test_find_roots_sturm` | `SturmParityTests.SturmPreservesPinnedQuarticFailureAndLowDegreeShortcuts` — pinned quadratic shortcut |
| `numerical/polynom::test_polynom_value` | `PolynomialHelperParityTests.PolynomialValueAndDerivativeMatchPinnedRustFixtures` |
| `numerical/polynom::test_polynom_value_and_derivative` | `PolynomialHelperParityTests.PolynomialValueAndDerivativeMatchPinnedRustFixtures` |
| `numerical/polynom::test_derivative_polynom_3` | `PolynomialHelperParityTests.NormalizedPolynomialDerivativeCoefficientsMatchPinnedFixtures` |
| `numerical/polynom::test_derivative_polynom_5` | `PolynomialHelperParityTests.NormalizedPolynomialDerivativeCoefficientsMatchPinnedFixtures` |
| `numerical/polynom::find_roots_sturm_7` | `SturmParityTests.SturmMatchesPinnedSeventhDegreeFixture` |
| `numerical/polynom::find_roots_sturm_tim_lueke` | `SturmParityTests.SturmPreservesPinnedQuarticFailureAndLowDegreeShortcuts` |
| `numerical/regula_falsi::test_find_root_regula_falsi` | `BracketingParityTests.RemainingIterationCountsMatchBothSignsAndRegulaFalsi` and `NumericalParityTests.IterativeMethodsPreserveFailureKinds` |
| `numerical/secant::test_find_root_secant` | `BracketingParityTests.RemainingIterationCountsMatchBothSignsAndRegulaFalsi` and `NumericalParityTests.IterativeMethodsPreserveFailureKinds` |

## Public module members beyond the root re-exports

The `numerical::eigen` module additionally exposes `Matrix`, `orthes`, and `hqr2`. These are now represented by public `Roots.Matrix` (constructor, mutable two-dimensional indexer, and Rust-style debug text) and `Numerical.Orthes` / `Numerical.Hqr2` methods in both `Roots.V0_0_6` and `Roots.V0_0_8`. `FloatType` maps to the .NET `IFloatingPointIeee754<T>` constraint. `EigenParityTests.PublicMatrixAndEigenHelpersMatchRustModuleSurface` smoke-tests these public members; the Rust baseline itself has no dedicated tests for the low-level matrix routines.
## Validation status

- `dotnet test Roots.sln --no-restore --verbosity quiet` passes all 29 C# test methods in the current target checkout.
- The exact inline Rust suites from both tags were compiled directly for WASI and run through Node: 38/38 passed for each tag. Native `cargo test --lib` was attempted for v0.0.6 but could not link host build scripts because MSVC `link.exe` is absent; the direct test harness bypasses Cargo and the benchmark-only Criterion dependency.
- The supplied source-code snapshot counts remain estimates; a consistent LOC/test recount is separate from this test-function mapping.
- Keep v0.0.6 and v0.0.8 behavior distinct. In particular, maintain separate quartic classification and stderr behavior, and retain the dependency version split used by VisionCortex and VTracer.
