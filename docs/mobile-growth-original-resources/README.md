# Original ordinary-growth resources

Pinned GS source: `5988037fa7f800370581c30c23d3b12a37655a9c`. The eight original byte files are retained without encoding or newline normalization. `SOURCE_PINS.json` records byte lengths, SHA256 and Git blob IDs. Directory `.gitattributes` disables text normalization.

Runtime configuration roots are `server-business/ModernLua/data/mobile-growth/growth` (seven files read by the existing `VerifiedPlayerGrowthEntry`) and `.../experience` (the original 100-row `settings/uplevel.txt` read by the existing experience catalog). Level 2 has source cost 10 and potential gain 3. These data do not grant experience or bypass the source upgrade checks.

Five Lua files came from the already supplied original script tree; the remaining two growth files and experience table were recovered from the fixed official source projection and accepted only after exact original SHA256 AND Git blob matches. No loader gate was changed. Runtime validation belongs to the consuming batch.
