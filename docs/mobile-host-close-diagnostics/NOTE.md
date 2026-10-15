# Bounded Host connection diagnostics

Actual gap: Run swallowed read/transport/cancellation/invalid-data exceptions, Peer.Close carried no reason, and mobile admission/metric refusal only updated a shared in-memory last-failure string. This patch adds console diagnostics without a new wire packet or a new closure/dispatch policy.

Each peer reports at most one terminal line. The first fixed reason and phase are captured before scope retirement where available; writer/read-loop competition is atomically deduplicated. Service shutdown records ServiceStop before cancellation, separately from timeout, end-of-stream, protocol failure, expired scope, input rejection, rate limit, outbound capacity, expired ticket and internal failure. Admission failure may emit at most three lines per peer. Later generic cancellation cannot overwrite a specific earlier reason.

Output contains peer numeric ID, finite phase/reason and an allowlisted exception type only. No account name, password, account-session, auth/reconnect token, packet bytes, exception.Message or stack trace is logged. Console IOException/ObjectDisposedException does not interrupt cleanup. Normal send ordering, reply contents, identity checks and closure decisions are unchanged.

This is NEW host observability. It does not claim an original GS logging format, and fixed reason categories do not expose arbitrary internal exception details.

Validation: actual BusinessHost Debug and isolated diagnostic console both built with zero warnings/errors. Eight checks passed for first-reason retention, concurrent terminal deduplication, fixed phase/type output, sensitive exception-message exclusion, three-admission limit, normal/service-stop distinction and console failure handling. No new wire or Windows run is claimed. Four existing production preimages were read from official6ddcd8fc; the compilation tree uses the prior validated Host dependency closure, with those four files byte-matched before applying this patch.
