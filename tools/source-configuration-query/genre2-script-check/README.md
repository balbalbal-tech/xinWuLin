# Genre2 script initial-write unified view checks

`item/genre2-script-initial-writes` is a thin adapter over
`SourceNativeItemGenre2ScriptInitialWriteConfiguration.Current`. It forwards exact
owned parsed/stored candidates and canonical candidates without flattening,
narrowing, selecting a hash winner, resolving a file, executing Lua or changing
item admission. Explicit outside-genre2 native declarations remain source
evidence even when `projectionAvailable` is false. The 353 repeated groups and
zero distinct collisions are explicitly limited to the pinned genre2 corpus.

The underlying 12-file producer packet is unchanged. Its native-copy, terminator,
byte-fold, initial-write and compatibility proof is documented in
`docs/item-configuration/native-genre2-script-initial-write/README.md`.

## Bounded checks

- Direct immutable API snapshot: 52 checks, 14 cases. Includes nonempty ASCII and
  GB18030 fields, maximum encoded length, native-only identity, repeated authored
  text, the three empty-script usable genre2 rows, explicit genre0/1 exclusions,
  canonical-only source evidence, scoped absence and nonrepresentable keys.
- The unchanged producer checker additionally passes all 125,503 checks against
  the captured integrated Host class (not a checker-local duplicate), retaining
  all prior item outputs and exact five-consumer parity.
- 274 query checks compare each candidate list and every nested field to those
  direct API outputs. Five previous item views retain exact Host-reader JSON;
  published task progress and NPC lifecycle outputs also retain exact parity.
  All non-item C# branches are additionally byte-identical after the surgical edit.
- Latest base is `c6574db89c5ce98b1b193607616c68d962c787ac`; the published map36
  reader pin remains `771d394dff1e632a6c8b3a561183673638a956efebdfc380410ed095c77ef0bc`.
  Client maps 36 and 22 retain exact old-wrapper outputs. GS map 36 remains
  independently scoped absence; client and server IDs are not joined.
- Actual five configured consumables preserve their existing selection and
  derived-output hashes. No profile, script rejection, effect or runtime policy
  is expanded.
- Four native-evidence documents are independently rederived byte-for-byte and
  checked against fixed SHA256 seals. Eight changed-byte/CRLF negatives are
  rejected (20 checks). This is a byte fixture, **not** a Git checkout simulation.

## Build identity and boundaries

The parent built the integrated producer in the real Host with zero warnings and
errors. Captured Host SHA256 is
`eb189d650ccfd07d63ec0723cee58105d13f677699a13d741dc90380d160b136`;
fresh PDB verification covers 680 documents with zero mismatches. The thin reader,
baseline reader and direct checker build against a copied stable actual Host,
without a full source copy. Reader/checker PDBs each have four matching documents.
No Host/server entry point, original binary, RNG, Lua or gameplay is run.

`direct-api.v1.json.gz`, `query-checks.json`, `native-evidence-byte-checks.json` and
`verification.json` record exact scope and hashes. The parent remains responsible
for final integration/publication checks.

The four exact-byte-consumed text paths requiring narrow checkout protection are:

```text
docs/item-configuration/native-genre2-script-initial-write/GENRE2_SCRIPT_INITIAL_WRITE_PINS.json
docs/item-configuration/native-genre2-script-initial-write/producer-disassembly.txt
docs/item-configuration/native-genre2-script-initial-write/constructor-disassembly.txt
docs/item-configuration/native-genre2-script-initial-write/helpers-disassembly.txt
```

This lane does not edit `.gitattributes`. Its published base blob remains
`8db370a209b9648e1fd4763f6719db45ec374c0c`; the integration owner applies only any
needed exact-path protection. No broad source/query patterns are proposed.

## Reproduce after integration

```bash
dotnet build tools/source-configuration-query/HostReader.csproj -c Release
dotnet build tools/source-configuration-query/genre2-script-check/Genre2Script.Check.csproj -c Release
dotnet tools/source-configuration-query/genre2-script-check/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll /tmp/genre2-direct.json
python3 tools/source-configuration-query/genre2-script-check/check_native_evidence.py \
  . /path/to/hash-pinned-data-only-ELF /tmp/genre2-native-byte-checks.json
```

Both projects support `-p:HostAssembly=/absolute/path/to/the/actual/Host.dll` for
thin builds. `check_queries.py` additionally takes the isolated packet directory
(with baseline/current reader outputs) and a source input root; `--map --map-root`
may point to the already verified published map36 input root. No new source
downloads or full-source duplication are required.
