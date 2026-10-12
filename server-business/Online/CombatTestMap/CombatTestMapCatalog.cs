using System.Buffers.Binary;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.CombatTestMap;

internal sealed record CombatTestSourcePoint(int RawX, int RawY);
internal sealed record CombatTestMonsterDefinition(int SortIndex, string Template, string Name, int SourceLine,
    int TemplateLevel, int SortMinimumLevel, int SortMaximumLevel, int SourcePopulationLimit, int MaxHp,
    int PhysicalBonusMin, int PhysicalBonusMax, int InnerBonusMin, int InnerBonusMax,
    int PhysicalDefense, int PhysicalDefensePercent, int InnerDefense, int InnerDefensePercent,
    int Hit, int Dodge, int SourceRespawnFrames, int SourceAiType, int SourceSkillId, int SourceSkillLevel,
    string ResourceType, string SourceScript, IReadOnlyList<CombatTestSourcePoint> SourceSpawnPoints);
internal sealed record CombatTestMonsterSpawn(int Id, int Generation, CombatTestMonsterDefinition Definition,
    int SourcePointIndex, CombatTestSourcePoint SourcePoint, AdventurePosition Position, Vec3 PresentationPosition);

// Source bytes, not a copied worlddb or client fixture, initialize every monster.
// Legacy deployment uses all five source sorts, one each. v3 adds two
// instances and v4 adds 35 instances of the same original humanoid template.
// Original population limits and raw points remain separate provenance. Effective combat
// formulas, loot and respawn are deliberately owned by the separate test runtime.
internal sealed class CombatTestMapCatalog
{
    internal const string DeploymentId = "new-combat-test-gs105-five-original-models-v2";
    internal const string SourceCommit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    internal const string ResourceRelativePath = "CombatTestMap/Resources";
    internal const string SourceNpcSha256 = "914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47";
    private static readonly Encoding Gbk = MakeEncoding();
    internal CombatTestMapProfile Navigation { get; }
    internal IReadOnlyList<CombatTestMonsterDefinition> Definitions { get; }
    private readonly ReadOnlyCollection<CombatTestMonsterSpawn> spawns;
    private readonly ReadOnlyCollection<CombatTestMonsterSpawn> humanoidSpawns;
    private readonly ReadOnlyCollection<CombatTestMonsterSpawn> fieldSpawns;
    private readonly ReadOnlyCollection<CombatTestMonsterSpawn> denseSpawns;
    private CombatTestMapCatalog(CombatTestMapProfile navigation, CombatTestMonsterDefinition[] definitions, CombatTestMonsterSpawn[] spawns)
    {
        Navigation = navigation; Definitions = Array.AsReadOnly(definitions); this.spawns = Array.AsReadOnly(spawns);
        var expanded=spawns.ToList();var source=spawns.Single(s=>s.Definition.Template=="无赖");
        // NEW placement of two instances of the same original GS template.
        // NEW polygon-interior placements on original mesh polygons 736/738; admission below
        // still uses the real profile, Q16 projection and complete path checks.
        (double X,double Z)[] extra=[(38.511112213134766,51.1000010172526),(40.616668701171875,55.25000508626302)];
        for(int i=0;i<extra.Length;i++)
        {
            var at=extra[i];
            if(!CombatTestMapProfile.TryQuantize(at.X,at.Z,out var position)||!navigation.Contains(position)||
                !navigation.TryPlan(CombatTestMapProfile.Arrival,at.X,at.Z,out _,out _)||expanded.Any(s=>s.Position==position))
                throw new InvalidDataException("combat_test_extra_humanoid_not_reachable");
            expanded.Add(source with{Id=105006+i,Position=position,PresentationPosition=CombatTestMapProfile.Project(position)});
        }
        humanoidSpawns=Array.AsReadOnly(expanded.ToArray());
        // NEW full-field samples on the unchanged original navigation mesh.
        // Actual forty-point Q16/Contains/TryPlan proof precedes this source.
        (double X,double Z)[] field=[(72.744450887044266,5.5500001907348633),(5.7300003051757811,7.6233336448669435),(3.616666853427887,57.608338356018066),(39.850001335144043,12.250000953674316),(73.075006484985352,37.420834541320801),(19.396667861938475,30.673335647583009),(53.683337211608887,29.116668701171875),(66.820833206176758,57.900003433227539),(23.660000610351563,6.0700002670288082),(18.100000858306885,47.954167366027832),(35.772223790486656,28.488891283671062),(57.32083797454834,10.666667461395264),(67.670835494995117,23.054166793823242),(4.6250002384185791,30.137502193450928),(60.23333740234375,45.408334732055664),(15.741667747497559,16.754168033599854),(27.320002365112305,57.390004730224611),(27.766669273376465,19.247222900390625),(27.913335418701173,40.786668395996095),(44.730001068115236,36.590001678466798),(49.066667556762695,19.200000762939453),(8.2916669845581055,43.345834732055664),(14.383334477742514,58.661115010579429),(70.644447326660156,47.611113230387367),(48.346668243408203,6.1966670036315916),(6.3805559476216631,19.86388937632243),(63.091672897338867,31.65833568572998),(57.413893381754555,57.491671244303383),(32.811113993326821,4.8833335240681963),(44.626667785644528,27.646669006347658),(14.930001068115235,7.0100004196166994),(65.94000244140625,10.750000572204589),(57.600004196166992,19.200000762939453)];
        for(int i=0;i<field.Length;i++)
        {
            var at=field[i];
            if(!CombatTestMapProfile.TryQuantize(at.X,at.Z,out var position)||!navigation.Contains(position)||
                !navigation.TryPlan(CombatTestMapProfile.Arrival,at.X,at.Z,out _,out _)||expanded.Any(s=>s.Position==position))
                throw new InvalidDataException("combat_test_field_humanoid_not_reachable");
            expanded.Add(source with{Id=105008+i,Position=position,PresentationPosition=CombatTestMapProfile.Project(position)});
        }
        if(expanded.Count!=CombatTestDeployment.FieldCount)throw new InvalidDataException("combat_test_field_count");
        fieldSpawns=Array.AsReadOnly(expanded.ToArray());
        // NEW v5: original humanoid source attributes at all 80 server-owned points.
        // Old versioned arrays above are immutable history for cold-save replay.
        var dense=expanded.Select(s=>source with{Id=s.Id,Position=s.Position,PresentationPosition=s.PresentationPosition}).ToList();
        (double X,double Z)[] extraDense=[(53.52000427246094,40.15666809082031),(14.929167747497559,37.89166831970215),(36.16250133514404,19.720834255218506),(12.433334112167358,25.18333387374878),(53.24667129516602,49.05),(27.016669273376465,29.116668701171875),(36.26666831970215,40.533334732055664),(30.177780151367188,12.155556360880533),(70.37222544352214,30.57778040568034),(66.43333435058594,40.51333465576172),(29.444446563720703,50.57777786254883),(7.606667137145996,50.28000106811523),(23.403334045410155,13.593334770202636),(19.320000839233398,23.85000076293945),(23.560000610351562,35.980001068115236),(9.079167127609253,14.058334589004517),(33.505558013916016,57.3333371480306),(30.68750238418579,35.300002098083496),(61.86667251586914,53.33333778381348),(20.333334350585936,57.570004272460935),(39.966668446858726,32.766669591267906),(32.19444719950358,44.938889821370445),(49.2000015258789,44.72333450317383),(23.46666717529297,50.445834159851074),(12.127778689066568,32.68889045715332),(65.10000038146973,17.77083396911621),(61.86667251586914,23.46666717529297),(53.4333381652832,14.973334312438965),(40.333334350585936,23.700000762939453),(23.246667098999023,44.13666763305664),(53.09000473022461,23.236667251586915),(57.60000419616699,36.26666831970215),(44.80000114440918,14.933334350585938),(70.98889414469402,54.15555953979492),(48.733334350585935,31.6433349609375),(40.810001373291016,6.793333721160889),(24.95833396911621,23.975000381469727),(21.772223154703777,18.816667556762695),(30.37916851043701,24.033334255218506),(69.61667060852051,14.820834636688232)];
        for(int i=0;i<extraDense.Length;i++)
        {
            var at=extraDense[i];
            if(!CombatTestMapProfile.TryQuantize(at.X,at.Z,out var position)||!navigation.Contains(position)||
                !navigation.TryPlan(CombatTestMapProfile.Arrival,at.X,at.Z,out _,out _)||dense.Any(s=>s.Position==position)||
                AdventureNavigation.Distance(CombatTestMapProfile.Project(CombatTestMapProfile.Arrival),CombatTestMapProfile.Project(position))<6||
                dense.Any(s=>AdventureNavigation.Distance(s.PresentationPosition,CombatTestMapProfile.Project(position))<4))
                throw new InvalidDataException("combat_test_dense_humanoid_not_reachable");
            dense.Add(source with{Id=105041+i,Position=position,PresentationPosition=CombatTestMapProfile.Project(position)});
        }
        if(dense.Count!=CombatTestDeployment.DenseCount)throw new InvalidDataException("combat_test_dense_count");
        denseSpawns=Array.AsReadOnly(dense.ToArray());
    }
    internal IReadOnlyList<CombatTestMonsterSpawn> GetSpawnPlan(string? deploymentId=null) => deploymentId switch
    { null=>spawns,CombatTestDeployment.HumanoidSeven=>humanoidSpawns,CombatTestDeployment.HumanoidField=>fieldSpawns,CombatTestDeployment.HumanoidDense=>denseSpawns,_=>throw new InvalidDataException("combat_test_deployment_unknown") };
    private static Encoding MakeEncoding()
    { Encoding.RegisterProvider(CodePagesEncodingProvider.Instance); return Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback); }
    internal static byte[] ReadVerified(string path, int length, string sha256)
    {
        using var input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (input.Length != length) throw new InvalidDataException("combat_test_source_length");
        var bytes = new byte[length]; input.ReadExactly(bytes);
        if (input.ReadByte() != -1 || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != sha256)
            throw new InvalidDataException("combat_test_source_hash");
        return bytes;
    }
    internal static CombatTestMapCatalog Load(string resourceRoot)
    {
        var table = ReadVerified(Path.Combine(resourceRoot, "npcs.original.txt"), 699994, SourceNpcSha256);
        var ini = ReadVerified(Path.Combine(resourceRoot, "quanzhou-west.ini.raw"), 477, "5197be6a82b57ba11551c2e0ef4e6bb2a72ec806ce7ff00a6297c973c01dcb4f");
        var spawn = ReadVerified(Path.Combine(resourceRoot, "quanzhou-west-Npc_S.dat"), 1709, "b0ac086554b0730bc5025d8f5a0090e3010bb5f18960b7e1bed401538e48e4bf");
        var navigation = CombatTestMapProfile.Load(Path.Combine(resourceRoot, "quanzhou-west-navigation.json.gz"));
        var definitions = Parse(table, ini, spawn);
        // NEW test points are native polygon interiors connected to arrival.
        // The source points remain separately available and are never projected.
        (double X, double Z)[] locations = [(42.62777964274088,48.60555648803711),(44.812500953674316,51.82083797454834),
            (46.37500190734863,53.3083381652832),(39.50000152587891,53.09000473022461),(40.2958345413208,47.154168128967285)];
        var result = new List<CombatTestMonsterSpawn>();
        foreach (var d in definitions)
        {
            var at = locations[d.SortIndex];
            if (!CombatTestMapProfile.TryQuantize(at.X, at.Z, out var position) || !navigation.Contains(position) ||
                !navigation.TryPlan(CombatTestMapProfile.Arrival, at.X, at.Z, out _, out _))
                throw new InvalidDataException("combat_test_spawn_not_reachable");
            result.Add(new(checked(105001 + d.SortIndex), 1, d, 0, d.SourceSpawnPoints[0], position, CombatTestMapProfile.Project(position)));
        }
        return new(navigation, definitions, result.ToArray());
    }
    internal static CombatTestMonsterDefinition[] Parse(byte[] tableBytes, byte[] iniBytes, byte[] spawnBytes)
    {
        if (tableBytes.Length > 1_000_000 || iniBytes.Length > 4096 || spawnBytes.Length > 100_000) throw new InvalidDataException("combat_test_parse_budget");
        var table = Gbk.GetString(tableBytes).Split(new[] { "\r\n" }, StringSplitOptions.None).Select(x => x.Split('\t')).ToArray();
        if (table.Length < 335 || table[0].Length < 44 || table[0][0] != "模板名字" || table[0][4] != "生命" || table[0][15] != "物理攻击加成")
            throw new InvalidDataException("combat_test_npc_columns");
        var sections = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal); Dictionary<string, string>? current = null;
        foreach (string raw in Gbk.GetString(iniBytes).Split(new[] { "\r\n" }, StringSplitOptions.None))
        {
            string line = raw.Trim(); if (line.Length == 0 || line.StartsWith(';')) continue;
            if (line.StartsWith('[') && line.EndsWith(']')) { current = new(StringComparer.Ordinal); if (!sections.TryAdd(line[1..^1], current)) throw new InvalidDataException("combat_test_duplicate_section"); continue; }
            int split = line.IndexOf('=');
            if (current is null || split <= 0 || !current.TryAdd(line[..split], line[(split+1)..])) throw new InvalidDataException("combat_test_ini_line");
        }
        int Integer(string s, int min = 0, int max = 1_000_000)
        { if (!int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out int n) || n < min || n > max) throw new InvalidDataException("combat_test_integer"); return n; }
        if (!sections.TryGetValue("Main", out var main) || main.GetValueOrDefault("NpcSorts") != "5" || sections.Count != 6)
            throw new InvalidDataException("combat_test_sort_count");
        if (spawnBytes.Length < 12 || BinaryPrimitives.ReadUInt32LittleEndian(spawnBytes) != 5 ||
            BinaryPrimitives.ReadUInt64LittleEndian(spawnBytes.AsSpan(4)) != 0) throw new InvalidDataException("combat_test_spawn_header");
        int cursor = 12; var definitions = new List<CombatTestMonsterDefinition>(); var names = new HashSet<string>(StringComparer.Ordinal);
        for (int sort = 0; sort < 5; sort++)
        {
            if (cursor > spawnBytes.Length - 72) throw new InvalidDataException("combat_test_spawn_truncated");
            string NameAt(int start) { int end = Array.IndexOf(spawnBytes, (byte)0, start, 32); if (end <= start || spawnBytes.AsSpan(end, start + 32 - end).ContainsAnyExcept((byte)0)) throw new InvalidDataException("combat_test_spawn_name"); return Gbk.GetString(spawnBytes, start, end-start); }
            string template = NameAt(cursor), name = NameAt(cursor+32);
            int points = BinaryPrimitives.ReadUInt16LittleEndian(spawnBytes.AsSpan(cursor+68)), scriptBytes = BinaryPrimitives.ReadUInt16LittleEndian(spawnBytes.AsSpan(cursor+70));
            if (BinaryPrimitives.ReadUInt16LittleEndian(spawnBytes.AsSpan(cursor+64)) != 0 || BinaryPrimitives.ReadUInt16LittleEndian(spawnBytes.AsSpan(cursor+66)) != 3 ||
                points is < 1 or > 256 || scriptBytes is < 2 or > 127 || cursor + 72L + scriptBytes + points * 8L > spawnBytes.Length)
                throw new InvalidDataException("combat_test_spawn_record");
            cursor += 72;
            if (spawnBytes[cursor+scriptBytes-1] != 0 || spawnBytes.AsSpan(cursor,scriptBytes-1).Contains((byte)0)) throw new InvalidDataException("combat_test_spawn_script");
            string script = Gbk.GetString(spawnBytes,cursor,scriptBytes-1); cursor += scriptBytes;
            var positions = new List<CombatTestSourcePoint>();
            for (int p = 0; p < points; p++,cursor+=8)
            {
                int x=BinaryPrimitives.ReadInt32LittleEndian(spawnBytes.AsSpan(cursor)),y=BinaryPrimitives.ReadInt32LittleEndian(spawnBytes.AsSpan(cursor+4));
                if (x < 85*512 || x >= 102*512 || y < 87*1024 || y >= 102*1024 || positions.Contains(new(x,y))) throw new InvalidDataException("combat_test_source_point");
                positions.Add(new(x,y));
            }
            if (!sections.TryGetValue("NpcSort" + sort.ToString(CultureInfo.InvariantCulture), out var config) || config.GetValueOrDefault("Name") != name || !names.Add(name))
                throw new InvalidDataException("combat_test_sort_join");
            var levels = config.GetValueOrDefault("Level", "").Split(','); if (levels.Length != 2) throw new InvalidDataException("combat_test_sort_levels");
            int minLevel = Integer(levels[0],1,200), maxLevel = Integer(levels[1],minLevel,200), population = Integer(config.GetValueOrDefault("Number", ""),1,10000);
            var matches = table.Select((cells,index)=>(cells,index)).Where(x=>x.cells[0]==template).ToArray();
            if (matches.Length != 1 || matches[0].cells.Length < 44) throw new InvalidDataException("combat_test_template_not_unique");
            var row = matches[0].cells;
            if (row[1] != "0") throw new InvalidDataException("combat_test_template_not_combat");
            (int Min,int Max) Range(int column) { var fields=row[column].Split(';'); if(fields.Length!=2) throw new InvalidDataException("combat_test_bonus_range"); int min=Integer(fields[0]);return(min,Integer(fields[1],min)); }
            var physical = Range(15); var inner = Range(16);
            definitions.Add(new(sort,template,name,matches[0].index+1,Integer(row[39],1,200),minLevel,maxLevel,population,Integer(row[4],1),
                physical.Min,physical.Max,inner.Min,inner.Max,Integer(row[18]),Integer(row[19],0,100),Integer(row[20]),Integer(row[21],0,100),
                Integer(row[12]),Integer(row[14]),Integer(row[9],1),Integer(row[23]),Integer(row[25],1),Integer(row[26],1),row[10],script,positions.AsReadOnly()));
        }
        if (cursor != spawnBytes.Length) throw new InvalidDataException("combat_test_spawn_trailing");
        return definitions.ToArray();
    }
}
