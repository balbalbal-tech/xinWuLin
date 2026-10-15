# Kind-2 queued walk: actual skill-type lookup boundary

Static-only examination of SO2GameSvrD.unpacked.elf, SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Original executable was not run. No SDK or production changes in this study.

## Actual input and observation order

5ACCE2 kind-2 branch reaches 5AD2CB and first rejects actual N+15C == 3. At 5AD2E8 it reads WORD N+1388; 5AD2EF CWDE sign-extends it. Thus FFFF means -1, not 65535. The input is not the network command coordinate, token, action, client epoch, or a synthetic default. The actual recovered initialization plan contains 5A9BC1 WORD N+1388 = 0; N+15C also has reset producer 5A99F9 DWORD = 0. Read current held bytes on each admission; do not cache their initial values.

5AD2FC invokes 5D7250 using g_SkillManager. It always invokes 5D7476. The latter calls find on manager+108 and compares end; absent returns -1, present returns the entry's int index. 5D7250 returns -1 for negative index; otherwise reads actual array pointer manager+C8 and DWORD record[index*0x4C]+24. Neither function short-circuits input 0 or null manager.

## Real map producer

Constructor 6BDF88 calls 4F3EBE at 6BDFD2 for manager+108. Reload 6BED0E calls 6BE614; its 6BEAC3/6BEACC clear manager+108 via 4F3A26 before loading.

6BED40 opens literal `\\settings\\skill\\skills.txt` (rodata13C1CE0); failure returns false, not a successful empty catalog. Loader also requires two other resource objects before processing skill rows. At 6BEF9D column `ID` (rodata13C1DD8) is parsed to local94, default -1. At 6BEFE7 column `Type` (13C1DDB) is parsed to local98, default -2. Type is signed remainder modulo100. 6BF01F..6BF034 reject ID<=0 or ID>65535. 6BF036..6BF04A reject reduced Type outside [-1,50]. Rejected rows skip insertion. Valid rows eventually increment accepted record count and 6BFA02..6BFA28 execute map[ID]=index.

Consequently this constructor/reload/insertion producer set cannot create key0, independently of the actual valid resource row values. This supports a narrowly scoped ID-zero absence invariant, not an invented successful lookup on a null/empty manager. Positive keys require actual catalog data; signed-negative input must not be treated as unsigned skill IDs.

Type is not simply the raw Type column: Type%100==-1 is rewritten to0 at6BF3A8 and also influences other initialization. A future general type projection must reproduce that normalization and duplicate-key last-assignment behavior, not parse a column and assume exact semantics.

## Audit strength and limitation

manager-constructor.asm, manager-load.asm and manager-full.asm cover the concrete producer methods. A streaming whole-.text scan collected address-forming +108 sites with surrounding instructions in all-map108-sites.asm. Among those sites the only nearby call to int/int map operator[]4F3770 is6BFA16 (map108-write-candidates.asm). The manager implementation range6BE000..6CA000 contains no second direct +108 mutation except clear/destruction.

This is a direct-site audit, not a formal whole-program alias/copy proof. Do not claim every possible native external map writer was proven absent. A bounded reconstructed manager profile can explicitly close its own producer set to this constructor and validated loader, expose only a typed zero-key absence result, and reject unknown/nonzero keys until a genuine catalog is connected. Such an implementation must name this finite profile and must not label an absent manager as loaded. No implementation is delivered by this study yet.

## Remaining kind-2 tail after real lookup

- Type14 AND actual action14/15/16 rejects (5AD301..5AD348). Other types skip those action reads.
- Read actual attributeA8 and reject bit2 at5AD35F..5AD369; only if clear read actual1448 bit400000 and reject if set.
- Read N+15C again at5AD39B. If !=5, return true at5AD3E7. If5, actual N+74 must be nonnegative, and the command arg's unsigned low WORD must equal actual selected subworld record+10 (5AD3B1..5AD3DA); no guessed map/default allowed.
- Thus ordinary fresh kind2 (N15C=0, current1388=0) needs only a trustworthy zero absence provider to close the skill dependency, followed by real A8/1448/15C reads. A8=2 passes the previously restored common prefix but this later branch rejects it. Maintenance allowing A8=2 does not imply movement admission.

## Resource status

No skills.txt found in the current workspace or /tmp search. Parent identified original repository balbalbal-tech/gs fixed5988037fa7f800370581c30c23d3b12a37655a9c; its resource packages have not been inspected in this study. Missing local file does not prove absence in that repository.
