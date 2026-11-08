# Reached completed-cast successor tail

Implements 5bea98 from 5bedae to return, AFTER its completed-cast stop/reset, associated callbacks, cooldown handling and event3 script callback have actually returned. This component does not skip those prerequisites or provide an alternative entry into the full state machine. The previous skill pointer remains the selector receiver even if earlier callbacks change the NPC.

Selector19 must be signed positive; selector20 must be exactly0 or1. Only selector21==0 calls5ffc8a and writes12F4 then12F8. Current signed-byte138A is shifted and added (not ORed/masked) to the next skill; current unsigned1440/1441 bytes form1300. Then the required5b880c consumer runs. Only after its return is current18B0 reread and wrap-decremented. Rejected successor paths clear WORD1388 then BYTE138A. Exceptions do not fabricate completion or roll back preceding writes.

Tests are synthetic observed mutable owners and explicit consumer fixtures. They verify read/write order, signed level, high bytes, noncanonical next values, selector short circuits, consumer mutation and exception behavior. They do not claim target selection, action3 admission, skill effect execution, HP damage or Host integration. Frozen original entries remain unchanged. SOURCE_PINS reuses the fully verified original5bea98 body and records this reached boundary.

Validation: 12 checks, 3.26 seconds, exit0. Original120-second/1024MiB/768MiB guard unchanged and not triggered.
