# Frozen authority regression against hard-pinned OS backend

**68/68 PASS**, including 4 actual Linux FreshQuestStateStore filesystem scenarios; .NET8 build 0 warnings/0 errors. This is a new result, not a rewrite of the previous authority report. No engine, Windows native execution, real account/save or gameplay UI was used.

`receipt.json` records every source/project/policy hash before and after the run, build/test hashes and the 68 named outcomes. Final run sources were identical throughout, and the original authority source/manifest/reports remained byte-identical. A first run overlapped the parent's final two-line store cleanup: its tests passed but the run was rejected for source drift and retained privately under build-artifacts/concurrent-edit-run. Only the subsequent stable-source result is accepted here.

Current store source SHA256 `94510e68697354ccc5c083ce33a0a9d14f59487e4b2299fed27df4b2ddb95cc9` uses hard durabilityContract pins. Helper SHA256 `7255e9a38dc41bfe34218d4bbe036595016725ae36acd58ddc072b94ed61c26e`. Frozen model SHA256 `a935a8cc6b5386713e564b63a14476d4296dbe9a9d4916112cae3caf854956e2`; frozen authority SHA256 `d4edb696acade6b95dbef0ebbd1fe023cd5ba67421373599dee9395c07ff04cf`.

Reproduce: `DOTNET=/path/to/dotnet python3 run.py`. It acquires the common build lock and creates a new retained isolated fixture directory. It never invokes the old authority runner or modifies old authority QA reports. Temporary fixture save bytes, binaries, SDK home and transient delivery nonce material are excluded from publication/backup.

Windows remains **NOT_RUN**; the Windows backend contract is process-crash-only, not power-loss durability. The pure authority result does not grant an execution UI capability or prove actual dialogue rendering.
