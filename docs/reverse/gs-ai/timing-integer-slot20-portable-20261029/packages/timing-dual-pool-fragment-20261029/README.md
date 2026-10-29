# Partial dual-pool integer fragment: cold composition20261029

This implements ONLY6AAC7A..6AAE2F437B inside nativeTiming6AA83C..6AB1032247B. Zero new COMPLETE native functions claimed. Input original actor address, signed mode, existingB4/B8 accumulator values; output updated accumulators and a descriptive three-state path. It does not return fullTiming result, assumeFP/clock/timebase or enableproductionAI.

Three exits must remain distinct: guard15C!=7/E8<=0/1348<=0 -> currentactorattr92(mode0)orA2(othermodes)fallback;guardsmatch but resolver/UID/predicatefails -> unchangedaccumulators;success -> linkedactorattr+signedobject78/10 then wrap32add. The source's signed reciprocal-multiply/division-by10 uses truncationtowardzero (includingIntMin); source C# deliberately uses signedint/10, notunsigned/double/round/abs. Attr captured BEFORE freshobject78.

Indexguards do not capture lookupindices: source rereadsE8/1348. First freshglobalGOT→12A9E8 actualpoollookup; second independentfreshGOT→12A9F8 actualpoollookup. BOTHqueries precede firstnullcheck. Then linkedUID read before expectedEC;objectUID beforeexpected1344;onlythen actualfive-function239Bfieldpredicate. Invalid/missing requiredstorage throws, not convertedtoordinaryreject orfallback.

ExactpublishedRelatedObjectCore provides rawpoolcontrol4D4F3C:full61B byteidentical4BB42E/4F3E80 provedfromELF. ExactpublishedRecursivePredicateCore/PredicateBoundaries providesUID/attribute functions. Thin View objects directly project to SAMErawIMemory, no independentbytecopy. Exactnewfieldpredicate source reused. This proves composition on synthetic rawbacking only; actualcanonicalGS/modernobject identity,lifecycle,realglobalroots remainrequired, nohardUnityjoin. Pooldomains remain distinct even thoughcontrolbytesmatch.

17 cold authored groups include3fallbackguards; mode0/1/-1/IntMin; signeddivisionedgesanddoublewrap;bothquerieswhenfirstnull;missingsecondpooldespitefirstnull;UIDfailureorder;fieldpredicatefailure;freshroot/index/expectedUID/attribute-objectvalue mutations;missingrequiredfield. No C# build/run yet. No successstub or originalGS/emulator execution.

Project compiles onlyrelativepackage sources, clearsNuGetsources anddisablesancestorimports. `python3 verify_source.py`checksfullcontainingFDE,437Bfragmentexactdisassembly,3completepoolFDEbyteidentity,pinnedreusedsourcesandcompileclosure. Scope entry/exit assumptions and rawsource are in evidence/. It does not call an internalfragment a nativefullfunction. Original searchwrap32/best65535 andTickearlyexit limits remainunchanged.
