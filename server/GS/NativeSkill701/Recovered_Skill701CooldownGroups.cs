using System.Security.Cryptography;
using System.Text;
using Recovered.GS.Configuration;
namespace Jianxia2.Server.GS.NativeSkill701;

public sealed record NewOriginalCooldownGroupRow(int Key,int[] Members);
public sealed record NewOriginalCooldownRawGroup(int Index,int[] RawIds,int?[] KnownNormalizedIds);
public sealed record NewOriginal701CooldownGroups(int ProducedGroups,int? RejectedGroup,int? RejectedId,uint BoundaryPc,
    int Normalized701,NewOriginalCooldownGroupRow[] Installed,NewOriginalCooldownRawGroup[] RawAudit);
public readonly record struct NewOriginal701GroupQuery(bool Supported,uint BoundaryPc,int? NormalizedId,int? Value);

/// <summary>Original map168 and SkillCDShare loop slice over the CURRENT finite metadata.
/// NEW owned managed maps/vectors; no full SkillManager/bootstrap or original RB tree ABI.
/// Missing metadata stops the original CD loop before that group's first write.</summary>
internal sealed class Recovered_Skill701CooldownGroups
{
    internal const string RawSha256="601b729f443319894a32cabcb0b03d738946fff53bc1ce6380190744017b2c2a";
    private readonly Recovered_Skill701ManagerInputs inputs;
    private readonly Dictionary<int,int> roots168=[];
    private readonly Dictionary<int,List<int>> groups2B8=[];
    private readonly int[][] rawGroups;
    private readonly int produced;
    private readonly int? rejectedGroup,rejectedId;
    private readonly uint boundary;
    private bool released;
    internal Recovered_Skill701CooldownGroups(Recovered_Skill701ManagerInputs inputs)
    {
        this.inputs=inputs;
        using var stream=typeof(Recovered_Skill701CooldownGroups).Assembly.GetManifestResourceStream("OriginalSkillMutex.ini")
            ??throw new InvalidDataException("Original skill_mutex.ini missing.");
        using var memory=new MemoryStream();stream.CopyTo(memory);byte[] raw=memory.ToArray();
        if(raw.Length!=2175||Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant()!=RawSha256)
            throw new InvalidDataException("Original skill_mutex.ini bytes differ.");
        var ini=new KIniFile(raw);
        //Independent read-only audit of ALL pinned groups. These reads are not claimed
        //as the runtime loader's call trace after its first invalid metadata ID.
        var audit=new List<int[]>();
        for(int i=0;i<=25;i++)
        {
            int[] row=ReadGroup(ini,i);if(row.Length==0)break;audit.Add(row);
        }
        if(audit.Count!=25||ReadGroup(ini,25).Length!=0)throw new InvalidDataException("Pinned contiguous group domain changed.");
        rawGroups=audit.ToArray();
        ProduceMap168();
        //6c32d9 clear +2B8. No other original section writes this map.
        groups2B8.Clear();
        for(int i=0;;i++)
        {
            int[] row=ReadGroup(ini,i); //6c3640/6c36b2, max16
            if(row.Length==0){boundary=0x6c398a;break;}
            int bad=Array.FindIndex(row,id=>inputs.Find(id)<0); //6c36e2 ->5d740e, actual ID map
            if(bad>=0){rejectedGroup=i;rejectedId=row[bad];boundary=0x6c398d;break;} //6c373e
            int[] normalized=new int[row.Length];
            for(int j=0;j<row.Length;j++)
            {
                if(inputs.ReadOriginalType(row[j])==10)
                    throw new NotSupportedException("Original type10 map198 is not restored; no inferred group admission.");
                normalized[j]=roots168.GetValueOrDefault(row[j]); //6c37be ->6166da, missing returns0
            }
            for(int j=0;j<normalized.Length;j++)for(int k=0;k<normalized.Length;k++)
            {
                if(normalized[j]==normalized[k])continue; //6c3814
                if(!groups2B8.TryGetValue(normalized[j],out var list))groups2B8.Add(normalized[j],list=[]); //6c3842
                if(!list.Contains(normalized[k]))list.Add(normalized[k]); //6c38de find,6c3956 push_back
            }
            produced++;
        }
    }
    private void ProduceMap168()
    {
        KTabFile table=Recovered_Skill701Loader.NewCanonicalInput;
        int idColumn=table.Recovered_FindColumn("ID"u8),typeColumn=table.Recovered_FindColumn("Type"u8);
        int sub1=table.Recovered_FindColumn("SubSkill1ID"u8),sub2=table.Recovered_FindColumn("SubSkill2ID"u8);
        for(int row=2;row<=table.Recovered_RowCount;row++)
        {
            int id=table.Recovered_GetInteger(row,idColumn,-1).Value;
            int type=table.Recovered_GetInteger(row,typeColumn,-2).Value%100;
            if(id<=0||id>0xffff||type< -1||type>50)continue; //same6bf01f..4a admission, not final duplicate index order
            roots168.TryAdd(id,id); //6bf519/6bf543/6bf54e: preserve an existing parent
            foreach(int column in new[]{sub1,sub2})
            {
                int sub=table.Recovered_GetInteger(row,column,0).Value; //6bf598/6bf5e2
                if(sub!=0&&(!roots168.TryGetValue(sub,out int prior)||prior==sub))roots168[sub]=id; //6bf678..70d /6bf798..82d
            }
        }
    }
    private static int[] ReadGroup(KIniFile ini,int index)
    {
        byte[] key=Encoding.ASCII.GetBytes("SkillSet"+index.ToString(System.Globalization.CultureInfo.InvariantCulture));
        //f58aae invokes f57c12(cap256): same recovered section/key hash, no default.
        var value=ini.Recovered_GetString("SkillCDShare"u8,key,null,256);
        if(value.Status==0)return [];
        byte[] b=value.Recovered_CopyBytes();
        if(b.Any(x=>x>=128))throw new NotSupportedException("Unknown original locale-dependent integer bytes.");
        int position=0;var result=new List<int>(16);
        bool Space(byte c)=>c is 9 or 10 or 11 or 12 or 13 or 32;
        while(result.Count<16)
        {
            while(position<b.Length&&Space(b[position]))position++;
            bool negative=position<b.Length&&b[position]==45;
            if(negative){position++;while(position<b.Length&&Space(b[position]))position++;}
            bool digits=false;int number=0;
            while(position<b.Length&&b[position]>=48&&b[position]<=57)
            {digits=true;number=unchecked(number*10+b[position]-48);position++;} //f62010..35 exact int32 wrap
            result.Add(digits?(negative?unchecked(-number):number):0); //f62083..95 default0
            if(result.Count==16)break;
            while(position<b.Length&&Space(b[position]))position++;
            if(position>=b.Length||b[position]!=44)break; //f6209a consumes only comma
            position++;
        }
        return result.ToArray();
    }
    internal NewOriginal701GroupQuery Query701(int id,int index)
    {
        Live();if(id!=701)return new(false,0x6c3e76,null,null); //NEW bounded API
        if(inputs.Find(id)<0||index<0)return new(true,0x6c3eb4,null,0); //5d740e /6c3ea2
        if(inputs.ReadOriginalType(id)==10)return new(false,0x6c3ee5,null,null);
        int normalized=roots168.GetValueOrDefault(id); //6c3efb
        if(!groups2B8.TryGetValue(normalized,out var list))return new(true,0x6c3f4e,normalized,0);
        if(list.Count<=index)return new(true,0x6c3f81,normalized,0);
        return new(true,0x6c3fae,normalized,list[index]);
    }
    internal NewOriginal701CooldownGroups Observe()
    {
        Live();return new(produced,rejectedGroup,rejectedId,boundary,roots168.GetValueOrDefault(701),
            groups2B8.OrderBy(x=>x.Key).Select(x=>new NewOriginalCooldownGroupRow(x.Key,x.Value.ToArray())).ToArray(),
            rawGroups.Select((ids,index)=>new NewOriginalCooldownRawGroup(index,(int[])ids.Clone(),ids.Select(id=>
                inputs.Find(id)>=0&&inputs.ReadOriginalType(id)!=10&&roots168.TryGetValue(id,out int root)?(int?)root:null).ToArray())).ToArray());
    }
    private void Live(){if(released)throw new ObjectDisposedException(nameof(Recovered_Skill701CooldownGroups));}
    internal void Release(){roots168.Clear();groups2B8.Clear();released=true;}
}
public sealed partial class NewOwnedSkill701Cache
{
    private Recovered_Skill701CooldownGroups? newCooldownGroups;
    public void NewInitializeOriginal701CooldownGroups()
    {lock(gate){RequireHeld();if(newCooldownGroups is not null)throw new InvalidOperationException("Explicit group producer is one-shot.");newCooldownGroups=new(inputs);}}
    public NewOriginal701CooldownGroups? NewInspectOriginal701CooldownGroups()
    {lock(gate){RequireHeld();return newCooldownGroups?.Observe();}}
    public NewOriginal701GroupQuery NewQueryOriginal701CooldownGroup(int id,int index)
    {lock(gate){RequireHeld();return newCooldownGroups?.Query701(id,index)??new(false,0x6c3e76,null,null);}}
}
