# Third-party notices and source provenance

This independent C# port targets [vorot/roots](https://github.com/vorot/roots), pinned at 0.0.6 and 0.0.8. Both `Cargo.toml` manifests declare BSD-2-Clause, and both tag-level `LICENSE` files contain the same BSD-2-Clause text. The repository-level `LICENSE` preserves that notice and disclaimer.

## Brent module license-header discrepancy

At both required tags, `src/numerical/brent.rs` has a module header that says the file is licensed under Apache-2.0 or MIT and refers to `COPYRIGHT`, `LICENSE-APACHE`, and `LICENSE-MIT`. Those referenced files are absent from the pinned repository trees, while the package manifest and root license say BSD-2-Clause. The C# Brent implementation is an adaptation of this module. This repository records the discrepancy rather than making a legal conclusion; resolve the intended file-level terms with upstream or a qualified reviewer before treating licensing as cleared for release. Source: [v0.0.8 brent.rs](https://github.com/vorot/roots/blob/v0.0.8/src/numerical/brent.rs).

## Eigen/JAMA provenance

The pinned `src/numerical/eigen.rs` says it was transpiled from JAMA's `EigenvalueDecomposition.java`, credits Stepan Yakovenko for the Rust conversion, and says Mikhail Vorotilov added it to roots. NIST's [JAMA project page](https://math.nist.gov/javanumerics/jama/) states that JAMA was released to the public domain. The C# eigen port has not yet been implemented. Preserve the JAMA/public-domain statement and these source credits if adapting that implementation.

No separate third-party notice file exists in the pinned roots trees. Recheck source headers and provenance when porting each remaining module and when adding packages. This document records evidence, not legal advice.
