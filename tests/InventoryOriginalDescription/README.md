# Original ITEM_DESC inventory presentation

138 pure checks passed against actual directory and inventory projection sources:25 source-record item IDs join ITEM_DESC key(24<<32)+ID; each original Chinese description preserved byte-for-byte in metadata and projected presentation without changing row identity/name/icon/quantity. Unknown/noncanonical keys have no original description; malformed confirmed rows remain rejected. The original34925 [FFFF00] marker stays literal text, and actual longest1005 text has39 characters. No permission, inventory, durability, price or current-effect inference.

Source of truth: components/ConfiguredMobileItemDirectory/source-records.json and its source-decode-provenance.json. Original TextMgr.GetItemDesc uses ITEM_DESC, enum24. No source table was decoded anew in this test. Description strings are reference material, not claims about current gameplay.

Pure first-01 exit0,2.76s,peak group300268/process154488KiB, final cumulative430080B under8MiB; original90s/group1024/process768MiB/disk/runtime.lock.9 pins matched after run, lock reacquired/released. Details UI has wiring changes but this pure result does not validate native pointer/scroll/owner-lifetime behavior. Separate native evidence must establish that. No Main/Host build or live-server claim.

Portable project compiles only2 real production source files; run program with exact source-records.json path. Use the original bounded runner and serial lock, not an unguarded full-client build. Evidence retains actual cloud paths and hashes, no credentials/player saves.

Native closure now separately [passed56 with first fixture failure retained](evidence/native-20261110/README.md). The actual known1009 and unknown row descriptions are pointer-tested; all25 exact texts remain pure138 coverage, not25 native atlas tests.
