using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;

static class Program
{
    static int passed;
    static void Check(bool value){if(!value)throw new Exception("assertion");passed++;}
    static void Reject(Action action)
    {try{action();}catch(ArgumentException){passed++;return;}throw new Exception("expected rejection");}
    static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    static void Main()
    {
        var (config,evidence)=SyntheticVisualFixture.Fixture();
        string[] cells=Enumerable.Repeat("",54).ToArray();cells[0]="synthetic-only";cells[1]="6";
        byte[] tableBytes=Encoding.ASCII.GetBytes(string.Join('\t',cells));string row=Sha(tableBytes);
        var table=SourceSpawnFileDigest.Capture("\\settings\\npcs.txt",tableBytes);
        foreach(var j in new[]{config,evidence})j["pins"]!["templateTableSha256"]=table.Sha256;
        foreach(var j in new[]{config["mappings"]![0]!["source"]!,evidence["sourceTemplates"]![0]!})
        {j["templateTableSha256"]=table.Sha256;j["templateRowSha256"]=row;}
        var visuals=SyntheticVisualFixture.Load(config,evidence);
        var regionBytes=new byte[144];
        void U(int at,uint value)=>BinaryPrimitives.WriteUInt32LittleEndian(regionBytes.AsSpan(at,4),value);
        U(0,6);U(20,0);U(24,92);U(52,1);
        Encoding.ASCII.GetBytes("synthetic-only").CopyTo(regionBytes,64);
        Encoding.ASCII.GetBytes("record name").CopyTo(regionBytes,96);U(128,512);U(132,1024);
        var region=SourceSpawnFileDigest.Capture("\\maps\\synthetic\\v_001\\001_Region_S.dat",regionBytes);
        var map=new SourceSpawnMapIdentity(new string('a',40),100,"synthetic",[table,region]);
        var template=SourceFixedTemplate.Create(map,table,2,row,1,cells,visuals);
        Check(template.SourceKind==6&&template.SourceHp is null&&template.SourceLevel is null);
        var plan=SourceTypedFixedPlan.Read(template,region,regionBytes,0,1,1,new(0,0,2,2));
        Check(plan.DisplayName=="record name"&&plan.Native==new SourceNativePoint(512,1024));
        Check(plan.OriginIdentitySha256.Length==64&&plan.RecordOffset==64);
        var policy=new NewFixedNoncombatPolicy(NewFixedNoncombatPolicy.Profile,1,1,[6],"Synthetic noncombat engine placeholders, not source attributes.");
        var projection=NewSourceSpawnDisplayProjection.ExplicitAffine("NEW-synthetic",100,25,new(512,1024),10,20,.32,-.16);
        var admission=SourceFixedAdmission.Require(plan,policy,projection,new string('b',64),_=>true);
        Check(admission.Display==new NewSourceDisplayPoint(10,20)&&admission.Policy.InternalKind==0&&template.SourceKind==6);
        Reject(()=>SourceFixedAdmission.Require(plan,policy,projection,new string('b',64),_=>false));
        Reject(()=>new NewFixedNoncombatPolicy("",1,1,[6],"bad"));
        Reject(()=>new NewFixedNoncombatPolicy(NewFixedNoncombatPolicy.Profile,0,1,[6],"bad"));
        Reject(()=>new NewFixedNoncombatPolicy(NewFixedNoncombatPolicy.Profile,1,0,[6],"bad"));
        Reject(()=>new NewFixedNoncombatPolicy(NewFixedNoncombatPolicy.Profile,1,1,[6,6],"bad"));
        Reject(()=>SourceFixedAdmission.Require(plan,new(NewFixedNoncombatPolicy.Profile,1,1,[0],"wrong kind"),projection,new string('b',64),_=>true));
        Reject(()=>SourceFixedAdmission.Require(plan,policy,NewSourceSpawnDisplayProjection.Unsupported("NEW-none",100,25),new string('b',64),_=>true));
        Reject(()=>SourceTypedFixedPlan.Read(template,region,regionBytes,1,1,1,new(0,0,2,2)));
        Reject(()=>SourceTypedFixedPlan.Read(template,region,regionBytes,0,0,0,new(0,0,2,2)));
        regionBytes[64]^=1;Reject(()=>SourceTypedFixedPlan.Read(template,region,regionBytes,0,1,1,new(0,0,2,2)));
        Console.WriteLine($"PASS {passed} synthetic typed-fixed cases; native lease and game not executed.");
    }
}
