# Disconnect / shutdown failure cleanup

Regression-only change. No production policy or protocol changes.

The actual repeated Host, TCP connection and presentation-mode facade are tested
with a frozen TimeProvider. This holds unrelated canonical heartbeat admission
still while injecting cleanup failures; it does not change the source clock in
production.

1. Arm BeforeReplace with a throwing hook and disconnect a selected character.
   Normal repeated retirement does not save: zero calls, runtime retired, peer and
   selected-character reservation removed. This is not mislabeled as a save failure.
2. Select again and inject an actual BeforeReplace IOException at the Host's final
   shutdown checkpoint. Shutdown reports shutdown_snapshot_failed; durable bytes
   are unchanged, peers and reservations are empty, and the same save directory
   opens in a fresh Host. Login/select establishes exactly one live runtime.
3. Register a throwing callback on the selected peer's existing cancellation
   token, then cause real TCP EOF. Cleanup still removes runtime/reservation/socket.
   The same live Host accepts a fresh login/select. Final shutdown retains the
   original callback exception. A cold reopen also succeeds.

Every asynchronous cleanup condition and disposal has an eight-second bound.
This suite does not imply successful persistence when persistence failed, retry
an unpublished canonical snapshot, or add correction/ACK mechanisms.

Run tests/MobileDisconnectFaultCleanup/MobileDisconnectFaultCleanup.csproj in
Debug and Release, then its Jianxia2.BusinessHost.Tests.dll with source root,
maps_s.pak, and a fresh output directory. Do not publish generated saves or
ephemeral credentials. Retain source, command records, sanitized logs and hashes.
