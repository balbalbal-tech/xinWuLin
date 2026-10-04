# Verified recovery inputs

The durable source of the rebuilt server is `balbalbal-tech/xinWuLin/main`. Recover a fixed, verified commit before changing files. The original input repository is [balbalbal-tech/gs](https://github.com/balbalbal-tech/gs), pinned for this work to `5988037fa7f800370581c30c23d3b12a37655a9c`. The previously supplied cloud-drive share was corrected by its owner; it is not a recovery source.

## Original data fingerprints

The following bytes were recovered and independently checked on 2026-10-04. Original GS executables are analysis data only; restoration does not execute them.

| File | Bytes | SHA-256 | Original Git blob |
|---|---:|---|---|
| settings_s.pak | 3,532,496 | `3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0` | `a88deccfd26eadf9faa1763faf4c8dfa9e959aa5` |
| maps_s.pak | 27,162,910 | `97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585` | `ef81bca6a2989c585b2456036b11f3bec0ad2337` |
| SO2GameSvrD | 4,940,324 | `882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884` | Use the pinned repository and content hash |
| SO2GameSvrD.unpacked.elf | 26,589,960 | `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf` | Reproducibly decoded analysis input |

The accepted attachment for settings is the raw KAPK file. The accepted map attachment consists of two ZIP volumes, `maps_s.z01` (15,728,640 bytes; SHA-256 `4c13dcc4f66f95d9ad32f6b34fb00fc2970f8273d6dd3fc2b48aa1efd3ef1b86`) and `maps_s.zip` (8,440,797 bytes; SHA-256 `4edf98d45c29fdaa959edf9d826153c6edab2c05972ee4997cc196d606398bf4`). Their one extracted member is the exact maps_s.pak above. Check the ZIP directory, member path/type, advertised size and CRC before extraction. Keep originals separate from extracted files. Verified attachment copies remain a fallback when the repository transport cannot return large binary bytes.

Use the committed [static decoder](../gs-static-recovery/tools/static_unpack_sample.py) with its [matching manifest](../gs-static-recovery/provenance/static-unpack-original.json) to reproduce the analysis ELF, then check the complete SHA-256. Decoding bytes is distinct from loading or executing that ELF. Do not substitute worlddb or any export of it for missing GS data.

## Toolchain

The restored toolchain is Microsoft's Linux-x64 .NET SDK 8.0.425 with runtime8.0.31 and MSBuild17.11.48+02bf66295. The official release metadata is [8.0/releases.json](https://dotnetcli.blob.core.windows.net/dotnet/release-metadata/8.0/releases.json); the selected release is2026-09-08. The downloaded metadata snapshot had SHA-256 `21cc0b1f333822c9c86df690b9dad0191ee3bd4abebd05ad86a0bb353e38fc0b`.

[Official SDK archive](https://builds.dotnet.microsoft.com/dotnet/Sdk/8.0.425/dotnet-sdk-8.0.425-linux-x64.tar.gz):216,833,108 bytes. The verified official SHA-512 is:

```
934b8060a7190e5909ad1fd0785db542f487b3bbf6cdd14826b02095fdd0d0394298b1634085eff302928fccc33f7c1a7253e9b87df555fc36fce819bcd2e798
```

Install tools into a clearly named workspace tool directory, separate from every game project. Do not overwrite a possibly returning old mount. Validate the archive and safe extraction paths before invoking the SDK. Keep its CLI home and package cache in the workspace. The restoration did not create new authentication or change system security settings.

The network adapter tests additionally pin the existing Linux-x64 libc: SHA-256 `9792e3cbb541c8f44c7acf5f14f4022ea62998ecc787d326bed4d8b6547dfd92` on the checked Debian13 environment. A different host is an explicit compatibility check, not a reason to disable the pin or pretend that native tests passed.

## Recovery and acceptance

1. Read the remote main SHA and preserve it as the recovery baseline. Prefer a complete checkout/archive. If only individual files are available, retain a manifest of path, size, Git blob SHA-1 and SHA-256 for every retrieved file. A partial source tree is not a complete Git checkout.
2. Recover source and exact test dependencies into a new directory. Keep unvalidated candidates separate. Restore the original inputs using the fingerprints above, without modifying the original packages.
3. Validate the official toolchain, then build serially with the module's documented environment. Re-run the affected tests on the actual restored source. Prior environment results remain historical evidence only.
4. Publish each accepted feature as an ordinary append to main and read the remote ref back. When publishing from a partial tree, base the update on the complete current remote Git tree and verify every changed subtree; do not replace the repository with only the downloaded subset.
5. Read [startup readiness](STARTUP_READINESS.md) and the [current boundaries](CURRENT_BOUNDARIES.md) before claiming a runnable server. A clean build, parsed PAK or installed socket by itself is not complete GS initialization.

The official SDK archive, complete PAKs, original executable, build caches and credentials are not part of these source commits. Recoverable evidence and small reproducible tools are tracked alongside the implementation.
