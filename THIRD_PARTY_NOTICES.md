# Third-party notices and source provenance

This independent C# port targets [vorot/roots](https://github.com/vorot/roots), pinned at 0.0.6 and 0.0.8. Both `Cargo.toml` manifests declare BSD-2-Clause, and both tag-level root `LICENSE` files contain the same BSD-2-Clause text. The repository-level [LICENSE](LICENSE) retains that notice and disclaimer for the main port.

## Brent module license

At both required tags, `src/numerical/brent.rs` includes a file-level header offering Apache-2.0 or MIT and referring to `COPYRIGHT`, `LICENSE-APACHE`, and `LICENSE-MIT`; those referenced files are absent from the pinned repository trees. The crate manifest and root license separately say BSD-2-Clause. The isolated C# adaptation in [`src/Roots/Brent.cs`](src/Roots/Brent.cs) follows the MIT option expressly named in that module header, and [`LICENSES/MIT-Brent.txt`](LICENSES/MIT-Brent.txt) carries its copyright and MIT terms. This preserves the crate-level BSD notice and the module-level license evidence; it is not a legal conclusion. Source: [v0.0.8 brent.rs](https://github.com/vorot/roots/blob/v0.0.8/src/numerical/brent.rs).

## Eigen/JAMA provenance

The pinned `src/numerical/eigen.rs` says it was transpiled from JAMA's `EigenvalueDecomposition.java`, credits Stepan Yakovenko for the Rust conversion, and says Mikhail Vorotilov added it to roots. The C# adaptation is in [`src/Roots/Eigen.cs`](src/Roots/Eigen.cs). NIST's [JAMA project page](https://math.nist.gov/javanumerics/jama/) states JAMA was released to the public domain. Preserve the JAMA statement and these source credits with the port.

No separate third-party notice file exists in the pinned roots trees. Recheck source headers and provenance when porting remaining modules or adding packages. This document records source evidence, not legal advice.
