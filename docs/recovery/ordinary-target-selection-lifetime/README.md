# Ordinary target selection continuation guards

The ordinary mouse-selection branch now rechecks its captured owner, connection, authentication, movement, actor, active snapshot and complete selection references after Prepare, minimap clearing, visual synchronization and feedback updates. A render token, the local clear token and both active-skill/hunting pending references prevent an old selection call from continuing after a synchronous replacement or newly submitted action.

The current branch updates its expected selection references alongside its own local changes, so an ordinary uninterrupted selection remains valid. The existing repeat-click basic attack branch, CanCast rules, requests, accepted-action handling and plain 0 cancellation are unchanged. This is not a general rewrite of visual or network lifecycle behavior.

## Verification

NPC and map performed bounded source reviews; NPC additionally checked the final pending-reference fix. The seven-source joint Client csc-only check started at 2026-11-15T11:55:15.208300+00:00 and completed in 70.326 seconds with exit 0. All 1860 pins were stable and its process group was empty. The graph also included separately packaged journal-return, rejected-NPC-approach and bandage-reason changes. Input manifest SHA256: `30fc14c944fba6d271ec1a3a79bcf14abe285e15bc90cf812e2c6c6b9d76dbf6`; DLL SHA256: `5b61638c34510c69f271e3a8d40d0586158167996dcd199d5c62f4d11a41f33a`. The DLL was not executed. No native input or rendering execution, Client, Host or Store run is claimed.
