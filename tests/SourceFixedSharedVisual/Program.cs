using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;

// Synthetic parser fixtures only. These names/IDs are not real NPC mappings or deployment files.
static class Program
{
    static int passed;
    static string H(int n)=>new('a',n);
    static byte[] Bytes(JsonObject value)=>JsonSerializer.SerializeToUtf8Bytes(value);
    static string Digest(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    static (JsonObject Config,JsonObject Evidence) Fixture(bool fixedIdle=true)
    {
        var pins=new JsonObject { ["sourceRepository"]="synthetic/source",["sourceRevisionSha1"]=H(40),["templateTablePath"]="settings/npcs.txt",
            ["templateTableSha256"]=H(64),["templateTableGitBlob"]=H(40),["clientRepository"]="synthetic/client",["clientRevisionSha1"]=H(40),
            ["clientWorlddbSha256"]=H(64),["assetRepository"]="synthetic/assets",["assetRevisionSha1"]=H(40),["assetManifestGitBlob"]=H(40) };
        var source=new JsonObject { ["sourceGsMapId"]=100,["sourceTemplateKey"]="synthetic-only",["sourceTemplateLookupHash"]=1,
            ["sourceRevisionSha1"]=H(40),["templateTableSha256"]=H(64),["templateRowSha256"]=H(64),["templatePhysicalLine"]=2,
            ["rawRowIncludingNewlineSha256"]=H(64),["npcResType"]="synthetic" };
        string name=fixedIdle?"npc_synthetic":"monster_synthetic";
        string[] animations=fixedIdle?["idle"]:["idle","run","attack","hurt","death"];
        var refs=new JsonArray();
        foreach(string role in new[]{"prefab","material","mesh","texture"}.Concat(animations.Select(a=>"animation:"+a)))
            refs.Add(new JsonObject { ["role"]=role,["path"]="Assets/Synthetic/"+role.Replace(':','_'),["gitBlob"]=H(40) });
        var client=new JsonObject { ["descriptorId"]="synthetic-descriptor",["mobileMapId"]=25,["prototypeId"]=1,["modelId"]=1,["clientName"]="synthetic",
            ["prototypeRowSha256"]=H(64),["modelRowSha256"]=H(64),["resourceName"]=name,["modelScale"]=1.0,
            ["scene"]=$"res://assets/characters/{name}.gltf",["sceneGitBlob"]=H(40),["bufferPath"]=$"res://assets/characters/{name}.bin",
            ["bufferGitBlob"]=H(40),["bufferByteLength"]=1,["texturePath"]="res://assets/characters/textures/synthetic.png",["textureGitBlob"]=H(40),
            ["originalResources"]=refs,["animations"]=new JsonArray(animations.Select(a=>(JsonNode?)JsonValue.Create(a)).ToArray()),
            ["presentationKind"]=fixedIdle?"FixedIdleOnly":"MonsterFiveAnimations" };
        var evidence=new JsonObject { ["schemaVersion"]=2,["historicalForeignKeyStatus"]="UNKNOWN",["pins"]=pins.DeepClone(),
            ["sourceTemplates"]=new JsonArray(source.DeepClone()),["clientDescriptors"]=new JsonArray(client) };
        var config=new JsonObject { ["schemaVersion"]=2,["adapterPolicy"]="NEW",["adapterId"]="NEW-synthetic-capability-test",["historicalForeignKeyStatus"]="UNKNOWN",
            ["ordinaryWorldActivation"]=false,["matchingPolicy"]="explicit-source-identity-only",["missingMappingPolicy"]="fail-closed",["evidenceSha256"]="pending",
            ["pins"]=pins,["mappings"]=new JsonArray(new JsonObject { ["source"]=source,["client"]=new JsonObject {
                ["descriptorId"]="synthetic-descriptor",["mobileMapId"]=25,["prototypeId"]=1,["modelId"]=1,["resourceName"]=name } }) };
        return (config,evidence);
    }
    static SourceVisualCatalog Load(JsonObject config,JsonObject evidence)
    { var bytes=Bytes(evidence);var hash=Digest(bytes);config["evidenceSha256"]=hash;return SourceVisualCatalog.Load(Bytes(config),bytes,hash); }
    static JsonObject Client(JsonObject evidence)=>evidence["clientDescriptors"]![0]!.AsObject();
    static void Reject(string name,Action action)
    { try{action();throw new Exception("Expected rejection: "+name);}catch(InvalidDataException){passed++;} }
    static (JsonObject Config,JsonObject Evidence) TwoSources()
    {
        var (c,e)=Fixture();var second=e["sourceTemplates"]![0]!.DeepClone().AsObject();
        second["sourceTemplateKey"]="synthetic-second-source";second["sourceTemplateLookupHash"]=2;
        second["templateRowSha256"]=new string('b',64);second["templatePhysicalLine"]=3;
        e["sourceTemplates"]!.AsArray().Add(second.DeepClone());
        c["mappings"]!.AsArray().Add(new JsonObject { ["source"]=second,["client"]=c["mappings"]![0]!["client"]!.DeepClone() });
        return(c,e);
    }
    static SourceFixedPublicContract Contract(SourceVisualCatalog catalog)
    {
        var identity=new SourceFixedIdentity(1,SourceFixedWire.Profile,H(64),H(64),catalog.ConfigurationSha256,H(64),H(64),H(64));
        var init=new SourceFixedInitialization(SourceFixedWire.InitializationProfile,1,1,0,0);
        return new(identity,catalog.Bindings.OrderBy(x=>x.Source.Identity.SourceTemplateLookupHash).Select((b,i)=>
            new SourceFixedWireTemplate(i,new string((char)('1'+i),64),b.Source.Identity.SourceTemplateLookupHash,
                b.Client.DescriptorId,b.Client.PrototypeId,b.Client.ModelId,6,null,null,init)).ToArray());
    }
    static void Check(bool condition,string label){if(!condition)throw new Exception(label);passed++;}
    static void Main()
    {
        var(c,e)=TwoSources();var catalog=Load(c,e);var contract=Contract(catalog);
        Check(catalog.Bindings.Count==2&&catalog.Bindings.Select(b=>b.Client.DescriptorId).Distinct().Count()==1,"synthetic two pinned GS sources share one verified descriptor");
        var configuration=new SourceFixedClientConfiguration(contract,catalog);
        var map=InstGuid.Create(7,25,1);
        Check(configuration.Templates.Count==2&&configuration.HasVisualForMap(map),"both source templates admitted");
        Check(configuration.VisualForMap(0,map).Source.Identity!=configuration.VisualForMap(1,map).Source.Identity,"source identity remains distinct");
        Check(ReferenceEquals(configuration.VisualForMap(0,map).Client,configuration.VisualForMap(1,map).Client),"same immutable descriptor reused without resource duplication");
        Reject("wrong instance map",()=>configuration.VisualForMap(1,InstGuid.Create(7,8,1)));
        Reject("wrong template ordinal",()=>configuration.VisualForMap(2,map));
        var duplicate=new[]{contract.Templates[0],contract.Templates[1] with {NativeTemplateLookupHash=contract.Templates[0].NativeTemplateLookupHash}};
        Reject("one source reused under second template identity",()=>new SourceFixedClientConfiguration(contract with {Templates=duplicate},catalog));
        Reject("full visual catalog identity mismatch",()=>new SourceFixedClientConfiguration(contract with {Identity=contract.Identity with {VisualCatalogSha256=new string('0',64)}},catalog));
        Reject("descriptor mismatch",()=>new SourceFixedClientConfiguration(contract with {Templates=[contract.Templates[0] with {VisualDescriptorId="unknown"}]},catalog));
        (c,e)=TwoSources();c["mappings"]![1]!["client"]!["resourceName"]="npc_wrong";
        Reject("same descriptor cannot substitute another resource",()=>Load(c,e));
        (c,e)=TwoSources();var originalBytes=Bytes(e);var expected=Digest(originalBytes);c["evidenceSha256"]=expected;
        Client(e)["bufferGitBlob"]=new string('b',40);
        Reject("same descriptor but changed resource pin",()=>SourceVisualCatalog.Load(Bytes(c),Bytes(e),expected));
        (c,e)=TwoSources();var second=e["sourceTemplates"]![1]!;second["sourceGsMapId"]=101;second["sourceTemplateLookupHash"]=1;
        c["mappings"]![1]!["source"]=second.DeepClone();catalog=Load(c,e);contract=Contract(catalog);
        Reject("ambiguous native lookup across source maps",()=>new SourceFixedClientConfiguration(contract,catalog));
        (c,e)=Fixture();catalog=Load(c,e);configuration=new SourceFixedClientConfiguration(Contract(catalog),catalog);
        Check(configuration.Templates.Count==1&&configuration.HasVisualForMap(map),"old singleton behavior remains");
        Console.WriteLine($"PASS {passed} synthetic real-parser/client configuration checks; no mapping additions or game run");
    }
}
