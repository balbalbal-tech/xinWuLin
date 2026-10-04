namespace Jianxia2.Server.GS.LuaContextSelection;

public sealed partial class Recovered_ContextSelectionFragment
{
    /// <summary>Actual fixed cold d8 store; d4 stays unknown. This fragment alone is not a receiver/startup certificate.</summary>
    public static Recovered_ContextSelectionFragment Recovered_CreateColdAtF8e71b()
    {
        var fragment = new Recovered_ContextSelectionFragment(null, null);
        fragment.SelectionAtD8.Write(0, New_WordEvidence.SourceColdSelectionStoreAtF8e71b);
        return fragment;
    }
}
