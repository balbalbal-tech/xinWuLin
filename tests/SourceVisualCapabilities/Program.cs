using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared.SourceVisuals;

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
    static void Main()
    {
        var (c,e)=Fixture();var loaded=Load(c,e);
        if(loaded.Bindings.Single().Client.PresentationKind!=SourceVisualPresentationKind.FixedIdleOnly||loaded.Bindings.Single().Client.Animations.Count!=1)throw new Exception("fixed profile");passed++;
        (c,e)=Fixture(false);loaded=Load(c,e);
        if(loaded.Bindings.Single().Client.PresentationKind!=SourceVisualPresentationKind.MonsterFiveAnimations||loaded.Bindings.Single().Client.Animations.Count!=5)throw new Exception("monster profile");passed++;
        (c,e)=Fixture();Reject("no explicit new pin",()=>SourceVisualCatalog.Load(Bytes(c),Bytes(e)));
        Reject("wrong pin",()=>SourceVisualCatalog.Load(Bytes(c),Bytes(e),new string('0',64)));
        (c,e)=Fixture();Client(e).Remove("presentationKind");Reject("missing capability",()=>Load(c,e));
        (c,e)=Fixture();Client(e)["presentationKind"]="Unknown";Reject("unknown capability",()=>Load(c,e));
        (c,e)=Fixture();Client(e)["resourceName"]="monster_synthetic";Reject("wrong prefix",()=>Load(c,e));
        (c,e)=Fixture();Client(e)["animations"]=new JsonArray("idle","run");Reject("fixed extra animation",()=>Load(c,e));
        (c,e)=Fixture();Client(e)["originalResources"]!.AsArray().RemoveAt(0);Reject("missing source resource",()=>Load(c,e));
        (c,e)=Fixture();c["mappings"]!.AsArray().Clear();Reject("missing mapping",()=>Load(c,e));
        (c,e)=Fixture();c["schemaVersion"]=1;Reject("cross version config",()=>Load(c,e));
        (c,e)=Fixture();e["schemaVersion"]=1;c["schemaVersion"]=1;Client(e).Remove("presentationKind");Reject("v1 cannot replace audited evidence",()=>Load(c,e));
        Console.WriteLine($"PASS {passed} synthetic source visual capability checks; no GS or game executed.");
    }
}
