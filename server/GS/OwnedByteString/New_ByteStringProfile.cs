namespace Jianxia2.Server.GS.Adaptations;

/// <summary>Original call/import identities only. The NEW managed implementation
/// does not recover native bodies, layout, allocator, unwinding or global effects.</summary>
public static class New_ByteStringProfile
{
    public const string ProfileId = "NEW_MANAGED_EMPTY_BYTE_STRING_V1";
    public const int SourcePlayerOffset = 0x350;
    public const int SourceDefaultCall = 0x4d90aa;
    public const int SourceDefaultPlt = 0x44af68;
    public const int SourceDefaultGot = 0x1e8e658;
    public const string SourceDefaultSymbol = "_ZNSsC1Ev";
    public const int SourceAssignmentCall = 0x4d9b7e;
    public const int SourceAssignmentPlt = 0x44b848;
    public const int SourceAssignmentGot = 0x1e8eac8;
    public const string SourceAssignmentSymbol = "_ZNSsaSEPKc";
    public const int SourceAssignmentArgument = 0x136351c;
    public const byte SourceAssignmentFirstByte = 0;
    public const string SourceVersion = "GLIBCXX_3.4";
    public const string SourceVersionProvider = "libstdc++.so.6";
    public const bool OriginalDefaultBodyRecovered = false;
    public const bool OriginalAssignmentBodyRecovered = false;
    public const bool NativeRepresentationEquivalent = false;
    public const bool NativeAllocationEquivalent = false;
    public const bool NativeExceptionEquivalent = false;
    public const bool NativeGlobalEffectsRecovered = false;
    public static int? NativeObjectSize => null;
    public static ulong? NativeCapacity => null;
}
