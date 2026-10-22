namespace Jianxia2.Shared;

public readonly record struct NewSourceDisplayPoint(float X, float Z);
public enum NewSourceDisplayStatus { DisplayOnly, UnsupportedPolicy, ForeignSourceMap, NonFiniteDisplay }
public enum NewSourceRoundTripStatus { Exact, Lossy, OutsideInt32, NotAvailable }

/// <summary>Diagnostic pairing only. Display floats never overwrite Source.Native, nor certify navigation/terrain/activation.</summary>
public sealed record NewSourceSpawnDisplaySample(SourceNativeSpawnDescriptor Source, string PolicyId, int MobileMapId,
    NewSourceDisplayStatus Status, NewSourceDisplayPoint? Display, NewSourceRoundTripStatus RoundTripStatus,
    SourceNativePoint? ClassifiedNative, double? NativeErrorX, double? NativeErrorY, string PolicyIdentitySha256)
{
    public bool Activatable => false;
}

/// <summary>Explicit NEW cross-version affine display policy, not a recovered source GS transform.</summary>
public sealed class NewSourceSpawnDisplayProjection
{
    public const string Map8PolicyId = "NEW-map8-portal115-selected-gs105-arrival-pair-v1";
    public string PolicyId { get; }
    public string IdentitySha256 { get; }
    public int SourceGsMapId { get; }
    public int MobileMapId { get; }
    public SourceNativePoint NativeAnchor { get; }
    public double MetricAnchorX { get; }
    public double MetricAnchorZ { get; }
    public double MetricUnitsPerScriptX { get; }
    public double MetricUnitsPerScriptY { get; }
    public bool IsSupported { get; }
    private NewSourceSpawnDisplayProjection(string id, int gsMap, int mobileMap, SourceNativePoint anchor,
        double x, double z, double scaleX, double scaleY, bool supported)
    {
        SourceSpawnIdentity.RequireText(id, "explicit_new_policy_required");
        if (!id.StartsWith("NEW-", StringComparison.Ordinal)) throw new SourceSpawnDescriptorException("explicit_new_policy_required");
        if (gsMap < 0 || mobileMap < 0) throw new SourceSpawnDescriptorException("projection_map_id");
        if (supported && (!double.IsFinite(x) || !double.IsFinite(z) || !double.IsFinite(scaleX) || !double.IsFinite(scaleY) || scaleX == 0 || scaleY == 0))
            throw new SourceSpawnDescriptorException("invalid_affine_configuration");
        PolicyId = id; SourceGsMapId = gsMap; MobileMapId = mobileMap; NativeAnchor = anchor;
        MetricAnchorX = x; MetricAnchorZ = z; MetricUnitsPerScriptX = scaleX; MetricUnitsPerScriptY = scaleY; IsSupported = supported;
        IdentitySha256 = SourceSpawnIdentity.Digest(w => {
            w.Write("new-affine-display-v1"); w.Write(id); w.Write(gsMap); w.Write(mobileMap); w.Write(supported);
            w.Write(anchor.X); w.Write(anchor.Y); w.Write(x); w.Write(z); w.Write(scaleX); w.Write(scaleY);
        });
    }
    public static NewSourceSpawnDisplayProjection Unsupported(string id, int gsMap, int mobileMap)
        => new(id, gsMap, mobileMap, default, 0, 0, 0, 0, false);
    public static NewSourceSpawnDisplayProjection ExplicitAffine(string id, int gsMap, int mobileMap, SourceNativePoint anchor,
        double metricX, double metricZ, double metricUnitsPerScriptX, double metricUnitsPerScriptY)
        => new(id, gsMap, mobileMap, anchor, metricX, metricZ, metricUnitsPerScriptX, metricUnitsPerScriptY, true);
    public static NewSourceSpawnDisplayProjection CreateFiniteMap8Diagnostic()
        => ExplicitAffine(Map8PolicyId, 105, 8, new(1594 * 32, 3198 * 32), 67.41000366210938, 7.599999904632568, .32, -.16);

    public NewSourceSpawnDisplaySample Project(SourceNativeSpawnDescriptor source)
    {
        ArgumentNullException.ThrowIfNull(source);
        NewSourceSpawnDisplaySample Unavailable(NewSourceDisplayStatus status)
            => new(source, PolicyId, MobileMapId, status, null, NewSourceRoundTripStatus.NotAvailable, null, null, null, IdentitySha256);
        if (!IsSupported) return Unavailable(NewSourceDisplayStatus.UnsupportedPolicy);
        if (source.Map.SourceGsMapId != SourceGsMapId) return Unavailable(NewSourceDisplayStatus.ForeignSourceMap);
        // Widen before subtraction: source and anchor may be at opposite int32 extremes.
        float x = (float)(MetricAnchorX + ((double)source.Native.X - NativeAnchor.X) * MetricUnitsPerScriptX / 32);
        float z = (float)(MetricAnchorZ + ((double)source.Native.Y - NativeAnchor.Y) * MetricUnitsPerScriptY / 32);
        if (!float.IsFinite(x) || !float.IsFinite(z)) return Unavailable(NewSourceDisplayStatus.NonFiniteDisplay);
        // Existing NEW floor classification only, never a source position update or a successful placement verdict.
        double rx = NativeAnchor.X + ((double)x - MetricAnchorX) / MetricUnitsPerScriptX * 32;
        double ry = NativeAnchor.Y + ((double)z - MetricAnchorZ) / MetricUnitsPerScriptY * 32;
        double fx = Math.Floor(rx), fy = Math.Floor(ry);
        var display = new NewSourceDisplayPoint(x, z);
        if (!double.IsFinite(fx) || !double.IsFinite(fy) || fx < int.MinValue || fx > int.MaxValue || fy < int.MinValue || fy > int.MaxValue)
            return new(source, PolicyId, MobileMapId, NewSourceDisplayStatus.DisplayOnly, display,
                NewSourceRoundTripStatus.OutsideInt32, null, double.IsFinite(rx) ? rx - source.Native.X : null, double.IsFinite(ry) ? ry - source.Native.Y : null, IdentitySha256);
        var classified = new SourceNativePoint((int)fx, (int)fy);
        return new(source, PolicyId, MobileMapId, NewSourceDisplayStatus.DisplayOnly, display,
            classified == source.Native ? NewSourceRoundTripStatus.Exact : NewSourceRoundTripStatus.Lossy,
            classified, rx - source.Native.X, ry - source.Native.Y, IdentitySha256);
    }
}
