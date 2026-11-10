# Paused refresh target resource budget correction
No target files, resources, cap or evidence changed during this audit.

Exact current allocated total after preserving both failures:39,264,256B. Original40MiB cap41,943,040B, remainder2,678,784B.
-15 assets:32,479,179 logical /32,514,048 allocated bytes.
-.godot24 files:4,819,480 logical /4,874,240 allocated.
-first failure preservation9 files (8 inputs+identity):60,466 logical /86,016 allocated.
-second failure preservation9 files (8 inputs+identity):399,519 logical /421,888 allocated.
-user-cache31 files:1,132,144 logical /1,220,608 allocated.
-user-data2 files:1,728 logical /4,096 allocated.
-Remaining top-level source/log/config files and filesystem block rounding are included in total. No old48MiB evidence transferred.

The sole missing asset compared to the prior successful full16-asset native closure is UI_Item_d6c2b728b1.png:4,680,734 logical /4,681,728 allocated bytes. Exact recursive JSON string inspection finds10 res:// source references (including the two UTM font names with spaces); only this PNG is absent. The1009 directory icon atlas and both font locations already exist. This atlas is required during original prefab Load, before sample slots are hidden; excluding it merely because1009 uses another atlas was an incorrect assumption.

Minimum total with exact missing image, before any additional attempt evidence:43,945,984B (~41.91MiB), exceeding original cap by2,002,944B.44MiB would leave2,191,360B;48MiB would leave6,385,664B for further failure preservation/logs/cache/build variation and is a reasonable proposed upper bound if separately authorized. This is an estimate, not permission to raise the cap. The target remains paused at40MiB; no image copied, deletion, symlink, migration or retry occurred. This audit cannot prove absence of a future runtime-generated resource need, but matches all static source references and the previous successful16-resource closure.
