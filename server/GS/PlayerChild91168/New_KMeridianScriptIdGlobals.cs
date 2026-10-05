namespace Jianxia2.Server.GS.Actors;

public enum New_KMeridianScriptIdOrigin { LoadImageZero, ObservedCurrentValue }
public readonly record struct New_KMeridianScriptIdSnapshot(
    uint Bits, int SignedValue, New_KMeridianScriptIdOrigin Origin);

/// <summary>
/// NEW shared managed storage for the exact KMeridian::ms_nExpChgScriptId DWORD.
/// Load-image zero is not a claim that original startup or other writers are closed.
/// There is no once flag, runtime host, callback, or ownership of the borrowed Player.
/// </summary>
public sealed class New_KMeridianScriptIdGlobals
{
    uint currentValue;
    private New_KMeridianScriptIdGlobals(uint currentValue, New_KMeridianScriptIdOrigin origin)
    { this.currentValue = currentValue; Origin = origin; }
    public New_KMeridianScriptIdOrigin Origin { get; }
    public uint CurrentBits => currentValue;
    public int CurrentSignedValue => unchecked((int)currentValue);
    public int SourceAddress => 0x3ab1d60;
    public string SourceSymbol => "_ZN9KMeridian18ms_nExpChgScriptIdE";
    public bool OriginalStartupWritesClosed => false;
    public static New_KMeridianScriptIdGlobals New_FromLoadImageZero() => new(0, New_KMeridianScriptIdOrigin.LoadImageZero);
    public static New_KMeridianScriptIdGlobals New_FromObservedCurrentValue(uint value) => new(value, New_KMeridianScriptIdOrigin.ObservedCurrentValue);
    public New_KMeridianScriptIdSnapshot CopyCurrent() => new(currentValue, unchecked((int)currentValue), Origin);
    internal uint ReadAtB979a3() => currentValue;
    internal void StoreAtB979be(uint actualHashResult) => currentValue = actualHashResult;
    // Test-only simulation of a separate writer, never automatic production repair.
    internal void New_TestSetCurrent(uint value) => currentValue = value;
}
