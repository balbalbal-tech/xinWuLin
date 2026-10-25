# Equal-key insertion: bounded native conclusion

This separately supersedes only the preceding addendum's unresolved duplicate-insertion statement. Same verified derived ELF; static-only analysis. No source rows are deleted, catalog ambiguity is not normalized away, and no task is admitted.

The loader constructs an 8-byte type/source-ID key and calls 0x81b732, which forwards to 0x81b8b8. The following additional ranges establish the insertion decision rather than inferring it from a pair-shaped return:

- Comparator 0x81b4fa calls memcmp(keyA,keyB,8) and returns whether the result is greater than zero. This is bytewise descending ordering, not signed numeric ordering of either integer.
- Accessors 0x81bd70 and 0x81bf3e obtain node+0x20 through 0x81c100 and 0x81c1cf. The input-pair key accessor 0x81bd5e returns its argument unchanged. Thus both comparator calls inspect the same 8-byte key representation.
- Insertion helper 0x81b8b8 traverses node links +0x10/+0x18 according to candidate-versus-node comparison. It then checks the candidate predecessor using the opposite comparison. The two successful insertion branches call 0x81be04 and construct a true result.
- The equal-key decision at 0x81ba7f..0x81badf instead constructs an existing-iterator/false result through 0x81bee8, without calling 0x81be04 or writing the candidate payload to the existing node. The pair constructor copies the pointer and boolean; it does not replace a template.
- The loader processes ascending table rows and ignores the returned insertion boolean. Under the normal ordered-tree invariants of this helper, an already-present equal type/source-ID key retains its prior template; the later candidate is not an overwrite. For an initially empty template map populated by this one loader pass, that means the first successfully inserted duplicate row wins. This is not a claim about arbitrary preloaded maps, reload clearing, malformed structures, or concurrent mutation.

The global startup/reload ordering and initialization of the map have not been recovered, so the stronger phrase 'the first row of the repository file is always authoritative' is deliberately NOT established. Keep all duplicate source rows and their provenance. Runtime trigger lookup, upstream kill ownership/credit, callback lifecycle and durable completion remain separate blockers. No gameplay or functional test was run.
