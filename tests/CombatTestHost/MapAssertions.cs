using System.Text;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.Client.Business;
using Jianxia2.Shared;

internal static class MapAssertions
{
    internal static int Run(string root)
    {
string resources = Path.Combine(root,"server-business/Online/CombatTestMap/Resources");
int passed = 0;
void Check(bool value, string name) { if (!value) throw new Exception(name); passed++; }
void Reject(Action action, string name)
{ try { action(); } catch (Exception e) when (e is InvalidDataException or ArgumentException or InvalidOperationException or FileNotFoundException) { passed++; return; } throw new Exception("accepted:"+name); }
var catalog = CombatTestMapCatalog.Load(resources);
Check(catalog.Definitions.Count == 5, "actual GS sort count");
Check(CombatTestMapCatalog.DeploymentId == "new-combat-test-gs105-five-original-models-v2", "five-sort deployment identity");
Check(catalog.Definitions.Select(x=>x.Template).SequenceEqual(new[]{"小白兔","小灰兔","小黑兔","无赖","小野猪"}),"real template names");
Check(catalog.Definitions.Select(x=>x.MaxHp).SequenceEqual(new[]{50,104,2415,144,385}),"real GS HP");
Check(catalog.Definitions.Select(x=>x.SourcePopulationLimit).SequenceEqual(new[]{85,100,1,85,80}),"source population caps");
Check(catalog.Definitions.Select(x=>x.SourceSpawnPoints.Count).SequenceEqual(new[]{29,44,4,31,30}),"actual source points");
Check(catalog.Definitions.Select(x=>x.SourceLine).SequenceEqual(new[]{329,330,331,48,335}),"source row provenance");
Check(catalog.Definitions[1].TemplateLevel == 5 && catalog.Definitions[1].SortMinimumLevel == 8,"template and sort levels not conflated");
Check(catalog.GetSpawnPlan().Count == 5 && catalog.GetSpawnPlan().Select(x=>x.Id).SequenceEqual(new[]{105001,105002,105003,105004,105005}),"NEW five-sort original-visual deployment");
Check(CombatTestMapProfile.SemanticSha256 == AdventureMapProfiles.CombatTestSemanticSha256,"semantic binding");
Check(CombatTestMapProfile.Project(CombatTestMapProfile.Arrival)==new Vec3(43.047934f,0,50.666993f),"NEW arrival transform");
Check(catalog.Navigation.Contains(CombatTestMapProfile.Arrival),"native arrival");
foreach(var s in catalog.GetSpawnPlan())
{
    Check(s.Generation==1 && s.Id==105001+s.Definition.SortIndex,"stable server identity");
    Check(s.SourcePoint==s.Definition.SourceSpawnPoints[s.SourcePointIndex],"raw point retained");
    Check(catalog.Navigation.Contains(s.Position),"native spawn");
    Check(catalog.Navigation.TryPlan(CombatTestMapProfile.Arrival,s.PresentationPosition.X,s.PresentationPosition.Z,out var plan,out _) && plan!.Length<256,"reachable native spawn");
    Check(CombatTestMapProfile.TryQuantize(s.PresentationPosition.X,s.PresentationPosition.Z,out var q) && AdventureNavigation.Distance(CombatTestMapProfile.Project(q),s.PresentationPosition)<.0001,"shared coordinate round trip");
}
Check(!catalog.Navigation.Contains(CombatTestMapProfile.Arrival with{Map=100}),"cross-map point rejected");
Check(!CombatTestMapProfile.TryQuantize(double.NaN,0,out _),"NaN rejected");
Check(!CombatTestMapProfile.TryQuantize(double.MaxValue,0,out _),"overflow rejected");
Check(!catalog.Navigation.TryPlan(CombatTestMapProfile.Arrival,-999,-999,out _,out _),"off-nav destination rejected");
Check(!catalog.Navigation.ContainsSegment(CombatTestMapProfile.Arrival,CombatTestMapProfile.ReturnAnchor),"cross-map segment rejected");
var quanzhou=AdventureNavigation.Load(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"));
var ordinary=new AdventureMapCatalog(quanzhou,null);
Check(!ordinary.CombatTestLoaded && !ordinary.Contains(CombatTestMapProfile.Arrival),"default-off route gate");
Reject(()=>ordinary.Descriptor(105),"descriptor gate");
var enabled=new AdventureMapCatalog(quanzhou,null,catalog.Navigation);
Check(enabled.CombatTestLoaded && enabled.Contains(CombatTestMapProfile.Arrival) && enabled.Descriptor(105).ClientMap==10008,"explicit profile gate");
Check(enabled.Contains(CombatTestMapProfile.ReturnAnchor),"valid return anchor");
byte[] table=File.ReadAllBytes(Path.Combine(resources,"npcs.original.txt")),ini=File.ReadAllBytes(Path.Combine(resources,"quanzhou-west.ini.raw")),spawn=File.ReadAllBytes(Path.Combine(resources,"quanzhou-west-Npc_S.dat"));
Reject(()=>CombatTestMapCatalog.Parse(table,ini,spawn[..^1]),"truncated spawn");
Reject(()=>CombatTestMapCatalog.Parse(table,ini,spawn.Concat(new byte[]{0}).ToArray()),"trailing spawn");
var badCount=(byte[])spawn.Clone();badCount[0]=255;Reject(()=>CombatTestMapCatalog.Parse(table,ini,badCount),"unbounded count");
var badPoint=(byte[])spawn.Clone();Array.Fill(badPoint,(byte)0,12+72+47,8);Reject(()=>CombatTestMapCatalog.Parse(table,ini,badPoint),"source point outside WOR");
var changedIni=Encoding.GetEncoding(936).GetBytes(Encoding.GetEncoding(936).GetString(ini).Replace("Number=85","Number=84"));
Check(CombatTestMapCatalog.Parse(table,changedIni,spawn)[0].SourcePopulationLimit==84,"actual ini data drives parse");
var changedTable=Encoding.GetEncoding(936).GetBytes(Encoding.GetEncoding(936).GetString(table).Replace("小白兔\t0\t0\t0\t50\t","小白兔\t0\t0\t0\t51\t"));
Check(CombatTestMapCatalog.Parse(changedTable,ini,spawn)[0].MaxHp==51,"actual table data drives HP");
string temp=Path.Combine(Path.GetTempPath(),"combat-test-map-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
try
{
    foreach(string path in Directory.GetFiles(resources))File.Copy(path,Path.Combine(temp,Path.GetFileName(path)));
    string npcs=Path.Combine(temp,"npcs.original.txt");byte[] bad=File.ReadAllBytes(npcs);bad[0]^=1;File.WriteAllBytes(npcs,bad);
    Reject(()=>CombatTestMapCatalog.Load(temp),"tampered source cannot initialize world");
}
finally { Directory.Delete(temp,true); }
Check(CombatTestMapAssets.VerifyMap(Path.Combine(root,"client"),CancellationToken.None)==AdventureMapProfiles.CombatTest.MapPath,"full client asset closure");
// Visual files are data-only; named-path, required schema and buffer length remain enforced.
string visualTemp=Path.Combine(Path.GetTempPath(),"combat-test-visual-"+Guid.NewGuid().ToString("N"));
string originalCharacters=Path.Combine(root,"client/assets/characters");
try
{
    foreach(string path in Directory.GetFiles(originalCharacters,"*",SearchOption.AllDirectories))
    {
        string copy=Path.Combine(visualTemp,"assets/characters",Path.GetRelativePath(originalCharacters,path));
        Directory.CreateDirectory(Path.GetDirectoryName(copy)!);File.Copy(path,copy);
    }
    foreach(string model in new[]{"monster_10026","monster_10027"})
    {
        string path=Path.Combine(visualTemp,"assets/characters",model+".bin");byte[] original=File.ReadAllBytes(path);
        string gltfPath=Path.ChangeExtension(path,".gltf");string originalGltf=File.ReadAllText(gltfPath);
        File.WriteAllText(gltfPath," "+originalGltf+"\n");
        CombatTestMapAssets.VerifyMonsterModels(visualTemp,CancellationToken.None);
        Check(true,model+" valid changed JSON formatting accepted");
        File.WriteAllText(gltfPath,originalGltf);
        File.WriteAllBytes(path,original[..^1]);
        Reject(()=>CombatTestMapAssets.VerifyMonsterModels(visualTemp,CancellationToken.None),model+" truncated rejected");
        File.Delete(path);
        Reject(()=>CombatTestMapAssets.VerifyMonsterModels(visualTemp,CancellationToken.None),model+" missing rejected");
        File.WriteAllBytes(path,original);
    }
}
finally { if(Directory.Exists(visualTemp))Directory.Delete(visualTemp,true); }
Console.WriteLine($"PASS CombatTestMap {passed} assertions; 5 actual GS sorts, 138 raw points, 382 original textures, 5 verified original models; no old GS executed.");
return passed;
    }
}
