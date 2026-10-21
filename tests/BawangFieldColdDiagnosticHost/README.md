# Independent Field cold-stop diagnostic

This QA-only fixture is a new real TCP run, not a reconstruction of the lost
pre-stop in-memory value from the earlier `field-v2` failure. It uses the same
five frozen private33 recovery-v3 binary pins. Production is unchanged.

The owner performs a genuine CharacterLeave while the observer is still selected.
Under the actual Host gate it captures the complete pre-stop state. It then waits
for DisposeAsync to finish, captures the complete stopped memory under the gate,
copies the actual durable save, and constructs a new Host before capturing its
complete memory under the gate. No clock is paused or replaced.

The complete stopped-memory == decoded durable == new-Host comparisons execute
before the original strict pre-stop == new-Host assertion. The original assertion
is deliberately retained. Failure is evidence, not permission to remove fields.
The four `*.private.json` files contain synthetic test-account state and are local
only. Never include them, raw saves, or authentication files in an evidence pack.

Run `inspect-projections.py FRESH_OUTPUT REPORT_DIRECTORY` only after the fixture
has fully exited. It recursively compares every field, including Gameplay, MP,
Gas, Qi, histories, RNG and lifecycle data. Its full value differences are local
`*.private.json`; `projection-diff-summary.json` includes complete equality flags,
top-level counts and paths but no account values. The script does not assert that
any difference is valid. Each observed change still needs source interpretation.

Build and execution require the catalog scheduler's explicit serial grant.
`run.sh` documents the required source/maps/Host/Networking/native/output/dotnet
parameters. Never reuse an existing output directory.
