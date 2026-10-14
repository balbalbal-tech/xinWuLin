# Repository-layout reproduction

Run from any directory; provide the repository root explicitly. The repository must contain the unchanged world-protocol prerequisite whose five file hashes appear in PUBLISH_MANIFEST.json.

Preflight only, without SDK execution:

```sh
python3 <repo>/docs/mobile-attribute-protocol-20261014/reproduce.py --repo-root <repo> --verify-only
```

Checked Debug and Release reproduction, in an authorized exclusive SDK session:

```sh
python3 <repo>/docs/mobile-attribute-protocol-20261014/reproduce.py --repo-root <repo> --sdk-root <dotnet-8.0.425> --out <new-directory-outside-repo>
```

The script hashes every published input and prerequisite, stages only the attribute/world/test projects into the fresh external output directory, performs standard serial offline restore/builds, runs both configurations and independently compares all6557 actual records. It audits0 packages across three assets files and rechecks unchanged repository inputs. It does not build Host or the broad Shared.csproj and never executes original GS. No download, cleanup of old output, reused result, bin/obj publication or repository source mutation occurs.

The SDK run must not overlap another SDK task. Source checks do not imply the build was executed. The output directory must not already exist; it must not contain or be inside the repository. See the generated REPRODUCTION_RESULT.json and per-step logs for the actual result.

Existing proof can be verified without SDK:

```sh
python3 <repo>/docs/mobile-attribute-protocol-20261014/tests/compare_actual.py <repo>/docs/mobile-attribute-protocol-20261014/artifacts/actual-release-final.jsonl
python3 <repo>/docs/mobile-attribute-protocol-20261014/tests/test_coverage_guards.py
python3 -O <repo>/docs/mobile-attribute-protocol-20261014/tests/test_coverage_guards.py
```

The source fixture generator is also layout-relative and independent of production code. Its frozen expected output is6557 cases,2737656 bytes,SHA256 `807f644f517d03d1afdfb69bc19bdd4c23ebbb71ad3cb9fde255330e0657355c`. It is not automatically run during reproduction, so expected data stays frozen.

The independent-review folder preserves its original inspection records and helper scripts as evidence. Its historical absolute paths are not the current reproduction entry point. The commands above are the supported current repository-layout workflow.
