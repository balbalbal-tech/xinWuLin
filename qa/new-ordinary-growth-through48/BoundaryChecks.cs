// Focused pure check: actual Envelope and growth DTO sources are compiled separately.
// The exact retained-growth branch/Prefix below are extracted from production and
// checked against their source before running. This is NOT whole Store validation.
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Security.Cryptography;
using System.Diagnostics.CodeAnalysis;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.BusinessHost.OrdinaryGrowth;
namespace Jianxia2.BusinessScripts {
 // Explicit external constant double only; no BusinessScripts/Host assembly is loaded.
 internal static class VerifiedPlayerGrowthEntry { internal const string ModuleSha256="dc04adfbce5b756fa4b98eb692720890d24b947406f09433e22984f07113e6a5"; }
}
namespace Jianxia2.Client.Business { internal static class AdventureEnvelope {
internal static bool Object(JsonElement value, params string[] names)
    {
        if (value.ValueKind != JsonValueKind.Object) return false;
        var expected = names.ToHashSet(StringComparer.Ordinal);
        foreach (var property in value.EnumerateObject()) if (!expected.Remove(property.Name)) return false;
        return expected.Count == 0;
    }
} }
namespace Jianxia2.BusinessHost.OrdinaryCombat {
internal static class FixtureJson {
 // Growth DTOs contain no CombatKnownJson polymorphic types. Match relevant
 // production formatting/unknown-member settings without constructing BusinessStore.
 internal static readonly JsonSerializerOptions Options=new(){WriteIndented=true,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
}
internal sealed class GrowthHolder { internal StoredOrdinaryGrowth? OrdinaryGrowth; }
internal static class GrowthChecks {
internal static T Copy<T>(T value)=>JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value,FixtureJson.Options),FixtureJson.Options)!;
internal static string Hash<T>(T value)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value,FixtureJson.Options))).ToLowerInvariant();
private static void Require([DoesNotReturnIf(false)] bool condition,string code){if(!condition)throw new InvalidDataException("second_lesson_"+code);}
private static void Prefix<T>(IReadOnlyList<T> current,IReadOnlyList<T> before,string code)
    {
        Require(current.Count>=before.Count,code+"_count");
        for(int i=0;i<before.Count;i++)Require(Hash(current[i])==Hash(before[i]),code);
    }
 static bool Retains(StoredOrdinaryGrowth current,StoredOrdinaryGrowth previous) {
  var p=new GrowthHolder{OrdinaryGrowth=current};var old=new GrowthHolder{OrdinaryGrowth=previous};
  try {
if(old.OrdinaryGrowth is{} previousGrowth)
        {
            Require(p.OrdinaryGrowth is not null,"growth_owner_prefix");
            var retained=Copy(p.OrdinaryGrowth);retained.Receipts=Copy(previousGrowth.Receipts);
            // Only the explicit extension at the first level13 receipt may change
            // container policy/version. Never normalize source/module or receipt data.
            if(previousGrowth.PolicyId==OrdinaryGrowth.OrdinaryGrowthPolicy.Id&&previousGrowth.Version==1&&
                previousGrowth.Receipts.Count is >=1 and <=11&&
                p.OrdinaryGrowth.PolicyId==OrdinaryGrowth.OrdinaryGrowthPolicy.ExtendedId&&p.OrdinaryGrowth.Version==2&&
                p.OrdinaryGrowth.Receipts.Count>=12&&p.OrdinaryGrowth.Receipts[11].TargetLevel==13)
            { retained.PolicyId=previousGrowth.PolicyId;retained.Version=previousGrowth.Version; }
            Require(Hash(retained)==Hash(previousGrowth),"growth_owner_prefix");
            Prefix(p.OrdinaryGrowth.Receipts,previousGrowth.Receipts,"growth_receipt_prefix");
        }
   return true;
  } catch(InvalidDataException) { return false; }
 }
 static int count;
 static void Check(bool result,string name){if(!result)throw new Exception(name);count++;Console.WriteLine("PASS "+name);}
 static bool Reply(int version,int level,long? cost,bool can=true,uint character=1,int generation=1,bool pending=false) {
  var state=new OrdinaryGrowthState(character,generation,5,5,level,10000000,50,cost,can,"",pending,pending?1000:0);
  var reply=new OrdinaryGrowthReply{Version=version,RequestId="test",RequestOpcode=OrdinaryGrowthOp.StateRequest,Accepted=true,Saved=true,State=state};
  return OrdinaryGrowthEnvelope.TryReply(new Packet(OrdinaryGrowthOp.Reply,WireJson.Encode(reply)),out _);
 }
 static StoredOrdinaryGrowth History(int count) {
  var h=new StoredOrdinaryGrowth();
  for(int i=0;i<count;i++)h.Receipts.Add(new(){RequestId="r"+i,Generation=1,ExpectedActorRevision=1+2*i,ExpectedPlayerRevision=1+2*i,TargetLevel=i+2,Cost=OrdinaryGrowthPolicy.Costs[i+2],PotentialGain=OrdinaryGrowthPolicy.Potential(i+2),AcceptedUnixMs=10000+2000*i,Timer=new(){Handle=i+1,DueUnixMs=11000+2000*i,Completed=true,CompletedUnixMs=11000+2000*i,CompletedActorRevision=3+2*i,CompletedPlayerRevision=3+2*i}});
  if(count>=12){h.PolicyId=OrdinaryGrowthPolicy.ExtendedId;h.Version=2;}
  return h;
 }
 static int Main(string[] args) {
  if(args.Length!=1)throw new Exception("source root required");
  string real=File.ReadAllText(Path.Combine(args[0],"server-business/Online/OrdinaryCombat/SecondCombatLessonPolicy.History.cs"));
  Check(real.Contains(Branch,StringComparison.Ordinal),"exact production retained branch");
  Check(real.Contains(PrefixSource,StringComparison.Ordinal),"exact production receipt Prefix");
  Check(Reply(1,11,1302),"v1 below cap");Check(Reply(1,12,null,false),"v1 cap readonly");Check(!Reply(1,12,2373),"v1 cannot upgrade12");
  Check(Reply(2,12,2373),"v2 upgrade12 shape");Check(Reply(2,47,363980),"v2 below48 shape");Check(Reply(2,48,null,false),"v2 cap48 readonly");
  Check(!Reply(2,48,1),"v2 cannot upgrade48");Check(!Reply(2,49,null,false),"v2 rejects49");Check(!Reply(3,12,2373),"unknown wire version");
  Check(!Reply(2,12,2373,character:0),"zero character rejected");Check(!Reply(2,12,2373,generation:0),"zero generation rejected");Check(!Reply(2,12,2373,pending:true),"pending cannot upgrade");
  var old=History(11);var current=History(12);Check(Retains(current,old),"v1 to v2 exact prefix");Check(Retains(History(11),old),"unchanged legacy prefix");
  var changed=Copy(current);changed.Receipts[0].Cost++;Check(!Retains(changed,old),"modified old receipt rejected");
  changed=Copy(current);changed.SourceSha256="changed";Check(!Retains(changed,old),"source identity not normalized");
  changed=Copy(current);changed.ModuleSha256="changed";Check(!Retains(changed,old),"module identity not normalized");
  changed=Copy(current);changed.Version=3;Check(!Retains(changed,old),"unknown container version rejected");
  changed=History(11);changed.Version=2;changed.PolicyId=OrdinaryGrowthPolicy.ExtendedId;Check(!Retains(changed,old),"no premature extension");
  Console.WriteLine("Scope: envelope plus extracted retained-prefix only; no Host/Store/migration/native execution. checks="+count);return 0;
 }
 static readonly string Branch = """
if(old.OrdinaryGrowth is{} previousGrowth)
        {
            Require(p.OrdinaryGrowth is not null,"growth_owner_prefix");
            var retained=Copy(p.OrdinaryGrowth);retained.Receipts=Copy(previousGrowth.Receipts);
            // Only the explicit extension at the first level13 receipt may change
            // container policy/version. Never normalize source/module or receipt data.
            if(previousGrowth.PolicyId==OrdinaryGrowth.OrdinaryGrowthPolicy.Id&&previousGrowth.Version==1&&
                previousGrowth.Receipts.Count is >=1 and <=11&&
                p.OrdinaryGrowth.PolicyId==OrdinaryGrowth.OrdinaryGrowthPolicy.ExtendedId&&p.OrdinaryGrowth.Version==2&&
                p.OrdinaryGrowth.Receipts.Count>=12&&p.OrdinaryGrowth.Receipts[11].TargetLevel==13)
            { retained.PolicyId=previousGrowth.PolicyId;retained.Version=previousGrowth.Version; }
            Require(Hash(retained)==Hash(previousGrowth),"growth_owner_prefix");
            Prefix(p.OrdinaryGrowth.Receipts,previousGrowth.Receipts,"growth_receipt_prefix");
        }
""";
 static readonly string PrefixSource = """
private static void Prefix<T>(IReadOnlyList<T> current,IReadOnlyList<T> before,string code)
    {
        Require(current.Count>=before.Count,code+"_count");
        for(int i=0;i<before.Count;i++)Require(Hash(current[i])==Hash(before[i]),code);
    }
""";
}
}
