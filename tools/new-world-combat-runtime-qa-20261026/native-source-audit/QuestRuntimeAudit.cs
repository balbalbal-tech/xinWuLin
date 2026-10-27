using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;

var root=Path.GetFullPath(args[0]);var mode=args.Length>1?args[1]:"generate";
string task=Path.Combine(root,"new-world-quest1201-interaction-qa-20261026"),integration=Path.Combine(root,"experimental-road170-profile-integration-20261026");
string cfg=Path.Combine(integration,"overlay/config/configured-world/maps.NEW168-170.v1.json");
string originalCfg=Path.Combine(root,"semantic-integration-20261025/src/config/configured-world/maps.v1.json");
string assets=Path.Combine(root,"configured-world-client-build-20261026/assets/maps");
var roadFiles=new Dictionary<uint,string>{[168]=Path.Combine(root,"experimental-road-profile-integration-20261026/overlay/docs/experimental-road-profile/NEW-navigation168.json"),[170]=Path.Combine(root,"map170-road-navigation-20261026/NEW-navigation170.json")};
var renderDirs=new Dictionary<uint,string>{[168]=Path.Combine(root,"map168-render-source-recovery-20261026/overlay/client/assets/maps/10168_yanzhixiaozhu"),[170]=Path.Combine(root,"map170-render-source-recovery-20261026/overlay/client/assets/maps/10170_dongfanghuazhu")};
byte[] ReadNative(NewConfiguredMap m)=>File.ReadAllBytes(Path.Combine(assets,m.ResourceName,"navigation.json.gz"));
var catalog=NewConfiguredWorldCatalog.Compile(File.ReadAllBytes(cfg),ReadNative,m=>File.ReadAllBytes(roadFiles[m.ClientMapId]),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest);
var original=NewConfiguredWorldCatalog.Compile(File.ReadAllBytes(originalCfg),ReadNative);
var geometries=new Dictionary<uint,G>();
foreach(var (id,path) in roadFiles){
 using var doc=JsonDocument.Parse(File.ReadAllBytes(path));var geometry=doc.RootElement.GetProperty("geometry");var vv=geometry.GetProperty("verticesUnityXYZ");var ix=geometry.GetProperty("triangleIndices").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
 var vertices=Enumerable.Range(0,vv.GetArrayLength()/3).Select(i=>new P(vv[i*3].GetDouble(),vv[i*3+2].GetDouble())).ToArray();
 var ys=Enumerable.Range(0,vv.GetArrayLength()/3).Select(i=>vv[i*3+1].GetDouble()).ToArray();
 geometries.Add(id,new(catalog.ExperimentalNavigationForEvaluation(id)??throw new Exception("missing_actual_road"),vertices,ix,ys.Min(),ys.Max()));
}
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true};
double Dist(P a,P b)=>Math.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Z-b.Z)*(a.Z-b.Z));
List<P>? Route(uint id,P a,P b)=>catalog.FindAuthoritativePath(id,a.X,a.Z,b.X,b.Z)?.Select(p=>new P(p.X,p.Z)).ToList();
var nativeEvidence=new List<object>();
if(original.NativeNavigationCount!=29||catalog.NativeNavigationCount!=29||catalog.PlayableMaps.Count!=31)throw new Exception("29_native_plus_two_explicit_roads_required");
foreach(var m in original.PlayableMaps){var row=catalog.RequirePlayable(m.ClientMapId);var oldStatus=original.NavigationStatus(m.ClientMapId);var status=catalog.NavigationStatus(m.ClientMapId);
 if(!status.OriginalNativeNavigation||status.Kind!=oldStatus.Kind||row.NavigationSha256!=m.NavigationSha256||row.EntryX!=m.EntryX||row.EntryZ!=m.EntryZ)throw new Exception("native_map_changed:"+m.ClientMapId);
 nativeEvidence.Add(new{m.ClientMapId,m.ResourceName,m.NavigationSha256,status.Kind,status.OriginalNativeNavigation,entryEqual=true});}
