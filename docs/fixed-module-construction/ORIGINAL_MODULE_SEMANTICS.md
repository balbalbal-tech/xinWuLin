# Include / Import: fixed native GS static result

Input: SO2GameSvrD.unpacked.elf SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Data-only disassembly; no execution of GS.

Registration pairs at file offsets 0x1898dc0/0x189c800 bind Import literal VA154bd1b to E3AF03 and Include VA154bd22 to E3B0DE.

## Include

E3B0DE validates nonempty string argument. Copies into 512-byte buffer, terminates byte511, ASCII-lowercases via F64D1C. It reads CALL_SCRIPT_NAME (literal154a909) and resolves that current root script through 6F648C. Missing parent logs and returns zero Lua results.

E3B24D hashes the copied name with F5680B; E3B261 calls F67D5A to test the script object's set at +120. If found, returns zero Lua results immediately. Otherwise E3B285 calls F67D0C to insert BEFORE file open E3B29E and execution E3B48E. Thus repeated and recursive Include of a path already entered in this root script is suppressed, including while its earlier execution is still running. This is a visited-hash set, not a completed-success-only cache. Open failure, empty file, short read and Lua execution error have no removal in this function. Lua execution error is logged, then zero results returned. No boolean success result.

Includes execute the loaded bytes on the supplied Lua state using F8984A with empty chunk name (154a710). This wrapper does not replace CALL_SCRIPT_NAME for nested included files. Therefore its seen set belongs to the containing root script object, not an independent object for each included file.

F68186's root object creation itself seeds its own filename hash via F67D0C at F68277, then stores the object into manager map at F6828E/F68297. The 6F648C missing-object branch creates that object and only then invokes its virtual +20 load operation at 6F651C. This explains Include back to the currently loading root being suppressed as well.

F5680B is the path hash: ASCII A-Z -> a-z and slash '/' -> backslash '\\' for hashing, signed-byte indexed contribution, uint32 wrap, conditional subtraction 0x8000000b, multiply -17, final xor12345678. It does not resolve '..', collapse separators or normalize leading slash. Include's actual copied file path is lowercased; slash equivalence here is a hash property, not evidence about every filesystem backend. Hash collisions also share the set key. Do not replace this with an unproved generalized canonical-path resolver.

## Import

E3AF03 separately resolves current CALL_SCRIPT_NAME and requested script through 6F648C. Resolution uses F5680B lookup; a cache miss creates and loads a script object, while an existing object is returned without this reload branch. Import obtains each object's module ID at +118 via E851D2, then E851E6 calls F86E16 on Lua state +110 with current ID and target ID.

F86E16 rejects equal IDs, negative/out-of-range IDs. It calls F94DA6(target,current), recursively traversing imported-ID vectors, and rejects an edge if it would create a cycle. It then scans the current module's imported IDs; an existing identical edge returns success without duplicate insertion. Otherwise it appends the target ID to current module's dependency vector and increments its count. No included-file set is consulted for this relation. E851E6 maps native zero success to true internally; the Lua Import wrapper logs failures and always returns zero Lua results.

This proves duplicate Import edge handling and cycle prevention, not equivalence with executing another file in the same global environment. Name visibility/search semantics beyond this dependency edge and arbitrary failed root-load retries have not been audited here. A reconstruction may fail closed for those unsupported cases; it must not treat Include and Import as one generic recursive loader.

## Module owner and imported-name behavior

F654ED/F65500 establish CALL_SCRIPT_NAME in the loaded root's module (string at157c7ed). F67AAA switches Lua state+D8 to the script's +118 ID while setting that global, then restores prior ID. F652C2 similarly saves old module at F65316, executes at F65337 and restores at F65357. F86CE1 implements this validated D8 swap. Include does not swap it; Import's missing-target root load temporarily does and returns to caller.

F9287C recursively searches a module table first, then (only on the initial search, if module nonzero) module0, then imported module IDs in insertion order depth-first. Recursive dependency searches do not repeat the module0 fallback. F929BA first starts at D8; only if unresolved it may search E8 when E8>0 and differs from D8. F89C19..F89C44 captures initial D8 into E8 when E8 was negative; F89CC8..F89CDD restores E8=-1 at the enclosing protected execution's end (including error route).

F92AA2 is ordinary global get. If the resolved value belongs to another nonzero module, F92B23..F92B78 copies its TValue into the current module table before returning (or invoking a getglobal tag method, if present). Thus imported scalars are cached on first read; table/function values retain the same referenced object. Module0 values are not cached by this branch.

F92C3D is ordinary global assignment. Without a setglobal tag method, it updates the existing slot only if it belongs to D8; otherwise it creates/sets a slot in the current D8 module. Assignment shadows imported/global bindings rather than updating that other module. Mutating an imported table through its shared reference is a separate ordinary table operation. With a tag method the original calls that hook; a limited adapter must not silently bypass it.

Crucially, normal Lua function dispatch F891E2 -> F9356A does not switch D8 to the function's definition module. Interpreter GETGLOBAL at F93B05 calls F92AA2 and SETGLOBAL at F93E20 calls F92C3D using current state. Ordinary imported functions therefore resolve globals in the active calling module, not an automatically bound Lua5 definition _ENV. Native explicit script operations can switch module as above. A Lua5 reconstruction needs a dynamic environment proxy/current-module stack for these reads/writes; plain load(...,definitionEnv) alone is not equivalent. Preserve lexical upvalues separately. Custom Lua tag methods, exceptional C++ unwinds, and arbitrary hot-reload behavior are not fully reconstructed by this bounded static note.
