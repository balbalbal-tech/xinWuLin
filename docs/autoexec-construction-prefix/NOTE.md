# Original autoexec construction prefix (not a complete VM)

Fixed GS commit: 5988037fa7f800370581c30c23d3b12a37655a9c.

Original order: autoexec.lua:2 Include newyear_head.lua → its line1 Import globalfunctions.lua. Globalfunctions lines3–10 then import missionfunctions, settings/static_script/lib/teamfunctions, time, string, lingshi_head, task_values, tongban/strings, class/ktabfile.

The first two original byte streams and complete fixed syntax adapters belong to mission-team-entry-next. They must execute first; this preparation does not reorder them. CHAIN_PINS records exact Git blob verification for subsequent originals.

VerifiedAutoexecLeafEntries returns the next five whole originals, without rewriting their bodies. time contains fourteen function declarations. string retains STRING_HEAD, SERIESWORD, and ten real toColor calls constructing LEVELWORD; this requires standard tonumber and arithmetic. lingshi defines constants/functions; task_values and tongban/strings define data. Game operations in function bodies are not called by construction.

VerifiedTabFileConstructionEntry executes whole mem.lua then whole ktabfile.lua, replacing the exact Import with its already-executed dependency. Fixed changes are two mem table-for loops, local packed varargs in new, two ktab table-for loops, and a lexical tRet capture used synchronously by gsub. TabFile_Load/GetData remain real unresolved runtime functions, never construction mocks.

Actual ordered Lua construction passed for all eight inputs (22/19/14/12/4/0/0/13 declared global functions), after one Debug build with 0 warnings and 0 errors; driver66435 exited0. Standard Lua base/table libraries were loaded, with no game API mocks or business handler calls. This is not a claim of autoexec/oldSys phase3 completion. The remaining globalfunctions imports and later autoexec includes are still mandatory.

Exact resource identities (fixed commit above):
- script__lib__time.lua: Git 4a99d2217d87cb9e9ca5a08d72355329b827a199, SHA256 a26eda3cee8a886b82809c06302f1585d49f85378340cb9c863c3875578ed06e
- script__lib__string.lua: Git a01558ab24d16960a299fbd111c7cb002d22adf4, SHA256 5470f0fb11d0e629caabe12d87478957355e646209ba6e4c7e559ed95a05d19e
- script__online_activites__task_values.lua: Git a0164a4698f1a61b88bd9a71959d86158634b046, SHA256 08a3313fcfb4cedf2a94ec74e86b29c0204256fe93469ed4e169d635d15864f4
- script__online_activites__reborn__tongban__strings.lua: Git 909f0475454554df80995e032650b7990b05082b, SHA256 e847f9f7cc5f98293d0c3e3f5e96bd4de7f3f375233908d4db5d1a2ce048028b
- script__class__mem.lua: Git 5a54931269b2a7454028cc81cc73f5c6759f4db8, SHA256 fdd994648876bfaead8b18bd0bc22dc6916617331472704879668960c2df6c9d
- script__class__ktabfile.lua: Git 941d42828e3fa62ae417795832514b948fe288b2, SHA256 60599d507bfb83e79f875c0422bdf7d25c25ca1139d6235554e8f9a608738160
- script__lib__lingshi_head.lua: Git 132d8fd3609336d68d2b97a3a5dd31e34c0f6f34, SHA256 61bc1057293c4a83cd69fc64b1e54f18b1ff8247aee16846f1eaa69fca3af7b4

Run the .NET test with arguments: player-events directory, its autoexec-prefix directory, fresh output directory. Then run construct.py with the existing verified Lua shared library and that output directory. The publication csproj uses repository-relative source links; the actual build used the same three source bytes from isolated candidate paths. No binaries or logs are published.
