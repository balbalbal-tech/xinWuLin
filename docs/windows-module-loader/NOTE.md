# Optional Windows fixed-module loader build

Use the existing x64 Native Tools / official verified Lua 5.5.1 archive build command with additional `--with-module-loader`. It produces the usual business_lua.dll and separately fixed_module_lua.dll in the fresh output directory. The default build and default business probe do not require this optional library.

The Windows module DLL compiles module_loader_lua.c (including module_loader_ini.inc), its private Lua core and the actual referenced base/math/table/string libraries. It does not link against business_lua's private Windows Lua symbols. Each DLL owns its own VM, allocations and opaque handles; never pass lua_State, Lua references or allocations between them. Only invoke each opaque loader owner through the DLL that created it. The Linux implementation's shared Lua linkage is not copied as an unsupported Windows import-library assumption.

`probe_native.py --library <fixed_module_lua.dll> --kind module-loader` resolves the current managed DllImport EntryPoints for this exact library (literal or local const-string library alias). It does not call any parameterized loader function. There is no fabricated zero-argument version export. The new build records both source/include hashes, distinct compiler logs, the module DLL hash and symbol-only probe result.

Validation: Python syntax compilation; static command checks for necessary libraries, excluded executable/file-loader libraries, private-core separation, exact-library import filtering, a mock that fails if any parameterized function is invoked, and missing-import rejection. Actual current six managed imports match the frozen module C/include names. No Windows MSVC build, Windows DLL loading or Windows gameplay execution was performed here.
