using System.Buffers.Binary;
using System.Text;
using Jianxia2.Shared.SourceVisuals;

namespace Jianxia2.Shared.SourceWorld;

/// <summary>One original region record; never a dynamic attempt or an allocated runtime UID.</summary>
public sealed class SourceTypedFixedPlan
{
    public SourceFixedTemplate Template { get; }
    public SourceSpawnFileDigest Region { get; }
    public int RecordIndex { get; }
    public int RecordOffset { get; }
    public string RecordSha256 { get; }
    public string OriginIdentitySha256 { get; }
    public string IdentitySha256 { get; }
    public string DisplayName { get; }
    public SourceNativePoint Native { get; }
    public ushort Raw72 { get; }
    public ushort Raw74 { get; }
    public ushort Raw76 { get; }
    public string ScriptRawHex { get; }
    private SourceTypedFixedPlan(SourceFixedTemplate template,SourceSpawnFileDigest region,int index,int offset,ReadOnlySpan<byte> record)
    {
        Template=template;Region=region;RecordIndex=index;RecordOffset=offset;RecordSha256=SourceSpawnIdentity.Sha(record);
        string key=Decode(record[..32]);if(key!=template.Key)throw Bad("template_key");
        DisplayName=Decode(record.Slice(32,32));Native=new(BinaryPrimitives.ReadInt32LittleEndian(record.Slice(64,4)),BinaryPrimitives.ReadInt32LittleEndian(record.Slice(68,4)));
        Raw72=BinaryPrimitives.ReadUInt16LittleEndian(record.Slice(72,2));Raw74=BinaryPrimitives.ReadUInt16LittleEndian(record.Slice(74,2));Raw76=BinaryPrimitives.ReadUInt16LittleEndian(record.Slice(76,2));
        ScriptRawHex=Convert.ToHexString(record[80..]).ToLowerInvariant();
        OriginIdentitySha256=SourceSpawnIdentity.Digest(w=>{w.Write("source-fixed-origin-v1");w.Write(template.Map.IdentitySha256);
            w.Write(region.VirtualPath);w.Write(region.Sha256);w.Write(index);w.Write(offset);w.Write(RecordSha256);});
        IdentitySha256=SourceSpawnIdentity.Digest(w=>{w.Write("source-typed-fixed-plan-v1");w.Write(OriginIdentitySha256);w.Write(template.IdentitySha256);});
    }
    private SourceTypedFixedPlan(SourceTypedFixedPlan original,SourceFixedTemplate template)
    {
        Template=template;Region=original.Region;RecordIndex=original.RecordIndex;RecordOffset=original.RecordOffset;
        RecordSha256=original.RecordSha256;OriginIdentitySha256=original.OriginIdentitySha256;DisplayName=original.DisplayName;
        Native=original.Native;Raw72=original.Raw72;Raw74=original.Raw74;Raw76=original.Raw76;ScriptRawHex=original.ScriptRawHex;
        IdentitySha256=SourceSpawnIdentity.Digest(w=>{w.Write("source-typed-fixed-plan-v1");w.Write(OriginIdentitySha256);w.Write(template.IdentitySha256);});
    }
    public SourceTypedFixedPlan BindFixedOriginVisual(SourceVisualBinding binding)
    {
        ArgumentNullException.ThrowIfNull(binding);
        return new(this,Template.BindFixedOrigin(this,binding));
    }
    public static SourceTypedFixedPlan Read(SourceFixedTemplate template,SourceSpawnFileDigest region,ReadOnlySpan<byte> regionBytes,
        int recordIndex,int regionX,int regionY,SourceNativeRegionRect rectangle)
    {
        ArgumentNullException.ThrowIfNull(template);ArgumentNullException.ThrowIfNull(region);template.Map.RequireFile(region);
        if(regionBytes.Length!=region.ByteCount||SourceSpawnIdentity.Sha(regionBytes)!=region.Sha256)throw Bad("region_hash");
        if(recordIndex<0||regionBytes.Length<4)throw Bad("record_index");
        int n=checked((int)BinaryPrimitives.ReadUInt32LittleEndian(regionBytes));
        if(n is <6 or >64||4L+8L*n>regionBytes.Length)throw Bad("directory");
        int start=checked(4+8*n+(int)BinaryPrimitives.ReadUInt32LittleEndian(regionBytes.Slice(20,4)));
        int length=checked((int)BinaryPrimitives.ReadUInt32LittleEndian(regionBytes.Slice(24,4)));
        if(length<12||start<0||(long)start+length>regionBytes.Length)throw Bad("section");
        int end=start+length,count=checked((int)BinaryPrimitives.ReadUInt32LittleEndian(regionBytes.Slice(start,4))),p=start+12;
        if(count is <0 or >65536||recordIndex>=count||(long)count*80>end-p)throw Bad("count");
        SourceTypedFixedPlan? selected=null;
        for(int i=0;i<count;i++)
        {
            if(end-p<80)throw Bad("truncated_record");
            int bytes=80+BinaryPrimitives.ReadUInt16LittleEndian(regionBytes.Slice(p+78,2));
            if(bytes>end-p)throw Bad("truncated_script");
            if(i==recordIndex)selected=new(template,region,i,p,regionBytes.Slice(p,bytes));
            p+=bytes;
        }
        if(p!=end)throw Bad("section_tail");
        var result=selected!;var location=SourceNativeSpawnValidation.Locate(result.Native,rectangle);
        if(location.Status!=SourceNativeLocationStatus.InRange||location.Grid.RegionX!=regionX||location.Grid.RegionY!=regionY)throw Bad("region_coordinates");
        return result;
    }
    private static string Decode(ReadOnlySpan<byte> bytes)
    {
        int zero=bytes.IndexOf((byte)0);if(zero>=0)bytes=bytes[..zero];
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback).GetString(bytes);
    }
    private static SourceSpawnDescriptorException Bad(string code)=>new("source_typed_fixed_"+code);
}

