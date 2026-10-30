namespace XinWuLin.All31ManualLevel.Persistence;

public sealed partial class FreshCombatQuestStore
{
    /// <summary>The physical schema validated when this fresh store was created or opened.</summary>
    public int StorageSchemaVersion
    {
        get { lock (gate) { Ready(); return marker.SchemaVersion; } }
    }

    /// <summary>The physical profile validated when this fresh store was created or opened.</summary>
    public string StorageProfileId
    {
        get { lock (gate) { Ready(); return marker.Profile; } }
    }
}
