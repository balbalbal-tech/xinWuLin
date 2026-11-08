# Authoritative UI-state network prerequisite

See tests/RebindGuideStateNetwork/README.md. This slice provides actual source/task/receipt facts over the same fenced TLS stream; it does not enable a task panel or infer actions from a phase.

Validation uses unchanged120-second /1024MiB group /768MiB process guard, existing runtime lock, fresh test roots and verified formal DLL hashes. No full Host/Client compilation is claimed. The actual changed production service/protocol/route and Store/Core source are compiled. Generated TLS key material, fixtures and binaries remain outside the commit.

Result: 307 checks passed in 51.39 seconds, exit 0, no guard trigger; peak group/process RSS 576236 KiB. Actual changed source compilation reported zero warnings/errors. Fresh/contact/Active/Ready/Completed snapshots match actual source identities, phases and receipts without changing committed root bytes. Original contact acknowledgments remain usable after Inspect; all three payouts and cold receipts remain intact.
