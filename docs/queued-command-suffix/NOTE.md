# Successful queued-command suffix

Static ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Disassembled only, never executed.

5ACA52 successful-slot tail starts after all six FIFO command DWORDs have been written at5ACC46/4F/59/63/6D/77. The source order is:

1.5ACC81 reads N138&200 through4B9EEE. Only a Player NPC reads1448 then clears bit80000 at5ACCA5.
2.5ACCB2 calls5CDF62. Its complete body merely reads global GOT1E8E4C8 +1C and writes NPC18D8 at5CDF78.
3.5ACCC1 calls4D4A8A, then writes NPC18E4 at5ACCCC.

4D4A8A's complete body at4D4A92..4D4A99 ignores the supplied frame-owner parameter and reads the SAME global+1C. Thus there are two distinct read operations over one physical source, not independent physical clocks. A single actual source-global-frame provider is valid, provided it is called twice in order. The included correction to player-transfer-stop/NOTE.md removes the prior implication that the two original providers require different clock storage. Immediate13 still has the opposite write order:18E4 before18D8. Neither path may cache one value for both original reads.

Recovered_QueuedCommandSuffix only implements the post-success suffix. It neither stores, clears nor rolls back FIFO commands. Flags138/1448 are actual current held reads. The authority adapter requires the exact just-inserted token, matching ledger entry/insertion mutation version, actual nonempty FIFO and current metric owner. It invalidates pending plans/reserves a root revision, then applies flag/stamp effects under the same gate. Reader failure preserves the FIFO, NEW ledger and already-executed suffix writes. Registry owns the explicit freeze policy, not rollback.

Production consumer must supply a true source-clock binding. The reviewed NEW Host binding ReadMobileSaveOwnerFrame reads actual KCoreServerShell.Frame; this represents global+1C for this controlled Host profile. It is neither client selection/speed epoch, wall-clock UTC nor an invented zero. Missing provider must be handled explicitly before admission; later read failures remain real post-enqueue failures. Paired Registry/QueueMetric integration and actual tests are required before publishing this leaf batch.

## Consumer binding and compatibility
The production Host factory and 47/49 input path require HasQueuedSourceSuffixProvider before admission; accepted results must report SourceSuffixExecuted=true. The actual Host core Frame is an explicit NEW mapping of the recovered source global frame, read independently twice. Old independent NEW Registry/ordinary-NPC compatibility may admit without a provider, but SourceSuffixExecuted=false explicitly means the source suffix was not executed. No zero clock or no-op callback substitutes for it. Both MetricV1 and MetricRepeatedV1 freeze on exceptions when the provider is bound. Post-store failure retains FIFO, ledger/token and preceding flag/stamp writes; the next input is rejected.
