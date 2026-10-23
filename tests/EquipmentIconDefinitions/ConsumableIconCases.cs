using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.Client.Business;
using Jianxia2.Shared;

internal static class ConsumableIconCases
{
    internal static void Run()
    {
        void Check(bool value,string name){if(!value)throw new Exception(name);}
        using var stream=typeof(CombatTestConsumableIconCatalog).Assembly.GetManifestResourceStream(CombatTestConsumableIconCatalog.ResourceName)!;
        using var memory=new MemoryStream();stream.CopyTo(memory);byte[] bytes=memory.ToArray();
        CombatTestItemSnapshot snapshot=new(){Genre=1,Detail=0,Particular=32,Name="九转回魂丹",Quantity=1,
            SourceCatalogSha256="3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7"};
        var actual=CombatTestItemIconCatalog.Find(snapshot);
        Check(actual is {IconId:31965,Slot:0,IconKey:"UI_Item_3:heal_032a0",X:1124,Y:1791,Width:80,Height:72,Bottom:8},"actual resolver reads embedded source evidence");
        Check(actual!.TextureSha256=="b3c11bbe8483735944a54cd3020569d38ed65d28e845d715ad237978dcc594f7","texture pin retained");
        Check(ReferenceEquals(actual,CombatTestItemIconCatalog.Find(snapshot with{Quantity=9999})),"stack uses same cached identity");
        foreach(var invalid in new[]{snapshot with{Quantity=0},snapshot with{Quantity=-1},snapshot with{Name="different"},snapshot with{SourceCatalogSha256=new string('0',64)},snapshot with{AllowedEquipmentSlot=2},snapshot with{EquipmentSlot=2},snapshot with{Detail=1}})
            Check(CombatTestItemIconCatalog.Find(invalid)==null,"identity mismatch rejected");
        foreach(int missing in new[]{42,45,48,422})Check(CombatTestItemIconCatalog.Find(snapshot with{Particular=missing})==null,"unmapped potion stays missing");
        Check(CombatTestItemIconCatalog.Find(snapshot with{Genre=0,Quantity=2})==null,"equipment quantity gate unchanged");
        void Reject(Action<JsonObject> mutation)
        {
            var root=JsonNode.Parse(bytes)!.AsObject();mutation(root);bool rejected=false;
            try{_=CombatTestConsumableIconCatalog.Parse(Encoding.UTF8.GetBytes(root.ToJsonString()));}
            catch(Exception e) when(e is InvalidDataException or System.Text.Json.JsonException or InvalidOperationException or FormatException){rejected=true;}
            Check(rejected,"malformed configuration rejected");
        }
        JsonObject Entry(JsonObject root)=>root["entries"]![0]!.AsObject();
        Reject(r=>r["unknown"]=1);Reject(r=>r.Remove("worlddbSha256"));Reject(r=>r["schemaVersion"]=2);
        Reject(r=>Entry(r)["extra"]=1);Reject(r=>Entry(r).Remove("particular"));Reject(r=>Entry(r)["genre"]=0);
        Reject(r=>Entry(r)["resourceName"]="heal_032a0\n");Reject(r=>Entry(r)["texturePath"]="res://assets/ui/source/../evil.png");
        Reject(r=>Entry(r)["texturePath"]="res://assets/ui/source/ok.png\n");Reject(r=>Entry(r)["textureSha256"]="invalid");
        Reject(r=>Entry(r)["sourceSprite"]="\\image\\item\\usable\\drug1a0.spr");Reject(r=>Entry(r)["itemCatalog"]![2]=422);
        Reject(r=>Entry(r)["rect"]![2]=0);Reject(r=>Entry(r)["padding"]![0]=-1);
        Reject(r=>r["entries"]!.AsArray().Add(Entry(r).DeepClone()));
        string duplicate=Encoding.UTF8.GetString(bytes).Replace("\"schemaVersion\": 1","\"schemaVersion\": 1,\"schemaVersion\": 1",StringComparison.Ordinal);
        bool duplicateRejected=false;try{_=CombatTestConsumableIconCatalog.Parse(Encoding.UTF8.GetBytes(duplicate));}catch(InvalidDataException){duplicateRejected=true;}
        Check(duplicateRejected,"duplicate JSON key");
        bool budget=false;try{_=CombatTestConsumableIconCatalog.Parse(new byte[262145]);}catch(InvalidDataException){budget=true;}Check(budget,"byte budget");
        Check(ReferenceEquals(CombatTestConsumableIconCatalog.Current,CombatTestConsumableIconCatalog.Current),"single cached catalog");
    }
}
