# Mobile control-response deadline

Demonstrated source gap: pending control requests retain only IDs/opcodes. A responsive peer can answer all keepalive Pongs while never answering authentication/selection/control requests, so keepalive cannot settle these operations. The UI's map timeout starts only after a map exists.

NEW bounded policy: each actual SendControl receives a 120000ms monotonic deadline, reusing the existing Business scene loading limit. Matching completion cancels that ID; reconnect, failure, logout/leave replacement and connection retirement clear deadlines. Pump checks expiry before accepting late queued replies; it closes only the current facade ownership and never resends a business mutation. A small internal helper lives in the existing source file to preserve manual Compile project compatibility.

Scope: first correlated control reply only. An acknowledged selection that never receives44 still needs a separate phase policy; this patch does not claim to handle that gap. No GS timing, ACK, save migration or packet changes.

Base is the 217 successor facade (two world-packet changes only), so publication must follow 217. Production changes are only in MobileBootstrapClient.cs. Test is a small actual TCP peer with a fake monotonic clock:119 real matched Pongs, missing vs completed auth reply, exact deadline and clear semantics. It does not wait120 wall-clock seconds. Debug build passed with zero warnings/errors; actual TCP proof passed 249 checks, process exit0. No Godot rebuild or full regression was run. Final code includes the unchanged 217 successor packet handling.
