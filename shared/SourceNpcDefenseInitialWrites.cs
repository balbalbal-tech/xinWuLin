namespace Jianxia2.Shared;

// Pure projection of four original parsed table integers into initial mode-0
// attribute writes. It does not read a table, mutate an NPC, or grant capability.
public static class SourceNpcDefenseInitialWrites
{
    public readonly record struct Write(int AttributeIndex, int Value);

    // Input columns are one-based 19,20,21,22 (zero-based 18..21).
    // Loader stores AX, initializer sign-extends the stored word with CWDE.
    public static IReadOnlyList<Write> Project(int physicalDefense, int physicalPercent,
        int internalDefense, int internalPercent) => Array.AsReadOnly(new[]
        {
            new Write(0x1b, SignExtendStoredWord(physicalDefense)),
            new Write(0x9e, SignExtendStoredWord(physicalPercent)),
            new Write(0x1a, SignExtendStoredWord(internalDefense)),
            new Write(0x9d, SignExtendStoredWord(internalPercent))
        });

    private static int SignExtendStoredWord(int value) => unchecked((short)value);
}
