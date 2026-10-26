using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;

string root=Path.GetFullPath(args[0]),task=Path.Combine(root,"experimental-road170-profile-integration-20261026"),overlay=Path.Combine(task,"overlay");
string basePath=Path.Combine(root,"semantic-integration-20261025/src/config/configured-world/maps.v1.json"),fixture=Path.Combine(overlay,"config/configured-world/maps.NEW168.v1.json");
string nativeRoot=Path.Combine(root,"full-world-asset-materialization-20261026/client/assets/maps");
string renderRoot=Path.Combine(root,"map168-render-source-recovery-20261026/overlay/client"),render=Path.Combine(renderRoot,"assets/maps/10168_yanzhixiaozhu");
byte[] baseline=File.ReadAllBytes(basePath),testBytes=File.ReadAllBytes(fixture),candidate=File.ReadAllBytes(Path.Combine(overlay,"client/assets/maps/10168_yanzhixiaozhu/NEW-navigation168.json"));
byte[] map=File.ReadAllBytes(Path.Combine(render,"map.json")),ground=File.ReadAllBytes(Path.Combine(render,"ground.json.gz")),rendering=File.ReadAllBytes(Path.Combine(render,"rendering.json.gz"));
var names=new List<string>();var failures=new List<string>();
void Check(string name,Action action){try{action();names.Add(name);Console.WriteLine("PASS "+name);}catch(Exception e){failures.Add(name+": "+e);Console.WriteLine("FAIL "+name+": "+e.Message);}}
void Need(bool ok,string reason="assertion"){if(!ok)throw new Exception(reason);}
void Reject(Action action){try{action();}catch(Exception e)when(e is InvalidDataException or IOException or JsonException or InvalidOperationException or ArgumentException or KeyNotFoundException or NotSupportedException){return;}throw new Exception("expected rejection");}
string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
byte[] Native(NewConfiguredMap row)=>File.ReadAllBytes(Path.Combine(nativeRoot,row.ResourceName,"navigation.json.gz"));
var original=NewConfiguredWorldCatalog.Compile(baseline,Native);
var config=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(testBytes,NewConfiguredWorldContract.Json)!;
var row=config.Maps.Single(m=>m.ClientMapId==168);var selected=row.ExperimentalNavigation!;
NewConfiguredWorldCatalog Compile(NewConfiguredWorldConfiguration c,NewConfiguredWorldNavigationUse mode=NewConfiguredWorldNavigationUse.NativeOnly,byte[]? road=null)=>
    NewConfiguredWorldCatalog.Compile(JsonSerializer.SerializeToUtf8Bytes(c,NewConfiguredWorldContract.Json),Native,_=>road??candidate,mode);
NewConfiguredWorldConfiguration Row(NewConfiguredMap value)=>config with{Maps=config.Maps.Select(m=>m.ClientMapId==168?value:m).ToArray()};
var pending=NewConfiguredWorldCatalog.Compile(testBytes,Native,_=>candidate);
var enabled=NewConfiguredWorldCatalog.Compile(testBytes,Native,_=>candidate,NewConfiguredWorldNavigationUse.IsolatedMap168PointRoadTest);
var nav=enabled.ExperimentalNavigationForEvaluation(168)!;double x=selected.EntryX,z=selected.EntryZ;
byte[] Texture(string path)=>File.ReadAllBytes(Path.Combine(renderRoot,path[6..]));
NewConfiguredRoadBundleAudit Audit(NewConfiguredMap? r=null,byte[]? m=null,byte[]? n=null,byte[]? g=null,byte[]? v=null,Func<string,byte[]>? texture=null)=>
    NewConfiguredWorldRoadBundleContract.Verify(r??row,config.Profile,config.UnityRevision,m??map,n??candidate,g??ground,v??rendering,texture??Texture);
