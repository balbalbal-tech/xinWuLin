# Ordinary storage transfer confirmation lifetime

## Scope
One UI source change guards explicit deposit/withdraw confirmation after its synchronous selection refresh. A new selection, cancellation, page, panel or owner retires the old confirmation. Normal same-state refresh remains eligible even though consuming its selection disables the confirm button.

No server, item eligibility, empty-cell evidence, receipt, persistence, retry, refund or reward behavior changes.

## Verification
Independent source review checked the normal same-state path and selection-then-cancel, page and panel retirement guards. Adjacent swap/witnessed-empty-move confirmation already checks gesture/epoch/page after refresh; bandage discard has no UI callback between clearing its selection and dispatch. Those branches were not changed.

Full joint Client type compilation passed on 2026-11-15 at 07:12:13.808007 UTC in 62.383 seconds (csc exit 0). The exact production source SHA-256 `a502925cdc0f6e8b6c2d5a6e83b2322f469c360931f99c35018f5d7ba3c1fa59` was included in the pinned inputs. Input manifest SHA-256: `6f9d0817a45927cb0d556877a92477355d0a6c559e5ee9edbeaa9f6c696a7608`. All input pins remained unchanged and the compiler process group was empty afterward. Output SHA-256: `f50cbcdfddbdcf952c358b5fe9b64b59fc14f4f246ba03113b28fc8a2324030b`; the DLL was not executed.

The joint graph also includes the independent practice-grant and other UI candidates; this package contains only the storage confirmation source and this note. Type compilation and source review do not establish native UI, network, Store or real-save behavior; those have not been executed for this change.
