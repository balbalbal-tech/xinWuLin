# Motion-frame omission CPU analysis

Four labels passed, including one exact RejectedTransition enum result, not a thrown exception. There were zero expected exceptions. Both csc and pure CPU run exited 0, as did the independent outer verifier. Two exact source documents were bound by the actual PE/PDB. Shared MVID is recorded both as a static dependency identity and the value actually reported by the CPU observer.

## Meaning of the four checks

1. Active followed by matching Arrived is accepted, terminal and at the exact target.
2. Omitting the first Active causes the unseen command's Arrived to return RejectedTransition without adopting the command.
3. Omitting terminal after an accepted Active leaves RouteActive true after .6 seconds while HoldRun is false; it is not terminal/arrived.
4. A later Active then Cancelled at fixed revision 20 can establish and close a command. This is not a real Host new Move, which advances revision and sends State first. ObservePosition is not executed.

Host normally enqueues the final-step Active and Arrived before the same FIFO FlushMotion. Reject and State precede subsequent movement/flush. No actual travel interleaving or admission-gate transition between those frames was reproduced. Ignoring Ensure's return is not automatically a bug. The early-return patch was withdrawn and is NOT included; its successful compilation and separate stub-consumer test did not prove safe lifecycle restoration.

## Actual evidence and preserved failure

The original standalone attempt exited csc 1 before CPU execution: Program's local imports did not provide System/System.IO to the separate unchanged State source. The successor changes only those imports to global using, matching namespaces present in the actual Client-generated GlobalUsings. All four assertions and production State bytes remain unchanged. Original failure log is included, not upgraded to success.

Successful run: 6.333 seconds total, peak sampled single/group RSS 128507904/166211584 bytes, allocated output 3776512 bytes and external evidence 8192 bytes at outer verification. Direct children were reaped; three independent runtime scans were empty, original PID/start identities gone, and the singleton was independently reacquired/released. Actual receipt and raw-identity projections omit machine-specific invocation/environment fields and pin their original bytes; they are not original raw receipts. No binaries are published.

Scope is pure CPU State plus full Shared, ordinary DTO values, fixed revision 20. No Main/Ensure/ActorView/Host/Auth/Directory/Store/network/Godot or authoritative movement executes. The optional portable recipe has not been run and does not duplicate historical full supervision. The earlier pending skeleton is superseded, not counted as evidence.