byte[] Change(byte[] bytes,Action<JsonObject> edit){var n=JsonNode.Parse(bytes)!.AsObject();edit(n);return System.Text.Encoding.UTF8.GetBytes(n.ToJsonString());}
Check("unchanged native29 and exact config hash",()=>Need(original.PlayableMaps.Count==29&&original.NativeNavigationCount==29&&original.IdentitySha256=="f2a6be522439eaef47282942b33af9a60fbde7a88bd8d4f85780c803835bbe52"));
Check("pending candidate is not playable",()=>Need(pending.ExperimentalNavigationCandidates.Count==1&&pending.PlayableMaps.Count==29&&!pending.Contains(168,x,z)&&!pending.NavigationStatus(168).RuntimeAdmitted));
Check("pending candidate cannot enter findpath or entry",()=>{Need(pending.FindAuthoritativePath(168,x,z,x,z) is null);Reject(()=>pending.Entry(168));Reject(()=>pending.RequirePlayable(168));});
Check("explicit isolated opt-in admits exactly 168 plus original29",()=>Need(enabled.PlayableMaps.Count==30&&enabled.NativeNavigationCount==29&&enabled.NavigationStatus(168) is{OriginalNativeNavigation:false,RuntimeAdmitted:true,Kind:NewConfiguredWorldNavigationPolicy.RoadKind}));
Check("native29 queries stay native and same",()=>{foreach(var m in original.PlayableMaps){var p=original.Entry(m.ClientMapId);Need(enabled.Entry(m.ClientMapId)==p&&enabled.Contains(m.ClientMapId,p.X,p.Z)&&enabled.NavigationStatus(m.ClientMapId).OriginalNativeNavigation&&Native(m).SequenceEqual(Native(enabled.Find(m.ClientMapId)!)));}});
Check("candidate-only evaluation cannot self admit",()=>Need(!nav.RuntimeAdmitted&&!nav.IsOriginalNativeNavigation));
Check("default CLI is native-only",()=>Need(NewConfiguredWorldNavigationUseParser.Parse(null)==NewConfiguredWorldNavigationUse.NativeOnly));
Check("only exact NEW CLI accepted",()=>{Need(NewConfiguredWorldNavigationUseParser.Parse(NewConfiguredWorldNavigationUseParser.RoadTest)==NewConfiguredWorldNavigationUse.IsolatedMap168PointRoadTest);Reject(()=>NewConfiguredWorldNavigationUseParser.Parse("true"));});
Check("runtime test cannot enable without selection",()=>Reject(()=>NewConfiguredWorldCatalog.Compile(baseline,Native,_=>candidate,NewConfiguredWorldNavigationUse.IsolatedMap168PointRoadTest)));
Check("runtime test needs four sidecar pins",()=>Reject(()=>Compile(Row(row with{ExperimentalNavigation=selected with{Bundle=null}}),NewConfiguredWorldNavigationUse.IsolatedMap168PointRoadTest)));
Check("unknown enum refused",()=>Reject(()=>Compile(config,(NewConfiguredWorldNavigationUse)42)));
Check("configuration unknown runtimeApproved flag rejected",()=>Reject(()=>NewConfiguredWorldCatalog.Compile(Change(testBytes,n=>n["runtimeApproved"]=true),Native,_=>candidate)));
Check("configuration case duplicate rejected",()=>Reject(()=>NewConfiguredWorldCatalog.Compile(Change(testBytes,n=>n["Profile"]=config.Profile),Native,_=>candidate)));
Check("configuration original profile refused",()=>Reject(()=>Compile(config with{Profile="ordinary"})));
Check("configuration Blade profile refused",()=>Reject(()=>Compile(config with{Profile="mobile-blade"})));
Check("selection cannot target native29",()=>Reject(()=>Compile(config with{Maps=config.Maps.Select(m=>m.ClientMapId==25?m with{ExperimentalNavigation=selected}:m).ToArray()})));
Check("selection clientId169 refused",()=>Reject(()=>Compile(Row(row with{ClientMapId=169,RuntimeMapId=1000169}))));
Check("selection scene mismatch refused",()=>Reject(()=>Compile(Row(row with{SceneId=169}))));
Check("selection resource mismatch refused",()=>Reject(()=>Compile(Row(row with{ResourceName="10169_fake"}))));
Check("selection native replacement refused",()=>Reject(()=>Compile(Row(row with{Availability=NewConfiguredWorldContract.NavigationReady,NavigationSha256=selected.ArtifactSha256,EntryX=x,EntryZ=z,EntryPolicy="NEW-largest-native-polygon-center-v1"}))));
Check("selection false native kind refused",()=>Reject(()=>Compile(Row(row with{ExperimentalNavigation=selected with{Kind=NewConfiguredWorldNavigationPolicy.NativeKind}}))));
Check("selection radius policy rename refused",()=>Reject(()=>Compile(Row(row with{ExperimentalNavigation=selected with{Rule="NEW-radius-0.5"}}))));
Check("selection altered entry refused",()=>Reject(()=>Compile(Row(row with{ExperimentalNavigation=selected with{EntryX=14.18,EntryZ=13.43}}))));
Check("selection changed revision refused",()=>Reject(()=>Compile(config with{UnityRevision=new string('a',40)})));
Check("selection changed candidate pin refused",()=>Reject(()=>Compile(Row(row with{ExperimentalNavigation=selected with{ArtifactSha256=new string('a',64)}}))));
Check("missing candidate reader refused",()=>Reject(()=>NewConfiguredWorldCatalog.Compile(testBytes,Native)));
Check("candidate tamper refused",()=>Reject(()=>Compile(config,road:[1,2,3])));
Check("candidate empty and oversized refused",()=>{Reject(()=>NewConfiguredWorldRoadNavigationAdapter.Compile(row,config.Profile,config.UnityRevision,Array.Empty<byte>()));Reject(()=>NewConfiguredWorldRoadNavigationAdapter.Compile(row,config.Profile,config.UnityRevision,new byte[2*1024*1024+1]));});
Check("candidate snapshot caller buffer mutation harmless",()=>{var bytes=(byte[])candidate.Clone();var value=NewConfiguredWorldRoadNavigationAdapter.Compile(row,config.Profile,config.UnityRevision,bytes);Array.Fill(bytes,(byte)0);Need(value.Contains(x,z));});
Check("positive radius and height explicitly rejected",()=>{Reject(()=>nav.Contains(x,z,.5));Reject(()=>nav.Contains(x,z,0,true));Reject(()=>nav.FindPath(x,z,x,z,.5));Reject(()=>nav.TryResolvePointStep(x,z,x,z,out _,0,true));});
Check("outside/nonfinite refused without snapping",()=>Need(!nav.Contains(double.NaN,z)&&!nav.Contains(10000,10000)&&nav.FindPath(x,z,10000,10000) is null));
Check("entry sourceY preserved",()=>Need(enabled.TryResolveMovementStep(168,x,z,x,z,out var p)&&p.X==x&&p.Y==0&&p.Z==z));
Check("float target is revalidated",()=>Need(nav.TryResolveFloatPointStep(x,z,x,z,out var p)&&p.X==(double)(float)x&&p.Z==(double)(float)z));
Check("restrictions cannot add candidate while pending",()=>Reject(()=>pending.WithPlayableRestriction(pending.PlayableMaps.Select(m=>m.ClientMapId).Append(168u).ToHashSet())));
Check("restrictions can remove experimental map",()=>{var c=enabled.WithPlayableRestriction(original.PlayableMaps.Select(m=>m.ClientMapId).ToHashSet());Need(c.PlayableMaps.Count==29&&!c.Contains(168,x,z));});
Check("client default rejects candidate roster",()=>Reject(()=>NewConfiguredWorldNavigationPolicy.ValidateRuntimeMapSet(config,[25,168])));
Check("client exact test accepts candidate roster",()=>NewConfiguredWorldNavigationPolicy.ValidateRuntimeMapSet(config,[25,168],NewConfiguredWorldNavigationUse.IsolatedMap168PointRoadTest));
Check("client unknown/duplicate roster refused",()=>{Reject(()=>NewConfiguredWorldNavigationPolicy.ValidateRuntimeMapSet(config,[25,25]));Reject(()=>NewConfiguredWorldNavigationPolicy.ValidateRuntimeMapSet(config,[65535]));});
Check("native bundle validator not relaxed for NEW schema",()=>{using var a=JsonDocument.Parse(map);using var b=JsonDocument.Parse(candidate);using var c=NewMapBundleIdentityContract.ParseSidecar(ground);using var d=NewMapBundleIdentityContract.ParseSidecar(rendering);Reject(()=>NewMapBundleIdentityContract.Validate(a.RootElement,b.RootElement,c.RootElement,d.RootElement));});
Check("four sidecar real98 textures integrity, not runtime acceptance",()=>{var audit=Audit();Need(audit.TextureCount==98&&!audit.RuntimeAdmitted);});
Check("map bytes tamper refused",()=>Reject(()=>Audit(m:[1])));
Check("navigation bytes tamper refused",()=>Reject(()=>Audit(n:[1])));
Check("ground bytes tamper refused",()=>Reject(()=>Audit(g:[1])));
Check("rendering bytes tamper refused",()=>Reject(()=>Audit(v:[1])));
Check("texture bytes tamper refused",()=>Reject(()=>Audit(texture:_=>[1])));
Check("four sidecar missing pins refused",()=>Reject(()=>Audit(row with{ExperimentalNavigation=selected with{Bundle=null}})));
Check("forged map scene despite rehash refused",()=>{var b=Change(map,m=>m["sources"]![NewConfiguredWorldNavigationPolicy.SourceScene]=new string('a',64));Reject(()=>Audit(row with{ExperimentalNavigation=selected with{Bundle=selected.Bundle! with{MapSha256=Sha(b)}}},m:b));});
Check("forged map mesh despite rehash refused",()=>{var b=Change(map,m=>m["sources"]!["Assets/Mesh/pb_Mesh248494_0.asset"]=new string('a',64));Reject(()=>Audit(row with{ExperimentalNavigation=selected with{Bundle=selected.Bundle! with{MapSha256=Sha(b)}}},m:b));});
Check("texture traversal refused before callback",()=>{var b=Change(map,m=>m["textures"]!.AsObject().First().Value!["path"]="res://assets/maps/textures/../../escape.png");int reads=0;Reject(()=>Audit(row with{ExperimentalNavigation=selected with{Bundle=selected.Bundle! with{MapSha256=Sha(b)}}},m:b,texture:_=>{reads++;return[1];}));Need(reads==0);});
Check("embedded fake native claim despite rehash refused",()=>{var b=Change(map,m=>m["navigation"]!["kind"]=NewConfiguredWorldNavigationPolicy.NativeKind);Reject(()=>Audit(row with{ExperimentalNavigation=selected with{Bundle=selected.Bundle! with{MapSha256=Sha(b)}}},m:b));});
var groundSamples=new List<object>();
Check("unified entry has nine real source-ground samples",()=>{using var d=NewMapBundleIdentityContract.ParseSidecar(ground);var sampler=SourceGroundSampler.FromJson(d.RootElement);foreach(double dx in new[]{-.05,0,.05})foreach(double dz in new[]{-.05,0,.05}){Need(nav.Contains(x+dx,z+dz)&&sampler.TrySampleActorGround(new((float)(x+dx),0,(float)(z+dz)),out _));sampler.TrySampleActorGround(new((float)(x+dx),0,(float)(z+dz)),out float y);groundSamples.Add(new{X=x+dx,Z=z+dz,SourceGroundY=y});}});
int routes=0,steps=0;
Check("all250 real triangles reachable with source-validated double movement",()=>{using var d=JsonDocument.Parse(candidate);var vv=d.RootElement.GetProperty("geometry").GetProperty("verticesUnityXYZ");var ii=d.RootElement.GetProperty("geometry").GetProperty("triangleIndices");for(int i=0;i<ii.GetArrayLength();i+=3){int a=ii[i].GetInt32()*3,b=ii[i+1].GetInt32()*3,c=ii[i+2].GetInt32()*3;double tx=(vv[a].GetDouble()+vv[b].GetDouble()+vv[c].GetDouble())/3,tz=(vv[a+2].GetDouble()+vv[b+2].GetDouble()+vv[c+2].GetDouble())/3;var path=enabled.FindAuthoritativePath(168,x,z,tx,tz);Need(path is not null);double px=x,pz=z;foreach(var p in path!){double len=Math.Sqrt((p.X-px)*(p.X-px)+(p.Z-pz)*(p.Z-pz));int n=Math.Max(1,(int)Math.Ceiling(len/.075));double fx=px,fz=pz;for(int j=1;j<=n;j++){double qx=fx+(p.X-fx)*j/n,qz=fz+(p.Z-fz)*j/n;Need(enabled.TryResolveMovementStep(168,px,pz,qx,qz,out var resolved));Need(nav.TryGetHeight(qx,qz,out double y)&&resolved.Y==y);px=qx;pz=qz;steps++;}}routes++;}});
Check("guide roundtrip168-to25-and-back retains namespace and fences",()=>{var travel=new NewConfiguredWorldTravel(enabled,[]);var start=enabled.Entry(168);var a=travel.Prepare(start,"NEW-guide:168:25",start.MapEpoch,start.Revision);travel.ValidateCommit(start,a);Need(a.After.ClientMapId==25);var b=travel.Prepare(a.After,"NEW-guide:25:168",a.After.MapEpoch,a.After.Revision);travel.ValidateCommit(a.After,b);Need(b.After.ClientMapId==168&&b.After.X==x&&b.After.Z==z);Reject(()=>travel.Prepare(b.After,"NEW-guide:168:25",1,1));});
string saveRoot=Path.Combine(root,"new-configured-world-npc-interaction-20261026","build/test-saves",Guid.NewGuid().ToString("N"));Directory.CreateDirectory(saveRoot);
Dictionary<string,string> HashSave(string path)=>Directory.GetFiles(path).ToDictionary(p=>Path.GetFileName(p)!,p=>Sha(File.ReadAllBytes(p)))!;
Check("old native29 save retained byte-for-byte on config mismatch",()=>{string dir=Path.Combine(saveRoot,"native29");using(var save=new NewConfiguredWorldSave(dir,original,25))Need(save.Position.ClientMapId==25);var before=HashSave(dir);Reject(()=>{using var save=new NewConfiguredWorldSave(dir,enabled,168);});Need(before.OrderBy(p=>p.Key).SequenceEqual(HashSave(dir).OrderBy(p=>p.Key)));using var again=new NewConfiguredWorldSave(dir,original,25);Need(again.Position.ClientMapId==25);});
Check("new isolated save persists168 and roundtrip without reset",()=>{string dir=Path.Combine(saveRoot,"road168");using(var save=new NewConfiguredWorldSave(dir,enabled,168)){var travel=new NewConfiguredWorldTravel(enabled,[]);var a=travel.Prepare(save.Position,"NEW-guide:168:25",1,1);save.Commit(a.After);var b=travel.Prepare(save.Position,"NEW-guide:25:168",a.After.MapEpoch,a.After.Revision);save.Commit(b.After);}using var resumed=new NewConfiguredWorldSave(dir,enabled,25);Need(resumed.Position.ClientMapId==168&&resumed.Position.X==x);});
Check("legacy ordinary or Blade directory never imported",()=>{string dir=Path.Combine(saveRoot,"legacy");Directory.CreateDirectory(dir);File.WriteAllText(Path.Combine(dir,"players.json"),"{\"legacy\":true}");var before=HashSave(dir);Reject(()=>{using var save=new NewConfiguredWorldSave(dir,enabled,168);});Need(before.OrderBy(p=>p.Key).SequenceEqual(HashSave(dir).OrderBy(p=>p.Key)));});
int visualFrames=0,boundaryTargets=0,quantizedOutside=0,oldGroundMiss=0;
Check("NEW double60FPS presentation all252 boundaries no corner-chord or speed violation",()=>
{
    using var d=JsonDocument.Parse(candidate);var vv=d.RootElement.GetProperty("geometry").GetProperty("verticesUnityXYZ");
    using var gd=NewMapBundleIdentityContract.ParseSidecar(ground);var sampler=SourceGroundSampler.FromJson(gd.RootElement);
    for(int i=0;i<vv.GetArrayLength();i+=3)
    {
        double tx=vv[i].GetDouble(),tz=vv[i+2].GetDouble();
        if(!nav.Contains((float)tx,(float)tz))quantizedOutside++;
        if(!sampler.TrySampleActorGround(new((float)tx,0,(float)tz),out _))oldGroundMiss++;
        var motion=new NewConfiguredPointRoadPresentationMotion(nav,x,z);motion.Retarget(tx,tz);int n=0;
        while(motion.Moving)
        {
            var before=motion.Position;var p=motion.Advance(1d/60);
            Need(nav.ContainsSegment(before.X,before.Z,p.X,p.Z));
            Need(Math.Sqrt((p.X-before.X)*(p.X-before.X)+(p.Z-before.Z)*(p.Z-before.Z))<=.100000001);
            Need(nav.TryGetHeight(p.X,p.Z,out double yy)&&p.Y==yy);
            if(++n>2000)throw new Exception("presentation did not finish");visualFrames++;
        }
        Need(motion.Position.X==tx&&motion.Position.Z==tz);boundaryTargets++;
    }
});
Check("NEW presentation rejects outside retarget and nonfinite frame",()=>{var motion=new NewConfiguredPointRoadPresentationMotion(nav,x,z);Reject(()=>motion.Retarget(10000,10000));Reject(()=>motion.Advance(double.NaN));Reject(()=>motion.Advance(-1));Need(motion.Position.X==x&&motion.Position.Z==z);});
Check("NEW per-frame presentation is isolated from original29 ActorView interpolation",()=>
{
    string main=File.ReadAllText(Path.Combine(overlay,"client/Business/New_ConfiguredWorldMain.cs"));
    Need(main.Contains("AdvanceConfiguredRoadPresentation(delta)")&&main.Contains("TargetConfiguredRoadPresentation(next.X,next.Z)")&&main.Contains("noStateSeconds>.3&&!map.UsesExperimentalPointRoad")&&!main.Contains("map.RenderActorPosition(new((float)position.X"));
});
Check("production config unchanged after all tests",()=>Need(Sha(File.ReadAllBytes(basePath))==Sha(baseline)));
var report=new{Passed=failures.Count==0,Checks=names.Count,Failures=failures,NativeMaps=original.PlayableMaps.Count,ExplicitTestMaps=enabled.PlayableMaps.Count,ProductionConfigSha256=Sha(baseline),TestConfigSha256=Sha(testBytes),RealTriangleRoutes=routes,AuthoritativeSteps=steps,PresentationBoundaryTargets=boundaryTargets,PresentationFrames=visualFrames,QuantizedBoundaryOutside=quantizedOutside,OldGroundRayMisses=oldGroundMiss,GroundSamples=groundSamples,EngineExecuted=false,LegacySaveMigration=false};
File.WriteAllText(Path.Combine(root,"new-configured-world-npc-interaction-20261026","results/compatibility168-results.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(report));return failures.Count==0?0:1;
