# Craft product inventory reply fence

The inventory reply branch now computes its existing equipment/product focus once, then rechecks the existing reply-owner fence before showing inventory. Equipment focus retains priority; no request, nonce, item rule or retry behavior changes.

The product locator writes an adventure notice through mounted UI text setters. This change guards that potential synchronous UI boundary; it is not a reproduced gameplay failure. The existing post-render fence is retained.

Validation: NPC reviewed the narrow source change. Joint Client type compilation passed on 2026-11-15 at 14:50:46.209871 UTC in 61.972114 seconds; compiler exit 0, 1,867 input pins unchanged, no remaining process group, empty stderr, 12 existing CS9258 informational diagnostics and no warnings/errors. The joint graph also included independent Escape and journal-contact changes, which are not included in this package. Input manifest SHA-256: b9a4b27cea72d899c43e5ec165e5b8305bbf86cb6ff9f4e9290531644292c06e. Output DLL SHA-256: e4193322d548133ca1433534ff15307a56c575d14eaf9c72a45c06925ca7c521; it was not executed. No application, native UI, network or Store execution, and no disconnection or save-failure injection.
