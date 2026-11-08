# Explicit v4 original1268 task client

Fixed server dependency: f2fb2a84e24d525550ac019594b001dc3d9a07f5. Previous client: fd10675d85b467e16c28a121ed7db3c1d1e9baec. Client version/mode are explicitly v4; old modes are not silently upgraded.

The dedicated single-reader TLS client gains five specific1268 operations. Its source-page validation now requires exactly four pages for1267 and two for1268, including text hashes. It retains source pages privately for ACK, clears them on new contact/cancel/accept, and keeps server nonce/request/root correlation. There is no arbitrary quest-ID, pose, level, reward or equipment input. SubmitReady is not a payout; only Submitted exposes a verified durable receipt. No rejected or unknown operation is automatically retried.

The actual client test keeps the same TLS connection from Ready through1267 and1268 completion. Original1207 and timed navigation/manual upgrades are real server-side fixture operations, not a newly implemented client movement or login path. It verifies1267 prerequisite refusal, original two pages, landmark7, verifier/explicit-contact checks, second650 payment, first receipt preservation, repeated payment refusal, EOF retirement and both durable receipts after cold open. The separate TLS prefix regression covers actual wire login/create/select/Join/channel and old-profile/retirement boundaries against the same source.

No default route, full GameConnection/Main/UI, equipment permission or old-save migration is enabled. Schema18 equipment remains disabled. All execution uses the existing shared runtime lock and unchanged120s/1024MiB group/768MiB process guard. Full Host/Client builds and full-scene tests were not run. This is a stacked branch, not a claim of main integration or CI completion.

Program arguments: repository, new nonexistent fixture root, actual31-map asset directory. Compile with the verified HostAssemblyDirectory dependency path under the established guard. Exact executed commands and results accompany this directory in evidence.

Verified:169 actual two-task client/Store/cold-open checks in46.38s;306 TLS prefix/profile/retirement checks in20.32s. Actual source component build had0 warnings/errors. Both guard runs exited0 without protection triggers.
