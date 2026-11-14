using Jianxia2.BusinessHost.Adventure;
using System.Text.Json;
static class Program
{
    static void Need(bool value,string label) { if(!value)throw new Exception(label); Console.WriteLine(label); }
    static void Reject(Action action,string label) { try{action();}catch(InvalidDataException){Need(true,label);return;}throw new Exception(label); }
    static (StoredAdventurePlayer,StoredAdventureCreation) Fresh(OrdinaryRestCreationIntent? intent,string gender="male")
    {
        var p=AdventureInitialPolicy.NewPlayer(7,DateTimeOffset.UnixEpoch.AddSeconds(1),gender=="male"?1011u:10212u,gender);
        var r=new StoredAdventureCreation{Account="owner",NonceSha256=new string('a',64),Name="player",CharacterId=p.CharacterId,CharacterGeneration=p.CharacterGeneration,
            AppearanceId=p.AppearanceId,Gender=p.Gender,PolicyId=p.PolicyId,PolicySha256=p.PolicySha256,CreatedUtc=p.CreatedUtc,
            RequestSha256=OrdinaryRestCreationPolicy.RequestDigest("player",p.AppearanceId,p.Gender,p.PolicyId,p.PolicyVersion,intent)};
        return(p,r);
    }
    static void Main()
    {
        var intent=new OrdinaryRestCreationIntent(OrdinaryRestCreationPolicy.Id,1,OrdinaryRestCreationPolicy.Sha256);
        var (old,oldReceipt)=Fresh(null);
        Need(OrdinaryRestCreationPolicy.PairValid(old,oldReceipt)&&old.RestCreation is null,"legacy uncrafted remains unmarked");
        Need(oldReceipt.RequestSha256==AdventureInitialPolicy.RequestDigest("player",1011,"male"),"legacy digest unchanged");
        Need(!JsonSerializer.Serialize(old).Contains("RestCreation")&&!JsonSerializer.Serialize(oldReceipt).Contains("RestCreation"),"legacy JSON omits new field");
        Need(OrdinaryRestCreationPolicy.ReplayMatches(oldReceipt,oldReceipt.RequestSha256,null),"legacy replay preserved");
        var(p,r)=Fresh(intent);OrdinaryRestCreationPolicy.BindFresh(p,r,intent);
        Need(OrdinaryRestCreationPolicy.PairValid(p,r)&&AdventureInitialPolicy.ProfileValid(p),"fresh matching pair retains original profile");
        Need(!OrdinaryRestCreationPolicy.ReplayMatches(oldReceipt,r.RequestSha256,intent)&&!OrdinaryRestCreationPolicy.ReplayMatches(r,oldReceipt.RequestSha256,null),"old-new nonce intents conflict both ways");
        Need(OrdinaryRestCreationPolicy.ReplayMatches(r,r.RequestSha256,intent),"new replay exact intent");
        Reject(()=>OrdinaryRestCreationPolicy.BindFresh(p,r,intent),"cannot stamp twice");
        p.RestCreation=p.RestCreation! with {Generation=2};Need(!OrdinaryRestCreationPolicy.PairValid(p,r),"mismatched pair generation rejected");p.RestCreation=r.RestCreation;
        var wire=JsonSerializer.Serialize(r.RestCreation);var copy=JsonSerializer.Deserialize<OrdinaryRestCreationManifest>(wire);
        Need(copy==r.RestCreation,"strict manifest roundtrip");
        try {JsonSerializer.Deserialize<OrdinaryRestCreationManifest>(wire.Replace("\"Generation\":1,",""));throw new Exception("missing field accepted");}
        catch(JsonException){Need(true,"missing required generation rejected");}
        var(moved,movedR)=Fresh(intent);moved.Revision=2;Reject(()=>OrdinaryRestCreationPolicy.BindFresh(moved,movedR,intent),"nonfresh revision rejected");
        var(female,femaleR)=Fresh(intent,"female");OrdinaryRestCreationPolicy.BindFresh(female,femaleR,intent);Need(OrdinaryRestCreationPolicy.PairValid(female,femaleR),"existing female policy pair exact");
        female.RestCreation=null;Need(!OrdinaryRestCreationPolicy.PairValid(female,femaleR),"one-sided marker rejected");
        Reject(()=>OrdinaryRestCreationPolicy.RequestDigest("player",1011,"male",AdventureInitialPolicy.Id,1,intent with{Version=2}),"unknown manifest rejected");
        Need(p.OrdinaryCrafting is null,"pair creation never adopts crafting or grants rest");
    }
}