double SegmentDistance(P p,P a,P b){double dx=b.X-a.X,dz=b.Z-a.Z,d=dx*dx+dz*dz,u=d<1e-30?0:Math.Clamp(((p.X-a.X)*dx+(p.Z-a.Z)*dz)/d,0,1);return Dist(p,new(a.X+u*dx,a.Z+u*dz));}
double RoadDistance(uint id,P p){var g=geometries[id];var road=g.Road;var ix=g.Indices;var vertices=g.Vertices;if(road.Contains(p.X,p.Z))return 0;double d=double.PositiveInfinity;for(int i=0;i<ix.Length;i+=3)for(int j=0;j<3;j++)d=Math.Min(d,SegmentDistance(p,vertices[ix[i+j]],vertices[ix[i+(j+1)%3]]));return d;}
double FloatAllowance(P p)=>Math.Max(1e-7,2*Math.Max(Math.Abs((double)MathF.BitIncrement((float)p.X)-(float)p.X),Math.Abs((double)MathF.BitIncrement((float)p.Z)-(float)p.Z)));
bool RenderSegmentRepresentable(uint id,P from,P to,out double firstGap){
 var g=geometries[id];var ix=g.Indices;var vertices=g.Vertices;
 double allowance=Math.Max(FloatAllowance(from),FloatAllowance(to));var intervals=new List<(double Lo,double Hi)>();
 double Cross(P a,P b,P p)=>(b.X-a.X)*(p.Z-a.Z)-(b.Z-a.Z)*(p.X-a.X);
 for(int i=0;i<ix.Length;i+=3){double lo=0,hi=1;bool valid=true;
  for(int j=0;j<3;j++){var a=vertices[ix[i+j]];var b=vertices[ix[i+(j+1)%3]];double start=Cross(a,b,from)-allowance*Dist(a,b),delta=Cross(a,b,to)-Cross(a,b,from);
   if(Math.Abs(delta)<1e-20){if(start>0){valid=false;break;}}
   else{double t=-start/delta;if(delta>0)hi=Math.Min(hi,t);else lo=Math.Max(lo,t);if(lo>hi){valid=false;break;}}
  }if(valid&&hi>=0&&lo<=1)intervals.Add((Math.Max(0,lo),Math.Min(1,hi)));
 }
 double covered=0;foreach(var interval in intervals.OrderBy(v=>v.Lo)){if(interval.Lo>covered+1e-10){firstGap=covered;return false;}covered=Math.Max(covered,interval.Hi);if(covered>=1-1e-10){firstGap=1;return true;}}
 firstGap=covered;return false;
}

