# Authority regression after outer-inventory Ordinal conversion fix

**68/68 PASS**, including 4 actual Linux filesystem seams; build 0 warnings/0 errors. Store SHA256 `3c00187c4a94a2478f7a04105cdb37bc6c0647fc97e7599606cf962a275adc97` adds a private converter preserving distinct UTF-16 Ordinal inventory keys in the outer aggregate. No public API or frozen model/authority/helper code changed.

This is a new independently pinned result; the previous authority and authority-post-durability reports remain unchanged. `receipt.json` includes source/project/policy before-and-after pins and test/build hashes. No source drift occurred during the accepted run. The store owner's separate culture/duplicate-key tests cover the precise Unicode issue; these 68 frozen checks confirm authority and actual store workflow remain compatible after the fix, not that those older checks alone found the Unicode defect.

Helper SHA256 `7255e9a38dc41bfe34218d4bbe036595016725ae36acd58ddc072b94ed61c26e`; model `a935a8cc6b5386713e564b63a14476d4296dbe9a9d4916112cae3caf854956e2`; authority `d4edb696acade6b95dbef0ebbd1fe023cd5ba67421373599dee9395c07ff04cf`.

Reproduce with `DOTNET=/path/to/dotnet python3 run.py`. Shared build lock is used. New fixtures are retained and excluded from publication together with binaries, SDK home and any temporary execution data. No engine or real save/account was used. Windows native execution remains **NOT_RUN**, and no power-loss durability claim is made.
