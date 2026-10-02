# Local-development security and operation limits

The delivered server is intended for isolated development. It binds 127.0.0.1 by default; no public listener, firewall change or external original-game service was used in verification.

## Implemented and tested

- Bounded framing and decode checks, authentication/ownership checks, bounded queues and rate controls
- Passwords stored as salted PBKDF2-SHA256 hashes; session tickets not written to persistent saves
- Server-authoritative movement, combat, inventory, costs, quest/dungeon rewards and trade settlement
- Successful economic operation receipts persist to prevent duplicate retries after reconnect/restart
- Atomic file replacement and fail-closed corrupt-save handling; source tests cover rollback and restart state
- Other players' snapshots expose appearance/combat state rather than private bag, gold, XP, quests or skills

## Required before real-world hosting

- Transport is plain TCP, without TLS. Do not use real passwords or expose the listener to an untrusted network
- The non-loopback option is intentionally gated by `--allow-insecure-network`; its existence is not a hosting recommendation
- No internet-scale abuse/load, distributed state, multi-region failover or production operator access review was performed
- Use one server process per data directory. Keep `runtime/` out of source control. Back up saves before changing rules/schema
- Stop with Ctrl+C/SIGTERM for orderly persistence. An abrupt process/host failure can lose the last movement autosave interval
- Protect the host and save directory according to your deployment policy. Stored account hashes and gameplay state are private operational data
- Windows/macOS/mobile binaries and deployment scripts are not runtime-verified here

No reference ELF or third-party game binary was executed. No embedded source production credentials or endpoints are carried into the new configuration. License/provenance notices remain applicable to original assets; this project does not grant additional rights to them.
