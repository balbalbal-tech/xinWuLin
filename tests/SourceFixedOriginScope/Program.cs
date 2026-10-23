using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;

// Every record, asset pin and UID here is synthetic test data, never deployment evidence.
static class Program
{
    static int passed;
    static string H(int n=64)=>new('a',n);
    static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    static byte[] Bytes(JsonObject o)=>JsonSerializer.SerializeToUtf8Bytes(o);
    static void Check(bool ok,string label){if(!ok)throw new Exception(label);passed++;}
    static void Reject(Action action,string label)
    {try{action();}catch(Exception e) when(e is InvalidDataException or ArgumentException){passed++;return;}throw new Exception("expected rejection: "+label);}
    sealed record Fixture(JsonObject Config,JsonObject Evidence,JsonObject LegacyConfig,JsonObject LegacyEvidence,
        SourceSpawnMapIdentity Map,SourceSpawnFileDigest Table,SourceSpawnFileDigest Region,byte[] RegionBytes,string[] Cells,
        SourceTypedFixedPlan[] Original);
    static Fixture Make()
    {
        var(c,e)=SyntheticVisualFixture.Fixture();string[] cells=Enumerable.Repeat("",54).ToArray();cells[0]="synthetic-only";cells[1]="6";cells[10]="synthetic";
        byte[] tb=Encoding.ASCII.GetBytes(string.Join('\t',cells));var table=SourceSpawnFileDigest.Capture("\\settings\\npcs.txt",tb);
        foreach(var j in new[]{c,e})j["pins"]!["templateTableSha256"]=table.Sha256;
        foreach(var j in new[]{c["mappings"]![0]!["source"]!,e["sourceTemplates"]![0]!})
        {j["templateTableSha256"]=table.Sha256;j["templateRowSha256"]=Sha(tb);}
        var legacy= SyntheticVisualFixture.Load(c,e);var lc=c.DeepClone().AsObject();var le=e.DeepClone().AsObject();
        var rb=new byte[304];void U(int at,uint value)=>BinaryPrimitives.WriteUInt32LittleEndian(rb.AsSpan(at,4),value);
        U(0,6);U(20,0);U(24,252);U(52,3);
        for(int i=0;i<3;i++){int at=64+80*i;Encoding.ASCII.GetBytes(cells[0]).CopyTo(rb,at);Encoding.ASCII.GetBytes("record-"+i).CopyTo(rb,at+32);U(at+64,(uint)(512+i));U(at+68,1024);}
        var region=SourceSpawnFileDigest.Capture("\\maps\\synthetic\\v_001\\001_Region_S.dat",rb);
        var map=new SourceSpawnMapIdentity(H(40),100,"synthetic",[table,region]);
        var t=SourceFixedTemplate.Create(map,table,2,Sha(tb),1,cells,legacy);
        var original=Enumerable.Range(0,3).Select(i=>SourceTypedFixedPlan.Read(t,region,rb,i,1,1,new(0,0,2,2))).ToArray();
        c["clientPlaceholder"]=null;c["schemaVersion"]=3;e["schemaVersion"]=3;c["matchingPolicy"]="explicit-fixed-origin-identity-only";
        var second=e["clientDescriptors"]![0]!.DeepClone().AsObject();second["descriptorId"]="second-descriptor";second["prototypeId"]=2;second["modelId"]=2;
        e["clientDescriptors"]!.AsArray().Add(second);e["fixedOrigins"]=new JsonArray();var mappings=new JsonArray();
        for(int i=0;i<2;i++)
        {
            var p=original[i];e["fixedOrigins"]!.AsArray().Add(new JsonObject{
                ["source"]=e["sourceTemplates"]![0]!.DeepClone(),["sourceInventorySha256"]=map.IdentitySha256,
                ["regionVirtualPath"]=region.VirtualPath,["regionSha256"]=region.Sha256,["recordIndex"]=i,["recordOffset"]=p.RecordOffset,
                ["recordSha256"]=p.RecordSha256,["originIdentitySha256"]=p.OriginIdentitySha256,["associationKind"]="uniqueSameMapName",
                ["clientMapId"]=25,["clientPrototypeId"]=i+1,["clientModelId"]=i+1,["clientSpawnIds"]=new JsonArray(i+100)});
            var target=c["mappings"]![0]!["client"]!.DeepClone().AsObject();if(i==1){target["descriptorId"]="second-descriptor";target["prototypeId"]=2;target["modelId"]=2;}
            mappings.Add(new JsonObject{["source"]=e["sourceTemplates"]![0]!.DeepClone(),["client"]=target,["originIdentities"]=new JsonArray(p.OriginIdentitySha256)});
        }
        c["mappings"]=mappings;return new(c,e,lc,le,map,table,region,rb,cells,original);
    }
    static SourceVisualCatalog Load(Fixture f)
    {var e=Bytes(f.Evidence);f.Config["evidenceSha256"]=Sha(e);return SourceVisualCatalog.LoadForFixedPopulation(Bytes(f.Config),e,Sha(e));}
    static SourceTypedFixedPlan[] Plans(Fixture f,SourceVisualCatalog cat)
    {
        var t=SourceFixedTemplate.Create(f.Map,f.Table,2,f.Table.Sha256,1,f.Cells,cat);
        return Enumerable.Range(0,3).Select(i=>SourceTypedFixedPlan.Read(t,f.Region,f.RegionBytes,i,1,1,new(0,0,2,2))).ToArray();
    }
    static SourceFixedPublicContract Contract(Fixture f,SourceVisualCatalog cat,SourceTypedFixedPlan[] plans)
    {
        var id=new SourceFixedIdentity(2,SourceFixedWire.PresentationProfile,f.Map.IdentitySha256,H(),cat.ConfigurationSha256,H(),H(),H());
        return new(id,plans.Take(2).Select((p,i)=>new SourceFixedWireTemplate(i,p.Template.IdentitySha256,1,
            p.Template.PresentationDescriptor!.DescriptorId,p.Template.PresentationDescriptor.PrototypeId,p.Template.PresentationDescriptor.ModelId,
            6,null,null,new(SourceFixedWire.InitializationProfile,1,1,0,0),p.Template.VisualBindingKind,
            p.Template.MappedVisualIdentitySha256,p.Template.PresentationFallbackPolicy?.IdentitySha256)).ToArray());
    }
    static SourceFixedWireInstance Instance(SourceTypedFixedPlan p,int i)=>new(i,(uint)(90000+i),i,1,SourceFixedWire.FixedOriginKind,
        p.OriginIdentitySha256,p.Region.VirtualPath,p.Region.Sha256,p.RecordIndex,p.RecordOffset,p.RecordSha256,p.DisplayName,
        p.Native.X,p.Native.Y,10+i,0,20,0);
    static void Main()
    {
        var f=Make();var cat=Load(f);var plans=Plans(f,cat);
        Check(cat.IsFixedOriginsV3&&cat.Bindings.Count==2,"two groups same source");
        var source=cat.Bindings[0].Source.Identity;
        Check(!cat.TryResolve(source,out _),"old template resolver cannot see origin scopes");
        Check(plans.All(p=>p.Template.Visual is null),"unbound records remain unready");
        for(int i=0;i<2;i++)
        {
            Check(cat.TryResolveFixedOrigin(source,f.Map.IdentitySha256,plans[i].OriginIdentitySha256,out var binding),"resolve exact record");
            plans[i]=plans[i].BindFixedOriginVisual(binding!);
            Check(plans[i].OriginIdentitySha256==f.Original[i].OriginIdentitySha256&&plans[i].Native==f.Original[i].Native&&
                plans[i].ScriptRawHex==f.Original[i].ScriptRawHex&&plans[i].DisplayName==f.Original[i].DisplayName,"source facts preserved");
            Check(plans[i].Template.SourceHp is null&&plans[i].Template.SourceLevel is null,"unknown source attributes preserved");
        }
        Check(plans[0].Template.IdentitySha256!=plans[1].Template.IdentitySha256,"same source different scope distinct identities");
        Check(!cat.TryResolveFixedOrigin(source,f.Map.IdentitySha256,plans[2].OriginIdentitySha256,out _),"unlisted no fallback");
        Reject(()=>plans[2].BindFixedOriginVisual(cat.Bindings[0]),"cannot bind another record");
        cat.RequireFixedOriginsConsumed(100,f.Map.IdentitySha256,plans.Take(2).Select(p=>p.OriginIdentitySha256).ToHashSet());passed++;
        Reject(()=>cat.RequireFixedOriginsConsumed(100,f.Map.IdentitySha256,new HashSet<string>()),"dangling origins");
        Reject(()=>cat.RequireFixedOriginsConsumed(101,f.Map.IdentitySha256,plans.Select(p=>p.OriginIdentitySha256).ToHashSet()),"wrong source map");
        var contract=Contract(f,cat,plans);SourceFixedWire.ValidatePublicContract(contract);
        var decoded=SourceFixedWire.Decode<SourceFixedPublicContract>(SourceFixedWire.Encode(contract));
        Check(decoded.Templates.SequenceEqual(contract.Templates)&&decoded.Identity==contract.Identity,"public contract roundtrip two scoped templates");
        var client=new SourceFixedClientConfiguration(decoded,cat);var instance=InstGuid.Create(7,25,1);
        client.RequireOrigin(Instance(plans[0],0));client.RequireOrigin(Instance(plans[1],1));passed+=2;
        Reject(()=>client.RequireOrigin(Instance(plans[0],0) with {TemplateOrdinal=1}),"same source wrong descriptor scope");
        Reject(()=>client.RequireOrigin(Instance(plans[2],0)),"unlisted wire origin");
        Reject(()=>new SourceFixedClientConfiguration(contract with {Templates=[contract.Templates[0] with {FixedTemplateIdentitySha256=H()}]},cat),"arbitrary template hash");
        Reject(()=>new SourceFixedClientConfiguration(contract with {Identity=contract.Identity with {SourceInventorySha256=H()}},cat),"inventory mismatch");
        var ebytes=Bytes(f.Evidence);Reject(()=>SourceVisualCatalog.Load(Bytes(f.Config),ebytes,Sha(ebytes)),"generic loader rejects v3");
        Reject(()=>SourceVisualCatalog.LoadForFixedWorldV2(Bytes(f.Config),ebytes,Sha(ebytes)),"dynamic fixedworld loader rejects v3");
        var legacy=SourceVisualCatalog.Load(Bytes(f.LegacyConfig),Bytes(f.LegacyEvidence),Sha(Bytes(f.LegacyEvidence)));
        var fixedLegacy=SourceVisualCatalog.LoadForFixedPopulation(Bytes(f.LegacyConfig),Bytes(f.LegacyEvidence),Sha(Bytes(f.LegacyEvidence)));
        Check(!fixedLegacy.IsFixedOriginsV3&&legacy.ConfigurationSha256==fixedLegacy.ConfigurationSha256,"legacy fixed loader identical config digest");
        var oldTemplate=SourceFixedTemplate.Create(f.Map,f.Table,2,f.Table.Sha256,1,f.Cells,fixedLegacy);
        Check(oldTemplate.IdentitySha256==f.Original[0].Template.IdentitySha256,"legacy template identity unchanged");
        Check(!JsonSerializer.Serialize(fixedLegacy.Bindings[0]).Contains("FixedScope"),"null scope omitted");
        void Mutate(string name,Action<JsonObject,JsonObject> mutate){var q=Make();mutate(q.Config,q.Evidence);Reject(()=>Load(q),name);}
        Mutate("unknown scope field",(c,e)=>e["fixedOrigins"]![0]!["unknown"]=true);
        Mutate("wrong origin hash",(c,e)=>e["fixedOrigins"]![0]!["originIdentitySha256"]=H());
        foreach(string field in new[]{"regionSha256","recordSha256","sourceInventorySha256"})
            Mutate("changed "+field,(c,e)=>e["fixedOrigins"]![0]![field]=H());
        foreach(string field in new[]{"recordIndex","recordOffset"})Mutate("changed "+field,(c,e)=>e["fixedOrigins"]![0]![field]=9);
        Mutate("traversal",(c,e)=>e["fixedOrigins"]![0]!["regionVirtualPath"]="\\maps\\..\\bad");
        Mutate("duplicate proof",(c,e)=>e["fixedOrigins"]!.AsArray().Add(e["fixedOrigins"]![0]!.DeepClone()));
        Mutate("overlapping scope",(c,e)=>c["mappings"]![1]!["originIdentities"]![0]=c["mappings"]![0]!["originIdentities"]![0]!.DeepClone());
        Mutate("unconsumed declaration",(c,e)=>c["mappings"]!.AsArray().RemoveAt(1));
        Mutate("target wrong map",(c,e)=>e["fixedOrigins"]![0]!["clientMapId"]=8);
        Mutate("target wrong model",(c,e)=>e["fixedOrigins"]![0]!["clientModelId"]=9);
        Mutate("unknown policy",(c,e)=>e["fixedOrigins"]![0]!["associationKind"]="automatic-name-match");
        Mutate("duplicate client spawn",(c,e)=>e["fixedOrigins"]![0]!["clientSpawnIds"]=new JsonArray(1,1));
        Mutate("missing evidence",(c,e)=>e.Remove("fixedOrigins"));
        Mutate("mixed old schema",(c,e)=>c["schemaVersion"]=2);
        Mutate("old matching policy",(c,e)=>c["matchingPolicy"]="explicit-source-identity-only");
        var fallback=Make();fallback.Evidence["fixedOrigins"]=new JsonArray();fallback.Config["mappings"]=new JsonArray();
        fallback.Config["missingMappingPolicy"]="client-placeholder-only";
        fallback.Config["clientPlaceholder"]=new JsonObject{["profile"]=SourceFixedPlaceholderPolicy.Profile,
            ["sourceInventorySha256"]=fallback.Map.IdentitySha256,["sourceGsMapId"]=100,
            ["descriptorId"]=fallback.Evidence["clientDescriptors"]![0]!["descriptorId"]!.DeepClone(),["mobileMapId"]=25,
            ["reason"]="Synthetic unified presentation only, no gameplay permission"};
        var fc=Load(fallback);var fps=Plans(fallback,fc);var fw=Contract(fallback,fc,fps);fw=fw with {Templates=[fw.Templates[0]]};
        var fclient=new SourceFixedClientConfiguration(fw,fc);
        Check(fps.All(p=>p.Template.Visual is null&&p.Template.PresentationDescriptor is not null),"explicit null mapping has independent presentation");
        fclient.RequireOrigin(Instance(fps[0],0));passed++;
        Check(fps[0].OriginIdentitySha256==f.Original[0].OriginIdentitySha256,"presentation change retains source origin");
        Check(fps[0].Template.IdentitySha256!=plans[0].Template.IdentitySha256,"real mapping replacement changes presentation template identity");
        Reject(()=>SourceFixedWire.ValidatePublicContract(fw with {Identity=fw.Identity with {Version=1,Profile=SourceFixedWire.Profile}}),"legacy rejects presentation fields");
        Reject(()=>SourceFixedWire.ValidatePublicContract(fw with {Templates=[fw.Templates[0] with {MappedVisualIdentitySha256=H()}]}),"placeholder cannot claim source mapping");
        Reject(()=>new SourceFixedClientConfiguration(fw with {Templates=[fw.Templates[0] with {FallbackPolicySha256=H()}]},fc),"wrong fallback pin");
        var broken=fallback.Config.DeepClone().AsObject();broken["clientPlaceholder"]!["descriptorId"]="missing";
        Reject(()=>SourceVisualCatalog.LoadForFixedPopulation(Bytes(broken),Bytes(fallback.Evidence),Sha(Bytes(fallback.Evidence))),"configured missing resource never fallback");
        var mixed=Make();mixed.Config["missingMappingPolicy"]="client-placeholder-only";
        mixed.Config["clientPlaceholder"]=fallback.Config["clientPlaceholder"]!.DeepClone();
        var mc=Load(mixed);var mp=Plans(mixed,mc);var mw=Contract(mixed,mc,mp);mw=mw with {Templates=[mw.Templates[0]]};
        var mclient=new SourceFixedClientConfiguration(mw,mc);
        Reject(()=>mclient.RequireOrigin(Instance(mp[0],0)),"configured origin cannot downgrade to placeholder");
        mclient.RequireOrigin(Instance(mp[2],0));passed++;
        var displayPolicy=new NewFixedNoncombatPolicy(NewFixedNoncombatPolicy.Profile,1,1,[6],"synthetic noncombat fixture");
        var projection=NewSourceSpawnDisplayProjection.ExplicitAffine("NEW-synthetic",100,25,new(512,1024),10,20,.32,-.16);
        Reject(()=>SourceFixedAdmission.Require(mp[0],displayPolicy,projection,H(),_=>true),"public admission cannot use unbound configured origin fallback");
        Check(mc.TryResolveFixedOrigin(source,mixed.Map.IdentitySha256,mp[0].OriginIdentitySha256,out var explicitBinding),"actual mapped admission binding lookup");
        var explicitlyBound=mp[0].BindFixedOriginVisual(explicitBinding!);
        Check(SourceFixedAdmission.Require(explicitlyBound,displayPolicy,projection,H(),_=>true).Plan==explicitlyBound,"bound mapped origin admitted");
        Check(SourceFixedAdmission.Require(mp[2],displayPolicy,projection,H(),_=>true).Plan==mp[2],"genuinely unmapped origin admitted with placeholder");
        Reject(()=>mp[2].BindFixedOriginVisual(explicitBinding!),"unmapped origin cannot borrow other configured binding");
        var mixedBad=mixed.Config.DeepClone().AsObject();mixedBad["mappings"]![0]!["client"]!["modelId"]=99;
        Reject(()=>SourceVisualCatalog.LoadForFixedPopulation(Bytes(mixedBad),Bytes(mixed.Evidence),Sha(Bytes(mixed.Evidence))),"broken explicit binding cannot hide behind fallback");
        var legacyWire=fw with {Identity=fw.Identity with {Version=1,Profile=SourceFixedWire.Profile},Templates=fw.Templates.Select(t=>t with {VisualBindingKind=null,MappedVisualIdentitySha256=null,FallbackPolicySha256=null}).ToArray()};
        SourceFixedWire.ValidatePublicContract(legacyWire);
        string legacyJson=Encoding.UTF8.GetString(SourceFixedWire.Encode(legacyWire));
        Check(!legacyJson.Contains("visualBindingKind")&&!legacyJson.Contains("mappedVisualIdentitySha256")&&!legacyJson.Contains("fallbackPolicySha256"),"legacy optional fields omitted");
        // Golden bytes/digest generated by exact pre-change production blob 176362bd293e033c98e19f7c8c2b6f7ce58f9fbe.
        var goldenId=new SourceFixedIdentity(1,SourceFixedWire.Profile,H(),H(),H(),H(),H(),H());
        var goldenTemplate=new SourceFixedWireTemplate(0,H(),1,"synthetic",1,1,6,null,null,new(SourceFixedWire.InitializationProfile,1,1,0,0));
        var goldenContract=new SourceFixedPublicContract(goldenId,[goldenTemplate]);
        Check(SourceFixedWire.Encode(goldenContract).SequenceEqual(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"legacy-v1-contract.json"))),"exact old production wire bytes");
        Check(SourceFixedWire.Digest(goldenId,"123456781234123412341234567890ab",1,1,[goldenTemplate],[])=="9f127b04a32065706c106645a43592f76544c40292c2075fdc6b4a0eddb36123","exact old production digest");
        Reject(()=>new SourceFixedClientConfiguration(fw with {Identity=fw.Identity with {VisualCatalogSha256=fixedLegacy.ConfigurationSha256}},fixedLegacy),"v2 cannot use old catalog");
        Console.WriteLine(JsonSerializer.Serialize(new{passed,synthetic=true,nativeEntities=0,productionMappingsChanged=false}));
    }
}
