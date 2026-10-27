using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.Client.Networking.OrdinaryObjects;

public sealed record SourceCharacterControllerShape(float Height,float Radius,Vector3f Center,
    float SlopeLimit,float StepOffset,float SkinWidth,float MinimumMoveDistance,bool Enabled,bool IsTrigger);
public sealed record SourcePlayerTriggerShape(float Height,float Radius,Vector3f Center,int Direction,
    bool Enabled,bool IsTrigger);

/// <summary>Finite reader of the three pinned recovered Unity assets. Supplies data,
/// not a CharacterController.Move implementation or proof of Unity/Godot equivalence.</summary>
public sealed class SourcePlayerPhysicsConfiguration
{
    public const string SourceCommit="10997606fbcb870f23762487239e6a5fa9f7db72";
    private readonly uint[] _collisionRows;
    public SourceCharacterControllerShape Controller {get;}
    public SourcePlayerTriggerShape Trigger {get;}
    public string PlayerTag {get;}
    public int PrefabLayer {get;}
    public int PlayerLayer {get;}
    public int HeroLayer {get;}
    public int WaterLayer {get;}
    public int WalkableMask {get;}
    public int GroundMask {get;}
    public bool QueriesHitTriggers {get;}
    public bool QueriesHitBackfaces {get;}
    private SourcePlayerPhysicsConfiguration(string prefab,string tags,string dynamics)
    {
        string controller=Section(prefab,"CharacterController"),trigger=Section(prefab,"CapsuleCollider"),gameObject=Section(prefab,"GameObject");
        Controller=new(Number(controller,"m_Height"),Number(controller,"m_Radius"),Vector(controller,"m_Center"),
            Number(controller,"m_SlopeLimit"),Number(controller,"m_StepOffset"),Number(controller,"m_SkinWidth"),
            Number(controller,"m_MinMoveDistance"),Boolean(controller,"m_Enabled"),Boolean(controller,"m_IsTrigger"));
        Trigger=new(Number(trigger,"m_Height"),Number(trigger,"m_Radius"),Vector(trigger,"m_Center"),
            Integer(trigger,"m_Direction"),Boolean(trigger,"m_Enabled"),Boolean(trigger,"m_IsTrigger"));
        PlayerTag=Scalar(gameObject,"m_TagString");PrefabLayer=Integer(gameObject,"m_Layer");
        if(Controller.Height<=0||Controller.Radius<=0||Controller.SlopeLimit is <0 or >90||Controller.StepOffset<0||Controller.SkinWidth<0||Controller.MinimumMoveDistance<0||Trigger.Height<=0||Trigger.Radius<=0||Trigger.Direction is <0 or >2||PrefabLayer is <0 or >31)throw new InvalidDataException("source_physics_shape");
        // Keep empty slots; compacting this list changes every named layer index.
        string layerSection=tags.Split("  layers:\n",StringSplitOptions.None)[1].Split("  m_SortingLayers:",StringSplitOptions.None)[0];
        string[] layers=layerSection.Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(line=>
            line.StartsWith("  -",StringComparison.Ordinal)?line[3..].Trim():throw new InvalidDataException("source_layer_line")).ToArray();
        if(layers.Length!=32)throw new InvalidDataException("source_layer_count");
        int Layer(string name){int index=Array.IndexOf(layers,name);return index>=0?index:throw new InvalidDataException("source_layer_missing");}
        PlayerLayer=Layer("PlayerLayer");HeroLayer=Layer("MyHeroLayer");WaterLayer=Layer("WaterLayer");
        WalkableMask=(1<<Layer("Default"))|(1<<Layer("RoadLayer")); // AppGame313
        GroundMask=(1<<Layer("Default"))|(1<<Layer("RefractLayer")); // PlayerController2644
        QueriesHitTriggers=Boolean(dynamics,"m_QueriesHitTriggers");QueriesHitBackfaces=Boolean(dynamics,"m_QueriesHitBackfaces");
        byte[] matrix=Convert.FromHexString(Scalar(dynamics,"m_LayerCollisionMatrix"));
        if(matrix.Length!=128)throw new InvalidDataException("source_collision_matrix_extent");
        _collisionRows=new uint[32];for(int i=0;i<32;i++)_collisionRows[i]=System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(matrix.AsSpan(i*4,4));
    }
    public bool LayersCollide(int first,int second)
    {
        if((uint)first>=32||(uint)second>=32)throw new ArgumentOutOfRangeException(nameof(first));
        return (_collisionRows[first]&(1u<<second))!=0;
    }
    public static SourcePlayerPhysicsConfiguration Load(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        return new(Read("characterController.prefab"),Read("TagManager.asset"),Read("DynamicsManager.asset"));
        string Read(string name)
        {
            using var input=new FileStream(Path.Combine(directory,name),FileMode.Open,FileAccess.Read,FileShare.Read);
            long length=input.Length;if(length is <1 or >1048576)throw new InvalidDataException("source_physics_asset_budget");
            byte[] bytes=new byte[(int)length];input.ReadExactly(bytes);if(input.ReadByte()!=-1)throw new InvalidDataException("source_physics_asset_changed");
            // Resource text normalization only; does not affect packets or save/authentication data.
            int start=bytes.AsSpan().StartsWith(new byte[]{239,187,191})?3:0;
            return new UTF8Encoding(false,true).GetString(bytes,start,bytes.Length-start).Replace("\r\n","\n");
        }
    }

    private static string Section(string text,string name)
    {
        string marker="\n"+name+":\n";int start=text.IndexOf(marker,StringComparison.Ordinal);
        if(start<0)throw new InvalidDataException("source_physics_section");start+=marker.Length;
        int end=text.IndexOf("\n--- !u!",start,StringComparison.Ordinal);return end<0?text[start..]:text[start..end];
    }
    private static string Scalar(string text,string key)
    {
        var match=Regex.Match(text,"^  "+Regex.Escape(key)+": ([^\\r\\n]*)$",RegexOptions.Multiline|RegexOptions.CultureInvariant);
        return match.Success?match.Groups[1].Value:throw new InvalidDataException("source_physics_field");
    }
    private static float Number(string text,string key){float value=float.Parse(Scalar(text,key),NumberStyles.Float,CultureInfo.InvariantCulture);return float.IsFinite(value)?value:throw new InvalidDataException("source_physics_nonfinite");}
    private static int Integer(string text,string key)=>int.Parse(Scalar(text,key),NumberStyles.Integer,CultureInfo.InvariantCulture);
    private static bool Boolean(string text,string key)=>Integer(text,key) switch{0=>false,1=>true,_=>throw new InvalidDataException("source_physics_bool")};
    private static Vector3f Vector(string text,string key)
    {
        var match=Regex.Match(Scalar(text,key),"^\\{x: ([^,]+), y: ([^,]+), z: ([^}]+)\\}$",RegexOptions.CultureInvariant);
        if(!match.Success)throw new InvalidDataException("source_physics_vector");
        float F(int n){float value=float.Parse(match.Groups[n].Value,NumberStyles.Float,CultureInfo.InvariantCulture);return float.IsFinite(value)?value:throw new InvalidDataException("source_physics_nonfinite");}
        return new(F(1),F(2),F(3));
    }
}