/// <summary>Pre-allocation checks only. An admitted point is not world membership or network publication.</summary>
public sealed class SourceFixedAdmission
{
    public SourceTypedFixedPlan Plan { get; }
    public NewFixedNoncombatPolicy Policy { get; }
    public int MobileMapId { get; }
    public NewSourceDisplayPoint Display { get; }
    public string ProjectionSha256 { get; }
    public string NavigationSha256 { get; }
    public string IdentitySha256 { get; }
    private SourceFixedAdmission(SourceTypedFixedPlan plan,NewFixedNoncombatPolicy policy,NewSourceSpawnDisplayProjection projection,
        string nav,NewSourceDisplayPoint point)
    {
        Plan=plan;Policy=policy;MobileMapId=projection.MobileMapId;Display=point;ProjectionSha256=projection.IdentitySha256;NavigationSha256=nav;
        IdentitySha256=SourceSpawnIdentity.Digest(w=>{w.Write("NEW-fixed-preallocation-v1");w.Write(plan.IdentitySha256);
            w.Write(policy.IdentitySha256);w.Write(ProjectionSha256);w.Write(nav);w.Write(point.X);w.Write(point.Z);});
    }
    public static SourceFixedAdmission Require(SourceTypedFixedPlan plan,NewFixedNoncombatPolicy policy,
        NewSourceSpawnDisplayProjection projection,string navigationSha256,Func<NewSourceDisplayPoint,bool> contains)
    {
        ArgumentNullException.ThrowIfNull(plan);ArgumentNullException.ThrowIfNull(policy);ArgumentNullException.ThrowIfNull(projection);ArgumentNullException.ThrowIfNull(contains);
        var t=plan.Template;t.RequireRecordPresentation(plan);var visual=t.PresentationDescriptor;
        if(visual is null||visual.PresentationKind!=SourceVisualPresentationKind.FixedIdleOnly)throw Bad("missing_fixed_visual");
        if(t.SourceKind is not int kind||!policy.AcceptedSourceKinds.Contains(kind))throw Bad("unaccepted_source_kind");
        if(!projection.IsSupported||projection.SourceGsMapId!=t.Map.SourceGsMapId||projection.MobileMapId<1||
            projection.MobileMapId!=visual.MobileMapId)throw Bad("map_projection");
        if(plan.Native.X<0||plan.Native.Y<0)throw Bad("negative_native_runtime_domain");
        navigationSha256=SourceSpawnIdentity.Hex(navigationSha256,64,"fixed_navigation_sha");
        // Same explicit NEW affine equation, operating on the true fixed record, never a fabricated DAT descriptor.
        float x=(float)(projection.MetricAnchorX+((double)plan.Native.X-projection.NativeAnchor.X)*projection.MetricUnitsPerScriptX/32);
        float z=(float)(projection.MetricAnchorZ+((double)plan.Native.Y-projection.NativeAnchor.Y)*projection.MetricUnitsPerScriptY/32);
        var point=new NewSourceDisplayPoint(x,z);
        if(!float.IsFinite(x)||!float.IsFinite(z)||!contains(point))throw Bad("navigation");
        policy=policy.Resolve(t);
        policy.RequireResolvedFor(t);
        return new(plan,policy,projection,navigationSha256,point);
    }
    private static SourceSpawnDescriptorException Bad(string code)=>new("fixed_preallocation_"+code);
}
