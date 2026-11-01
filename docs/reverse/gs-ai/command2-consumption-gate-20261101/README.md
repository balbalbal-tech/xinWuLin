# Fixed command2 consumption gate and consumer prefix

New bounded compiled slice of original 5AE9EE..5AF3CC. The complete consumer,
queue operations, Escape9 Tick, Position and command producer are existing
unchanged recoveries; this is not a reimplementation claim for those modules.

## Domain / exact behavior

Canonical actor and captured queue slot, original command DWORD2 at every
executed read, actor+15C !=7, action !=7. Unsupported command/linked/action7
observations throw Required, never default success. Six original command reads
precede the kind/action test. Action2 reads command twice more and keeps queue;
actions8/9/10/11/14/15/16 keep queue. Action21 reads command3/14/2 then original
Pop and returns0. Other unsigned action values (including negative DWORD bits)
reach the final fresh command3 comparison, false for2, then return1.

The same backing first runs published registry3 Switch9 then the next Escape9
scheduler to enqueue command2. The unchanged consumer now calls this real gate.
Accept copies three interleaved QWORDs to current fields, performs original Pop,
copies raw fields, then throws at actual Dispatch5AE43E. The old complete consumer
is not changed; no dispatch/move/sender/skill operation is implemented as success.
Gate action21's legitimate Pop zeros the old command and exposes another head;
neither old slot nor new head is incorrectly required to remain2 after that Pop.
The consumer's first captured QWORD is separately admitted as command2 before
its first current-field write; later parameters remain fresh original reads.

Canonical identity admission is test glue, not original allocation/lifetime.
Fixtures and deliberate read/write callbacks are synthetic observation tests,
not claims of native concurrency, memory fault or exception equivalence. Every
actually reached managed write remains visible on a later Required/fault: no
rollback. The inherited Escape9 immutable strategy/table domain is unchanged.

## Exact source

`balbalbal-tech/xinWuLin@cd77ca5e2cc1cb2c520502906299dce55bb9e1b3`:
- phase2/payload/evidence/5ae9ee.asm Git blob bb0f115a085d5f02511f59e415a30c80a28fb54e.
- Original2526-byte span SHA f5aedcd0bf9146cb9912e76cbaac35165d5227f2355965888291bcfd32dec098.
- Unsigned switch at5AECE3/5AECED, original relative table1387790 in phase2-native-map.json; action21 Pop5AEDB8; final command comparison5AF2E1.
- Consumer5AF3CC has already been recovered fully in command-consumer-companion. Its required gate/dispatch interfaces are deliberately not a statement that either call always succeeds.

Task-level source/evidence manifests pin source bytes and historical published
assembly. No fresh ELF extraction or original GS/Lua/held execution occurred.
No ordinary NEW AI, registry domain, damage, client, skills or production files
change. Queue acceptance / gate acceptance / copy / pop are NOT movement.

## Validation

37 planned same-backing scenarios, including all fixed-domain keep/accept cases,
action21, unsupported states, empty queue, changed command at every original read,
new head command3/25 after Pop, interleaved copies and partial-write faults.
Tests/GateCheck.csproj (directory is lowercase `tests`) uses explicit offline
.NET8 Compile inputs. Run only an isolated snapshot under the runtime lock:
build90s/run30s, group6GiB/process4GiB. Results pending at source freeze.
