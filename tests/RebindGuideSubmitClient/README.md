# Explicit v3 task client and durable submission receipt

The optional dedicated TLS task client now explicitly pins v3 and the fixed server commit `105eeca24d34448e187a254f8cc1bf63c4b52e94`. It is not a second reader alongside GameConnection. The prior TLS lobby/map/channel one-time handoffs remain required; no default route or UI is enabled.

Client operations cover original acceptance pages, page ACK from the received source text/hash, acceptance, Visit, selected original verifier contact and explicit Submit. Only a correlated `Submitted` response with a canonical durable receipt and advanced root revision confirms a submission. `SubmitReady` is contact readiness, not a reward. The client never computes total XP from 650, never sends rewards/pose/level, and never automatically retries a rejection or unknown result. Unknown outcomes close the channel for a future recovery workflow; that recovery UI is not implemented.

## Actual verification

- Actual current client + server service/route + Store/Core source compiled with 0 warnings/errors. One real TLS connection remains owned by the actual client from Ready through all task requests and exit. Real Directory selection/MapEntry, original1207 reward70, manual upgrades, authoritative timed navigation and original1267 source pages/landmark/verifier lead to actual650 submission. 112 checks passed in40.86s, including contact-not-paid, skipped/wrong/far contact rejection, exact durable receipt, duplicate rejection, EOF retirement and exact cold-open reward bytes/history. The fixture uses actual server operations for normal1207/movement preparation; those are not a new client movement/login implementation.
- Separately, the existing real wire TLS authentication/create/select/Join/channel/client suite was compiled and run against this same v3 source:305 checks in20.07s. It covers old profiles, credentials, same connection/one-use ownership, rootCAS, old protocol refusal, single reader, receipt-shape rejection and late reply retirement. It does not claim a single full-game UI run joining the two test preparations.
- Both used the unchanged shared lock and guard120s/1024MiB group/768MiB process; no guard trigger. Logs and exact commands are in evidence. No full Host/Client build, Godot/UI or complete game scenario was run.

Schema18 equipment stays disabled. Existing schemas/defaults and real saves are unchanged. This is a stacked development branch; no CI/main merge claim.

Run the project under the established guard, using HostAssemblyDirectory for the verified formal DLL dependencies. Program arguments: repository, new nonexistent fixture root, actual31-map asset directory. It does not reuse any player save.