if(mode=="audit"){
 var errors=new List<object>();var representational=new List<object>();int serverCount=0,renderCount=0,acceptedRoutes=0,renderSegments=0,representationalSegments=0;var entries=new List<(uint Map,long Epoch,P Point)>();var serverMaps=new Dictionary<uint,int>();var renderMaps=new Dictionary<uint,int>();P? current=null,pendingStart=null,routeStart=null;List<P>? pending=null,active=null;uint map=0;long epoch=0,revision=0;double lastProgress=0;
 foreach(string line in File.ReadLines(args[3])){
  var row=JsonDocument.Parse(line).RootElement;string? direction=row.GetProperty("direction").GetString();int opcode=row.GetProperty("opcode").GetInt32();var payload=row.GetProperty("payload");
  if(direction=="c2s"&&opcode==63002&&current is not null){pendingStart=current;pending=Route(map,current,new(payload.GetProperty("targetX").GetDouble(),payload.GetProperty("targetZ").GetDouble()));continue;}
  if(direction=="s2c"&&opcode==63005){pending=null;pendingStart=null;continue;}
  if(direction!="s2c"||opcode is not(63001 or 63003))continue;
  var pos=payload.GetProperty("position");uint nextMap=pos.GetProperty("clientMapId").GetUInt32();long nextEpoch=pos.GetProperty("mapEpoch").GetInt64(),nextRevision=pos.GetProperty("revision").GetInt64();var point=new P(pos.GetProperty("x").GetDouble(),pos.GetProperty("z").GetDouble());serverCount++;serverMaps[nextMap]=serverMaps.GetValueOrDefault(nextMap)+1;
  if(!catalog.Contains(nextMap,point.X,point.Z))errors.Add(new{type="authoritative_double_outside",nextMap,point});
  if(nextMap!=map||nextEpoch!=epoch){entries.Add((nextMap,nextEpoch,point));active=null;pending=null;routeStart=null;lastProgress=0;}
  else if(nextRevision>revision&&pending is not null){active=pending;routeStart=pendingStart;pending=null;lastProgress=0;acceptedRoutes++;}
  if(active is not null&&routeStart is not null){double best=double.PositiveInfinity,progress=0,total=0;P a=routeStart;foreach(var b in active){double len=Dist(a,b),dx=b.X-a.X,dz=b.Z-a.Z,u=len<1e-12?0:Math.Clamp(((point.X-a.X)*dx+(point.Z-a.Z)*dz)/(len*len),0,1);double d=Dist(point,new(a.X+u*dx,a.Z+u*dz));if(d<best){best=d;progress=total+u*len;}total+=len;a=b;}
   if(best>.002||progress+.002<lastProgress)errors.Add(new{type="authoritative_not_ordered_accepted_route",nextMap,point,best,progress,lastProgress});lastProgress=Math.Max(lastProgress,progress);}
  current=point;map=nextMap;epoch=nextEpoch;revision=nextRevision;
 }
 using var trace=JsonDocument.Parse(File.ReadAllBytes(args[2]));P? last=null;uint lastMap=0;long lastInstance=0,lastFrame=-1;
 foreach(var sample in trace.RootElement.GetProperty("samples").EnumerateArray()){
  uint id=sample.GetProperty("mapId").GetUInt32();var xyz=sample.GetProperty("hero");var point=new P(xyz[0].GetDouble(),-xyz[2].GetDouble());long instance=sample.GetProperty("heroInstanceId").GetInt64(),frame=sample.GetProperty("frame").GetInt64();renderCount++;renderMaps[id]=renderMaps.GetValueOrDefault(id)+1;
  if(geometries.ContainsKey(id)){double d=RoadDistance(id,point),allowance=FloatAllowance(point);if(d>allowance)errors.Add(new{type="render_road_distance_beyond_float_representation",point,d,allowance});else if(d>0)representational.Add(new{point,d,allowance});
   double sourceY=0;var geometry=geometries[id];if(!geometry.Road.TryGetHeight(point.X,point.Z,out sourceY))sourceY=Math.Clamp(xyz[1].GetDouble()-.29,geometry.MinY,geometry.MaxY);
   if(Math.Abs(xyz[1].GetDouble()-(sourceY+.29))>.0001)errors.Add(new{type="render_height_mismatch",actual=xyz[1].GetDouble(),expected=sourceY+.29});
  }else if(!catalog.Contains(id,point.X,point.Z))errors.Add(new{type="render_native_outside",id,point});
  if(last is not null&&lastMap==id&&lastInstance==instance){renderSegments++;
   if(frame!=lastFrame+1)errors.Add(new{type="render_frame_sampling_gap",id,lastFrame,frame});
   if(geometries.ContainsKey(id)&&!catalog.ContainsSegment(id,last.X,last.Z,point.X,point.Z)){
    // Exact interval union over the pinned original triangles, offset by only
    // two float-display ULPs. No sampled gaps and no authority-policy relaxation.
    representationalSegments++;if(!RenderSegmentRepresentable(id,last,point,out double gap))errors.Add(new{type="render_lerp_chord_cuts_road",from=last,to=point,firstUncoveredParameter=gap});
   }else if(!geometries.ContainsKey(id)&&!catalog.ContainsSegment(id,last.X,last.Z,point.X,point.Z))errors.Add(new{type="render_native_chord_outside",id,from=last,to=point});
  }last=point;lastMap=id;lastInstance=instance;lastFrame=frame;
 }
 var npcSource=NewConfiguredNpcSourceCatalog.Load(Path.Combine(root,"population-task-acceptance-matrix-20261026/runtime-source-v1/npc-readonly-source.v1.json.gz"));
 using var npcRowsDoc=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"population-task-acceptance-matrix-20261026/runtime-source-v1/npc-readonly-source.v1.json")));
 var sourceNpcs=npcRowsDoc.RootElement.GetProperty("npcs").EnumerateArray().ToDictionary(n=>n.GetProperty("entityId").GetUInt32(),n=>n.Clone());JsonElement lastAuthority=default;
 var requests=new Dictionary<(int Session,long Request),JsonElement>();int npcOpens=0,npcReads=0,npcResults=0,npcRejects=0;
 foreach(var line in File.ReadLines(args[3])){
  var row=JsonDocument.Parse(line).RootElement;int opcode=row.GetProperty("opcode").GetInt32(),session=row.GetProperty("session").GetInt32();string? direction=row.GetProperty("direction").GetString();var payload=row.GetProperty("payload");
  if(direction=="s2c"&&opcode is 63001 or 63003)lastAuthority=payload.GetProperty("position").Clone();
  if(direction=="c2s"&&opcode is 63008 or 63009){long request=payload.GetProperty("requestId").GetInt64();if(!requests.TryAdd((session,request),payload.Clone()))errors.Add(new{type="request_id_repeated_in_engine_session",session,request});if(opcode==63008)npcOpens++;else npcReads++;}
  if(direction=="s2c"&&opcode==63010){npcResults++;long request=payload.GetProperty("requestId").GetInt64();
   if(!requests.TryGetValue((session,request),out var sent)){errors.Add(new{type="npc_response_without_request",session,request});continue;}
   foreach(string field in new[]{"mapEpoch","revision","clientMapId","entityId","sourceSpawnId","prototypeId","generation","page"})if(payload.GetProperty(field).GetInt64()!=sent.GetProperty(field).GetInt64())errors.Add(new{type="npc_result_request_identity_mismatch",field,request});
   uint entityId=payload.GetProperty("entityId").GetUInt32();var sourceNpc=sourceNpcs[entityId];
   if(payload.GetProperty("sourceSpawnId").GetUInt32()!=sourceNpc.GetProperty("spawnId").GetUInt32()||payload.GetProperty("prototypeId").GetUInt32()!=sourceNpc.GetProperty("prototypeId").GetUInt32()||payload.GetProperty("clientMapId").GetUInt32()!=sourceNpc.GetProperty("mapId").GetUInt32()||payload.GetProperty("npcName").GetString()!=sourceNpc.GetProperty("name").GetString()||payload.GetProperty("sourceRecordSha256").GetString()!=sourceNpc.GetProperty("sourceRecordSha256").GetString())errors.Add(new{type="npc_result_not_exact_source_identity",request});
   var sourcePosition=sourceNpc.GetProperty("sourcePosition");double dx=lastAuthority.GetProperty("x").GetDouble()-sourcePosition.GetProperty("x").GetDouble(),dz=lastAuthority.GetProperty("z").GetDouble()-sourcePosition.GetProperty("z").GetDouble();if(dx*dx+dz*dz>4)errors.Add(new{type="npc_result_outside_authoritative_contact",request});
   string key=payload.GetProperty("choiceKey").GetString()!;if(key!=sent.GetProperty("choiceKey").GetString())errors.Add(new{type="npc_result_key_mismatch",request});
   var expected=npcSource.Page(payload.GetProperty("entityId").GetUInt32(),key,payload.GetProperty("page").GetInt32());
   var lines=payload.GetProperty("lines").EnumerateArray().Select(x=>x.GetString()!).ToArray();var choices=JsonSerializer.Deserialize<NewConfiguredNpcReadChoice[]>(payload.GetProperty("choices").GetRawText(),json)!;
   if(payload.GetProperty("sourceSha256").GetString()!=npcSource.IdentitySha256||payload.GetProperty("kind").GetString()!=expected.Kind||payload.GetProperty("title").GetString()!=expected.Title||payload.GetProperty("pages").GetInt32()!=expected.Pages||!lines.SequenceEqual(expected.Lines)||!choices.SequenceEqual(expected.Choices))errors.Add(new{type="npc_result_source_content_mismatch",request});
   if(payload.GetProperty("executionEnabled").GetBoolean()||payload.GetProperty("executionStatus").GetString()!="unsupported-read-only")errors.Add(new{type="npc_execution_must_stay_disabled",request});
   if(payload.GetProperty("menuToken").GetString()!="[REDACTED]"||!payload.TryGetProperty("menuTokenAlias",out _))errors.Add(new{type="capability_token_not_redacted",request});
  }
  if(direction=="s2c"&&opcode==63005&&payload.GetProperty("code").GetString()!.StartsWith("configured_npc_",StringComparison.Ordinal)){npcRejects++;if(!payload.TryGetProperty("npcRequestId",out var id)||!requests.ContainsKey((session,id.GetInt64())))errors.Add(new{type="npc_rejection_request_binding_missing"});}
 }
 var questRequests=new Dictionary<(int Session,long Request),(int Opcode,JsonElement Request)>();var questHigh=new Dictionary<int,long>();var commits=new List<string>();var questSnapshots=new List<object>();int questPages=0,questCancelled=0,questRejected=0;lastAuthority=default;
 const string policy="84efbffc911021c21bb663d14679bfa3ed72e1648a9c1941c733b285db9b9bb7",conditionText="[00fc00]PlayerName[-]：师傅，我已准备妥当了。",conditionHash="9bd866c7a0789892dd5635aba2156b65c4305200498ccab0825627de32042ced";
 bool Aliased(JsonElement value,string field)=>value.GetProperty(field).GetString()=="[REDACTED]"&&value.TryGetProperty(field+"Alias",out var alias)&&alias.GetString() is{} a&&a.StartsWith("token:",StringComparison.Ordinal)&&a.Length==70;
 foreach(var line in File.ReadLines(args[3])){
  var row=JsonDocument.Parse(line).RootElement;int opcode=row.GetProperty("opcode").GetInt32(),session=row.GetProperty("session").GetInt32();string? direction=row.GetProperty("direction").GetString();var payload=row.GetProperty("payload");
  if(direction=="s2c"&&opcode is 63001 or 63003)lastAuthority=payload.GetProperty("position").Clone();
  if(direction=="c2s"&&opcode is >=63011 and <=63015){long request=payload.GetProperty("requestId").GetInt64();if(request<=questHigh.GetValueOrDefault(session)||!questRequests.TryAdd((session,request),(opcode,payload.Clone())))errors.Add(new{type="quest_request_replayed_in_normal_UI",session,request});questHigh[session]=request;}
  if(direction!="s2c"||opcode!=63016)continue;
  long id=payload.GetProperty("requestId").GetInt64();if(!questRequests.TryGetValue((session,id),out var command)){errors.Add(new{type="quest_result_no_matching_request",id});continue;}
  if(payload.GetProperty("questId").GetInt32()!=1201||payload.GetProperty("version").GetInt32()!=1||payload.GetProperty("policySha256").GetString()!=policy||payload.GetProperty("mode").GetString()!="NEW-worlddb-quest1201-execution-v1")errors.Add(new{type="quest_result_policy_or_profile",id});
  string status=payload.GetProperty("status").GetString()!;
  if(status=="Cancelled"){questCancelled++;if(command.Opcode!=63015)errors.Add(new{type="quest_cancel_not_cancel_request",id});continue;}
  if(status=="Rejected"){questRejected++;continue;}
  if(status is not("Snapshot" or "PageIssued" or "Committed" or "Replayed")){errors.Add(new{type="quest_unconfirmed_outcome_in_success_run",id,status});continue;}
  var scope=payload.GetProperty("scope");var sent=command.Request;
  foreach(string field in new[]{"mapEpoch","worldRevision","clientMapId","entityId","sourceSpawnId","prototypeId","generation"})if(scope.GetProperty(field).GetInt64()!=sent.GetProperty(field).GetInt64())errors.Add(new{type="quest_scope_request_mismatch",id,field});
  uint entity=scope.GetProperty("entityId").GetUInt32();if(!sourceNpcs.TryGetValue(entity,out var sourceNpc)){errors.Add(new{type="quest_source_entity_missing",entity});continue;}
  if(entity is not(100013154 or 100013420)||scope.GetProperty("clientMapId").GetUInt32()!=1||scope.GetProperty("sourceSpawnId").GetUInt32()!=sourceNpc.GetProperty("spawnId").GetUInt32()||scope.GetProperty("prototypeId").GetUInt32()!=sourceNpc.GetProperty("prototypeId").GetUInt32()||scope.GetProperty("sourceRecordSha256").GetString()!=sourceNpc.GetProperty("sourceRecordSha256").GetString())errors.Add(new{type="quest_actual_source_npc_identity",entity});
  var sourcePos=sourceNpc.GetProperty("sourcePosition");double dx=lastAuthority.GetProperty("x").GetDouble()-sourcePos.GetProperty("x").GetDouble(),dz=lastAuthority.GetProperty("z").GetDouble()-sourcePos.GetProperty("z").GetDouble();if(dx*dx+dz*dz>2.25)errors.Add(new{type="quest_authoritative_contact_outside_1_5",id});
  if(status=="PageIssued"){
   questPages++;var page=payload.GetProperty("page");
   if(command.Opcode!=63013||sent.GetProperty("action").GetString()!="BeginTalk"||scope.GetProperty("questRevision").GetInt64()!=sent.GetProperty("expectedQuestRevision").GetInt64()||page.GetProperty("sourceGroupId").GetInt32()!=1201200||page.GetProperty("sourceDialogueId").GetInt32()!=1201200||page.GetProperty("pageIndex").GetInt32()!=0||page.GetProperty("pageCount").GetInt32()!=1||page.GetProperty("sourceText").GetString()!=conditionText||page.GetProperty("sourceTextSha256").GetString()!=conditionHash||!Aliased(page,"completionNonce")||!Aliased(page,"deliveryId"))errors.Add(new{type="quest_page_source_scope_or_nonce_redaction",id});
   continue;
  }
  var snap=payload.GetProperty("snapshot");string phase=snap.GetProperty("phase").GetString()!;long xp=snap.GetProperty("experience").GetInt64();int progress=snap.GetProperty("conditionProgress").GetInt32();
  if(phase is not("NotAccepted" or "Active" or "Ready" or "Completed")||xp!=(phase=="Completed"?70:0)||progress!=(phase is "Ready" or "Completed"?1:0))errors.Add(new{type="quest_phase_progress_experience_contract",phase,xp,progress});
  var cap=snap.GetProperty("capability");if(cap.ValueKind!=JsonValueKind.Null){string action=cap.GetProperty("action").GetString()!;if(!Aliased(cap,"opaqueToken")||cap.GetProperty("expiresAfterSeconds").GetInt32()!=30||!(action=="Accept"&&phase=="NotAccepted"&&entity==100013154||action=="BeginTalk"&&phase=="Active"&&entity==100013420||action=="Submit"&&phase=="Ready"&&entity==100013420))errors.Add(new{type="quest_capability_explicit_phase_identity",id});}
  if(status is "Committed" or "Replayed"){
   string action=sent.GetProperty("action").GetString()!;if(command.Opcode==63014)action="Talk";
   var receipt=snap.GetProperty("receipt");long expectedDelta=action=="Submit"?70:0;
   if(!receipt.GetProperty("persistenceAcknowledged").GetBoolean()||receipt.GetProperty("action").GetString()!=action||receipt.GetProperty("experienceDelta").GetInt64()!=expectedDelta||receipt.GetProperty("experienceAfter").GetInt64()!=xp||receipt.GetProperty("questRevision").GetInt64()!=scope.GetProperty("questRevision").GetInt64()||scope.GetProperty("questRevision").GetInt64()!=sent.GetProperty("expectedQuestRevision").GetInt64()+1||receipt.GetProperty("checkpointSha256").GetString()!=scope.GetProperty("checkpointSha256").GetString())errors.Add(new{type="quest_commit_requires_durable_matching_receipt",id});
   commits.Add(action);
  }
  questSnapshots.Add(new{phase,xp,progress,revision=scope.GetProperty("questRevision").GetInt64(),checkpoint=scope.GetProperty("checkpointSha256").GetString()});
 }
 bool reopened=trace.RootElement.TryGetProperty("requiresExternalHostRestartReceipt",out var rr)&&rr.GetBoolean();
 if(reopened?commits.Count!=0:!commits.SequenceEqual(new[]{"Accept","Talk","Submit"}))errors.Add(new{type="quest_actual_transition_sequence",reopened,commits});
 if(!reopened&&questPages!=4)errors.Add(new{type="quest_actual_condition_lifecycle_page_count",questPages});
 if(questSnapshots.Count==0)errors.Add(new{type="quest_snapshot_evidence_missing"});
 if(npcOpens==0||npcResults==0)errors.Add(new{type="npc_runtime_evidence_missing"});
 if(trace.RootElement.GetProperty("status").GetString()!="PASS_PENDING_COMBAT_AUDIT"||!trace.RootElement.GetProperty("checks").EnumerateArray().All(c=>c.GetProperty("passed").GetBoolean()))errors.Add(new{type="npc_probe_not_passed"});
 if(serverCount==0||renderCount==0||acceptedRoutes==0&&!reopened)errors.Add(new{type="runtime_evidence_missing"});
 Console.WriteLine(JsonSerializer.Serialize(new{status=errors.Count==0?"PASS":"FAIL",serverStrictRoadCheck=true,renderFloatRepresentationAllowanceOnly=true,renderChordCheck="analytic_original_triangle_interval_union_with_two_display_ULPs",navigationRulesRelaxed=false,serverCount,renderCount,serverMaps,renderMaps,npcOpens,npcReads,npcResults,npcRejects,taskTransitions=commits.Count,rewardWrites=commits.Count(a=>a=="Submit"),questPages,questCancelled,questRejected,questSnapshots,reopened,questCommittedActions=commits,acceptedRoutes,renderSegments,representationalSegments,representationalBoundarySamples=representational.Count,representationalExamples=representational.Take(10),errors=errors.Take(1000),errorCount=errors.Count},json));return errors.Count==0?0:1;
}
throw new Exception("audit mode required");
record P(double X,double Z);
record G(NewConfiguredWorldRoadNavigationAdapter Road,P[] Vertices,int[] Indices,double MinY,double MaxY);
