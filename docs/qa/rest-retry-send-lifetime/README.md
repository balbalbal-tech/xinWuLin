# Explicit rest retry: captured send ownership

The explicit retry of an unresolved rest request now captures its pending object, transport/receive generation, and generic registration before refreshing the crafting UI. It sends the original request only if those identities and the current owner still match afterward. The shared send method, original nonce, eligibility, and retry rules are unchanged; this is an existing explicit retry, not a new read-only operation.

Independent source review passed. The joint candidate Client graph compiled successfully on 2026-11-15 at 14:11:55.482114 UTC in 64.558402 seconds: compiler exit 0, zero errors/warnings, 12 existing CS9258 informational diagnostics, empty stderr, all 1,867 inputs unchanged, and no remaining compiler processes. The graph also included independent dialogue-back and position-copy candidates; they are not included in this package.

Input SHA-256: `a0425f99714e5aa1f7c6def974257c0b6a52206a9aec09a53629cef7ab900cb5`. Output SHA-256: `293a398f0721ef1054abecdedd53b093b7d35af6a1b7eb03b4a957cf665fb6b4`. The output assembly was not executed. Native UI, disconnect/reentry, network, and real-store behavior have not been exercised.
