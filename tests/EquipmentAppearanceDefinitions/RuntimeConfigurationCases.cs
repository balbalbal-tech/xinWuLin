using System.Reflection;
using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.Client.Business;

internal static class RuntimeConfigurationCases
{
    internal static void Run(bool originalSnapshot)
    {
        var type = typeof(CombatTestEquipmentAppearance);
        using var stream = type.Assembly.GetManifestResourceStream("Jianxia2.Client.EquipmentAppearance.v1.json")
            ?? throw new Exception("appearance resource missing");
        using var reader = new StreamReader(stream); var original = reader.ReadToEnd();
        var parse = type.GetMethod("ParseCatalog", BindingFlags.NonPublic | BindingFlags.Static)!;
        object Parse(string json) => parse.Invoke(null, new object[] { Encoding.UTF8.GetBytes(json) })!;
        void Reject(string json)
        {
            try { Parse(json); }
            catch (TargetInvocationException error) when (error.InnerException is InvalidDataException) { return; }
            throw new Exception("invalid appearance accepted");
        }
        void Mutate(Action<JsonObject> mutate)
        { var root = JsonNode.Parse(original)!.AsObject(); mutate(root); Reject(root.ToJsonString()); }
        JsonObject First(JsonObject root) => root["weapons"]![0]!.AsObject();
        Parse(original);
        if (originalSnapshot && CombatTestEquipmentAppearance.LoadedDefinitionSha256 != CombatTestEquipmentAppearance.DefinitionSha256)
            throw new Exception("baseline byte digest changed");
        if (!ReferenceEquals(CombatTestEquipmentAppearance.FindByUnity(1009), CombatTestEquipmentAppearance.WaterFireStick))
            throw new Exception("legacy wrapper/cache differs");
        Mutate(root => root["schemaVersion"] = 2);
        Mutate(root => root["unknown"] = 1);
        Mutate(root => root.Remove("source"));
        Mutate(root => root["source"]!["weaponSourceSha256"] = new string('0', 64));
        Mutate(root => First(root)["resource"] = "wea_knife_5\n");
        Mutate(root => First(root)["symbol"] = "Blade\n");
        Mutate(root => First(root)["resource"] = "../weapon");
        Mutate(root => First(root)["handType"] = 4);
        Mutate(root => First(root)["model"] = 0);
        Mutate(root => First(root)["handType"] = 0);
        Mutate(root => First(root)["unityItem"] = 0);
        Mutate(root => First(root)["detail"] = -1);
        Mutate(root => First(root)["requiresFemaleBody"] = "false");
        Mutate(root => root["weapons"]!.AsArray().Add(First(root).DeepClone()));
        Reject(original.Replace("\"schemaVersion\": 1", "\"schemaVersion\": 1, \"schemaVersion\": 1"));
        Reject("{}"); Reject("");
        // A new configured appearance participates without adding a legacy C# field.
        var added = JsonNode.Parse(original)!.AsObject(); var entry = First(added).DeepClone().AsObject();
        entry["symbol"] = "ConfigurationOnlyTest"; entry["unityItem"] = 20000; entry["particular"] = 20000;
        added["weapons"]!.AsArray().Add(entry); var parsed = Parse(added.ToJsonString());
        // Reflection avoids exposing private registration types.
        var dictionary = parsed.GetType().GetProperty("Unity")!.GetValue(parsed)!;
        if (!(bool)dictionary.GetType().GetMethod("ContainsKey")!.Invoke(dictionary, new object[] { 20000u })!)
            throw new Exception("configured row not registered");
    }
}
