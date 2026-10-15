# Include absent/empty first argument

Original wrapper E3B0DE returns zero Lua results when argc<=0; when F854F9 rejects arg1 as neither string nor number; or when F856FA returns null or a C string whose first byte is NUL. All occur before parent lookup, filename hashing, visited-set insertion or file reads. Six complete FDEs /1459 bytes were verified against fixed GS ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf; GS_FUNCTIONS.json records these checks.

Actual construction consumer gm_script.lua line25 calls Include(FILEPATH); line24 assigns THIS_FILE, not FILEPATH. The inspected fixed module graph does not establish FILEPATH. This patch lets a real nil argument follow the original early return instead of inventing a global or suppressing an error elsewhere.

Only include_fn gains this preflight. It uses lua_isstring (string or number) and lua_tolstring, then checks the first C-string byte. The existing nonempty path handling, lowercasing, truncation and sticky seen insertion remain unchanged. Import keeps its previous contract. Existing finite rejection of nonempty embedded-NUL paths and extra arguments to valid paths is retained and is not presented as complete source parity.

Original F92225 converts a Lua4 number with sprintf("%.16g"). Lua5 default numeric formatting is not identical across the full number domain (for example floating integral values may retain a decimal suffix). This patch deliberately preserves the loader's prior Lua5 conversion used by luaL_checklstring; it does not claim to repair that separate existing numeric-path adaptation. The verified nil/invalid-type/C-empty branches do not depend on numeric formatting. No general tostring metamethod is invoked.

The native preimage includes the frozen realm provider addition (SHA256 c722488be0f88d3f4c0afc3acc66758d0a7a82febced2321278def726c93d7aa). No ABI, managed bridge, realm callback or Import changes are made.

Driver45996 naturally exited0: native GCC strict compilation had no diagnostics, managed Debug had0warnings/0errors, and six focused checks passed. The actual Lua fixture covers zero-result missing/nil/Boolean/table/function/empty/NUL-leading calls,300 repetitions without exhausting seen capacity, exact source-read sequence, valid lowercased/duplicate Include and existing integer-number conversion. It also checks Import(nil), nonempty embedded-NUL paths and extra valid-path arguments remain rejected. The production native file is byte-identical to the compiled input. No full login construction, business handler or Windows execution is claimed.
