# Named-character original input / Store policy alignment

Independent component only. No public account/Create RPC, no Main hookup or stored role changes. Supersedes the earlier career11 prototype's32BMP/Trim draft when integrated; does not rewrite its frozen evidence.

Three source files update the creation snapshot to require exact NamePolicyId and use raw original input. Client validator mirrors actual Store `QuestModel.ValidateFreshCharacterName` (`NEW-ordinary-named-character-v1`); server remains authoritative. Actual Store DLL is linked by this harness for exact differential tests, **not by production Client**. No server model dependency is introduced into production UI.

NEW rules: valid UTF16/no controls; already NFC; no normalization or trimming; no edge/repeated ASCII space;1–16Unicode scalar values; Unicode letters/decimal digits or a single internal ASCII space. Original LineEdit MaxLength0 prevents UTF16-length truncation. The original `$miaosu` label shows exact error code and explanation. Valid drafts reach callback unchanged. The snapshot must carry the exact named policy; unnamed old/default factory is not relabelled as named.

Final72 native checks include35 error/value differential cases+policy identity against the actual frozen Store model, original input raw spaces/NFC rejection,16 supplementary letters accepted vs17 rejected with full34 UTF16 input retained, emoji error, actual Unicode key events for `𐐀侠客2`, both supported careers, three resolutions, and prior repeated-click/Close/waiting/owner/resource/exit protections. All clean exit0.

## Replay
After full Client compilation includes these classes, default harness references Client binaries under ../../client/.godot/mono/temp/bin/Debug and actual named Store model under ../../server-business/Quest1201/model/bin/Debug/net8.0/Quest1201FrozenModel.dll. Override StoreModelAssemblyPath if build output differs.

Actual component-before-integration run uses CompileNamedSources=true plus explicit NamedSourceDirectory, ClientAssemblyDirectory, StoreModelAssemblyPath. Client dependency SHA3b1f826775f8839a206a355cfb1a1f64f180308af8a0d6ddfb2e4cb3e7b13ce9; actual named Store model SHA f14aa91c282bde121063fe27d1a9573ba3735690637552880f499eea01e580df. Do not compile duplicate sources when the complete Client already contains them.

Copy the previously verified `LegacySupportedCareerCreator.json` and original five-resource closure into the harness assets/ui/source; descriptor and artwork are unchanged from career11. Godot4.6.3 Mono --headless --path <harness>. A full new Client/default-reference replay and actual public creation have not run.

Typed normal lobby state is a separate next slice. List/Create/Outcome fields follow the server local directory draft; public Select receipt is still unspecified and an internal reference-owned handle must not be fabricated as a client capability.


## Old portable harness migration
The original five-argument SourceCareerCreationReview harness is explicitly replaced by an updated five-file suite at the same repository paths/class/project names. It now requires NamePolicyId and exercises raw Named72 semantics; the earlier frozen career11 evidence is historical and was not rewritten. Both NamedCharacterInputReview and the upgraded SourceCareerCreationReview were actually rebuilt and run72 clean against identical source/dependencies. There is no permissive default policy or claim the old Trim assertions still apply.
