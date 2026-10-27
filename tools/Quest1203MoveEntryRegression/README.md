# Read-only frozen1203 movement/entry regression

No frozen production source/project/manifest was edited. Tested frozen client manifest4593a6a7bb3d017dd3d8d95ad0d2ae9e136ce350b88fa241c13042fd65cacb89 by compiling its existing pure state plus frozenUI model in this separate project.

18 pure sequence assertions PASS,14 exact source-wiring assertions PASS, build0warnings/0errors.

Sequence: genuine exported Host Read -> AcceptPrompt -> AcceptCommitted(Active) -> close/cancel -> ordinary movement raises worldRevision -> current-fence readonlyRead -> refreshedActive -> independent entry -> Open/Explore only -> freshserverPrompt -> anothermovementCancel -> oldcapabilitycannotConfirm.

The Accept chain is actual Host-exported output. The post-move stored View comes from the actual Host ExplorePrompt fixture; the Read envelope is deliberately constructed as a pure coordinator projection for the current request. This does not claim an actual socket Read capture or actual engine movement. Root engine validation remains necessary.

Mechanism: Main.Move first CloseNpc/Cancel, then queuedMove/commandRevision gate GuideInteractionAllowed. Cancel/Retire clear pending/currentcapability, NOT the readonly authenticated View. Coordinator hides entry and requestsrefresh. AcceptPosition clears completedcommandRevision and updates currentposition. Process TryRead sends Read with currentworldfence. Receive(State) calls RefreshEntry; Active enables entry again, without openingTaskForm. OpenExplore independently checks Active/currentfence and asks server for range validation. A live oldcapability is cancelled, never retained to keep the button visible.

Focusloss deliberately suppressesrefresh until focusreturns; disconnect/newmap invalidation requires newauthenticatedstate. These are different from ordinary same-map movement.
