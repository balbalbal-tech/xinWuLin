# Lossless task expression syntax (configuration only)

The source reference index now exposes `SyntaxTree` and the zero-based `SourceColumn` for every expression. Together with `MainRow`, these identify the source table, task ID, physical source line, cell, and origin. Original raw cells, numeric token spellings, offsets, candidate rows and legacy `SyntaxStatus` are unchanged. Null is an absent source cell; empty is a present empty cell.

`GsTaskExpressionSyntax` records reference leaves, exact `&` / `|` operator leaves, explicit parentheses and nested groups. Sequences retain operator order without assigning precedence, truth semantics, short-circuit behavior or execution ordering. This is a configuration syntax tree, not an evaluator. It does not resolve ambiguous references or enable any task. In particular, parsing an OR expression does not permit OR execution.

All characters are retained by the token stream, including explicit unsupported-token leaves for spaces, signs, letters and unknown punctuation. Invalid reference domains, missing operands/operators and unmatched parentheses have diagnostics with source spans. Positive numeric IDs are parsed invariantly without changing their raw spelling. Repeated IDs are never deduplicated. Empty/absent cells are not synthesized into boolean constants.

Bounds: 8,192 characters, 4,096 lexical tokens, 64 nested groups. Budget failures have an explicit status and no usable root; the complete raw expression survives even when tokenization is stopped. Malformed or unknown syntax retains diagnostics and is never labeled structurally supported. The reader makes no claim that unsupported expressions can execute.

## Source-only validation

At xinWuLin base `7a1078e5fdb2a885f19682b75ee886b817460034`, using GS source `5988037fa7f800370581c30c23d3b12a37655a9c`:

- 1,272 main rows, 6,360 expression slots: 4,404 structured, 1,930 empty, 26 absent.
- 9,524 syntax tokens, including 2,526 operators and 34 explicit groups; zero diagnostics on the pinned source.
- All 38 legacy uninterpreted expressions now retain structure. The old status intentionally remains for compatibility and to avoid implying runtime support.
- Original 6,930 numeric lexical references and all 146,862 source cells remain unchanged; the 22 missing references and missing dialogues are not repaired or hidden.
- Four original GS tables independently matched pinned size, SHA256 and Git blob identity before comparison. GitHub text transport was reversed with CP936 encoding and accepted only after exact byte-pin checks.
- Isolated reader + index compilation: zero warnings/errors. This receipt does not claim a new full Host compilation. No functional/gameplay tests, listener, GS binary, desktop or runtime admission changes.

Reproduce the source syntax check (requires the already authenticated source resource):

    dotnet run --project tools/source-task-configuration/syntax-integrity/SyntaxIntegrity.csproj -- server-business/Online/StarterStory/Resources/source-task-configuration.v1.json.gz

The schema tool links the real production parser and index, and duplicates only the immutable source-row record to avoid constructing the Host. It checks source-cell identity, character coverage/spans, and equality with the legacy lexical references. It is not a functional task simulation or a hostile-input regression suite. Functional regression remains deferred under the configuration-first instruction.
