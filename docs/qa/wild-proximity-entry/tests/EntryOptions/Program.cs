using Jianxia2.BusinessHost.ConfiguredWorld;
int n=0;void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine($"PASS {++n} {label}");}
var root=Path.GetFullPath("unused-parse-only");
var basic=new List<string>{"--configured-world-profile","new-configured-world-v1","--configured-world-config",root,"--configured-world-assets",root,"--configured-world-population",root,"--data-dir",root,"--configured-world-npc-source",root,"--configured-world-quest-execution","NEW-worlddb-quest1201-execution-v1","--configured-world-quest-policy",root,"--configured-world-all31-combat","NEW-all31-source-gated-combat-quest1201-1203-v1","--configured-world-all31-registry",root,"--configured-world-manual-level","NEW-all31-manual-level-durable-v1","--configured-world-character-directory","NEW-ordinary-character-lobby-v1"};
const string key="--configured-world-ordinary-proximity",profile="NEW-ordinary-map3-prototype1183-proximity-pilot-v1";
Check(!NewConfiguredWorldEntry.Parse(basic.ToArray()).OrdinaryProximityEnabled,"absent option preserves disabled direct CLI");
var on=basic.Concat(new[]{key,profile}).ToArray();var p=NewConfiguredWorldEntry.Parse(on);Check(p.OrdinaryProximityEnabled&&p.CharacterDirectoryEnabled&&p.ManualLevelEnabled,"fixed production CLI profile accepted only ordinary directory");
void Reject(IEnumerable<string> args,string label){try{NewConfiguredWorldEntry.Parse(args.ToArray());throw new Exception("accepted:"+label);}catch(ArgumentException){Check(true,label);}}
foreach(var wrong in new[]{"true","false","NEW-map3","",profile+" ",profile.ToUpperInvariant()})Reject(basic.Concat(new[]{key,wrong}),"unknown/empty profile denied:"+wrong);
Reject(on.Concat(new[]{key,profile}),"duplicate profile denied");Reject(basic.Concat(new[]{key}),"missing profile value denied");
List<string> Without(string k){var a=basic.ToList();int i=a.IndexOf(k);a.RemoveRange(i,2);return a;}
Reject(Without("--configured-world-character-directory").Concat(new[]{key,profile}),"non-directory manual profile denied");
Reject(Without("--configured-world-manual-level").Concat(new[]{key,profile}),"non-manual profile denied");
Reject(on.Concat(new[]{"--configured-world-field-ai","NEW-map93-full-roster-field-presentation-v4"}),"field combination denied");
Reject(on.Concat(new[]{"--configured-world-generic-talk","NEW-talk1204-career2-root-fresh-test-v1","--configured-world-generic-deployment",root,"--configured-world-generic-dialogue",root,"--configured-world-start-map","1"}),"explicit generic combination denied");
Reject(on.Concat(new[]{"--configured-world-player-health","NEW-map3-session-hp100-contact10-v1","--configured-world-player-health-config",root}),"player health field combination denied");
Check(NewConfiguredWorldEntry.Requested(on),"production dispatcher selects configured Entry");
Console.WriteLine($"ENTRY_OPTIONS_PASS {n}");
