using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;

// Service-level integration only. No BusinessServer constructor, socket, login,
// network writer, or native renderer claim. Every skill payload is produced by
// real CombatTestService.View and the SAME production decorator used by the Host.
if (args.Length != 2) throw new ArgumentException("SOURCE_ROOT UNIQUE_OUTPUT_DIRECTORY");
string sourceRoot = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]);
if (Directory.Exists(output) || File.Exists(output)) throw new InvalidOperationException("fresh_output_required");
Directory.CreateDirectory(output);
var assertions = new List<string>();
var pages = new List<object>();
string movementSession = "", movementPayloadBase64 = "", movementSha256 = "";
var hostAssembly = typeof(BusinessServer).Assembly;
string hostPath = hostAssembly.Location;
string Hash(byte[] b) => Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
void Check(bool ok, string label)
{
    if (!ok) throw new InvalidOperationException("FAIL " + label);
    assertions.Add(label); Console.WriteLine("PASS SOURCE_IDENTITY " + label);
}
object FileIdentity(string path) => new { path, sha256 = Hash(File.ReadAllBytes(path)) };
var producer = new {
    HostAssemblySha256 = Hash(File.ReadAllBytes(hostPath)),
    Mvid = hostAssembly.ManifestModule.ModuleVersionId.ToString(),
    HostAssemblyPath = hostPath,
    TestAssemblySha256 = Hash(File.ReadAllBytes(Assembly.GetExecutingAssembly().Location)),
    sources = new[] {
        FileIdentity(Path.Combine(sourceRoot,"server-business/Online/BusinessServer.CombatTestIntegration.cs")),
        FileIdentity(Path.Combine(sourceRoot,"server-business/Online/CombatTest/CombatTestService.cs")),
        FileIdentity(Path.Combine(sourceRoot,"tests/CombatTestNpc/QaEnvironment.cs")),
        FileIdentity(Path.Combine(sourceRoot,"shared/CombatTestProtocol.cs"))
    }
};
bool passed = false; string? error = null;
try
{
    QaEnvironment.Initialize(sourceRoot);
    var clock = new SourceIdentityClock();
    var rules = CombatTestCombatRules.Load(null);
    using var store = QaEnvironment.OpenStore(Path.Combine(output,"private-test-store"),true,rules);
    var caller = new CombatTestCaller(1,1,"sourceidentity",1);
    var service = new CombatTestService(store,true,
        (who,_) => who == caller ? null : "qa_owner_mismatch",
        who => who == caller ? null : "qa_contact_mismatch", () => true,clock);
    QaEnvironment.HookService(service,rules,clock);
    // QaEnvironment's source/item projection predates the Host's field menu.
    // Preserve its real state and use the exact production field-menu shape.
    // This QA adapter does not synthesize skills, IDs, HP, map or combat state.
    var projectState = service.DecorateState!;
    service.DecorateState = (state,id,view) => projectState(state,id,view) with {
        Menu=view.Map==105 ? [new("travel-return",view.Hp<=0?"复活回泉州（测试）":"返回泉州",true),
                             new("reset-monsters","重置测试怪物",view.Hp>0)] : view.Menu
    };
    // This is deliberately the only skill decorator assignment in this test.
    service.DecorateSkill = (state,id,view) => BusinessServer.DecorateCombatTestSkill(state,id,view,rules);
    var credential = PasswordCredentials.Create(Guid.NewGuid().ToString("N"));
    store.State.Accounts.Add(caller.Account,new() { Username=caller.Account,Salt=credential.Salt,PasswordHash=credential.Hash });
    store.Save();
    string nonce = AdventureInitialPolicy.Digest("source-identity-local-service-fixture");
    uint created = store.CreateAdventurePlayer(caller.Account,AdventureInitialPolicy.CreationKey(caller.Account,nonce),nonce,
        AdventureInitialPolicy.RequestDigest("源映射核验",1011,"male"),"源映射核验",1011,"male",clock.GetUtcNow(),(_,_)=>()=>{});
    Check(created == caller.CharacterId,"fresh_canonical_character_created_by_store");
    int sequence = 100;
    CombatTestReply Act(string action,Func<CombatTestActionRequest,CombatTestActionRequest>? configure=null)
    {
        clock.Advance(1000);
        if (CombatTestService.RequiresNpc(action)) Check(service.Open(caller) is {Accepted:true,Saved:true},"real_menu_"+action);
        var before = service.View(caller) ?? throw new InvalidOperationException("service_view_missing");
        var q = new CombatTestActionRequest {
            RequestId=(++sequence).ToString("x32"),OperationId=sequence.ToString("x32"),Action=action,
            Generation=caller.Generation,ExpectedActorRevision=before.ActorRevision,ExpectedPlayerRevision=before.PlayerRevision,
            ExpectedTestRevision=before.Revision,MenuToken=before.MenuToken
        };
        if (configure is not null) q=configure(q);
        var result=service.Command(caller,q);
        Check(result is {Accepted:true,Saved:true,WasReplay:false},"real_durable_command_"+action+":"+result.Code);
        return new CombatTestReply {RequestId=q.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=result.Accepted,
            Saved=result.Saved,WasReplay=result.WasReplay,Code=result.Code,State=service.View(caller)};
    }
    Act("level-60"); Act("learn-all-skills"); var equipment=Act("grant-equipment");
    var glove=equipment.State!.Items.Single(i=>i.Genre==0&&i.WeaponType==0);
    Act("equip",q=>q with {ItemInstanceId=glove.InstanceId,ItemGeneration=glove.Generation,EquipmentSlot=2});
    Act("travel-out",q=>q with {TargetMap=105});
    var movementService=new AdventureMovementService(store.State,QaEnvironment.Maps.QuanzhouNavigation,store.Save,_=>null,clock,QaEnvironment.Maps);
    var movement=movementService.Bind(caller.CharacterId,caller.PeerId);
    movementSession=movement.Session;
    byte[] movementPayload=WireJson.Encode(movement);
    movementPayloadBase64=Convert.ToBase64String(movementPayload); movementSha256=Hash(movementPayload);
    File.WriteAllBytes(Path.Combine(output,"movement.json"),movementPayload);
    Check(movement is {Saved:true,Moving:false,GsMap:105},"actual_movement_service_saved_owner_binding");
    var first=service.View(caller) ?? throw new InvalidOperationException("real_page_zero_missing");
    int pageSize = CombatTestContract.PageSizeFor(first.Combat?.DeploymentId);
    Check(first is {Map:105,LearnedSkillCount:1245,EquippedWeaponType:0,Combat:not null} && first.SkillPageCount == (first.LearnedSkillCount + pageSize - 1) / pageSize,"real_learn_all_pages_and_glove_equipment");
    var decodedPages=new List<CombatTestReply>();
    Directory.CreateDirectory(Path.Combine(output,"pages"));
    for(int page=0;page<first.SkillPageCount;page++)
    {
        var state=service.View(caller,page) ?? throw new InvalidOperationException("real_page_missing:"+page);
        var reply=new CombatTestReply {RequestId=(++sequence).ToString("x32"),RequestOpcode=CombatTestOp.StateRequest,
            Accepted=true,Saved=service.IsSaved,State=state};
        byte[] payload=WireJson.Encode(reply);
        Check(payload.Length<=FrameCodec.MaxPayload,"wire_page_budget_"+page);
        string relative=$"pages/page-{page:D2}.reply.json";
        File.WriteAllBytes(Path.Combine(output,relative),payload);
        pages.Add(new {opcode=CombatTestOp.Reply,payloadBase64=Convert.ToBase64String(payload),sha256=Hash(payload),file=relative});
        decodedPages.Add(WireJson.Decode<CombatTestReply>(payload));
    }
    var all=decodedPages.SelectMany(r=>r.State!.Skills).ToArray();
    Check(all.Length==1245&&all.Select(s=>s.SkillId).Distinct().Count()==1245,"actual_encoded_pages_complete_unique");
    Check(decodedPages.All(r=>r is {Accepted:true,Saved:true,WasReplay:false}&&r.State!.CharacterId==caller.CharacterId&&
        r.State.Generation==caller.Generation&&r.State.LearnedSkillsSha256==first.LearnedSkillsSha256&&
        r.State.SkillCatalogSha256==first.SkillCatalogSha256),"encoded_page_owner_hash_continuity");
    foreach(var pair in new[]{(Gs:35,Client:11069),(Gs:36,Client:11070),(Gs:38,Client:11072),(Gs:39,Client:11073)})
    {
        var skill=all.Single(s=>s.SkillId==pair.Gs);
        Check(skill.SourceClientSkillId==pair.Client,"real_production_source_mapping_"+pair.Gs+"_"+pair.Client);
        Check(skill is {Executable:true,ExecutionKind:"test-proxy-single-impact",Level:1,WeaponRequirement:1},"real_execution_weapon_level_"+pair.Gs);
    }
    Check(all.Single(s=>s.SkillId==39).VisualCoverage=="unbound","39_legacy_coverage_label_not_used_as_admission");
    Check(all.Single(s=>s.SkillId==35).VisualCoverage=="original-main-stage-only"&&
          all.Single(s=>s.SkillId==36).VisualCoverage=="original-main-stage-only","35_36_coverage_unchanged");
    Check(all.Single(s=>s.SkillId==38).VisualCoverage=="original-chant-ready-hit-damage-sound-go-unbound","38_male_source_coverage_go_explicitly_unbound");
    var ranmu=all.Single(s=>s.SkillId==27);
    Check(ranmu.SourceClientSkillId==11037,"real_production_source_mapping_27_11037");
    Check(ranmu is {Executable:true,ExecutionKind:"test-proxy-single-impact",Level:1,WeaponRequirement:8},"real_execution_blade_requirement_level_27");
    Check(ranmu.VisualCoverage=="original-chant-ready-go-hit-empty-missile-unbound","27_male_source_coverage_empty_go_hit_missile_unbound");
    var tumo=all.Single(s=>s.SkillId==2359);
    Check(tumo.SourceClientSkillId==1038,"real_production_source_mapping_2359_1038");
    Check(tumo is {Executable:true,ExecutionKind:"test-proxy-single-impact",Level:1,WeaponRequirement:8},"real_execution_blade_requirement_level_2359");
    Check(tumo.VisualCoverage=="original-chant-channel-ready-go-hit-missile-empty","2359_male_source_coverage_ready_go_hit_missile_empty");
    var yangyan=all.Single(s=>s.SkillId==2458);
    Check(yangyan.SourceClientSkillId==11926,"real_production_source_mapping_2458_11926");
    Check(yangyan is {Executable:true,ExecutionKind:"test-proxy-single-impact",Level:1,WeaponRequirement:8},"real_execution_blade_requirement_level_2458");
    Check(yangyan.VisualCoverage=="original-chant-ready-go-hit-missile-sound-empty","2458_male_exact_empty_fx_sound_coverage");
    Check(all.Where(s=>s.SkillId is 2465 or 2481).All(s=>s.SourceClientSkillId is null && s.VisualCoverage=="unbound"),"derived_children_no_root_visual_mapping");
    BusinessStore.Validate(store.State); store.ValidateCombatTestExtra!(store.State);
    Check(!service.Faulted&&service.IsSaved,"actual_store_validation_and_saved_service");
    passed=true;
}
catch(Exception e) { error=e.ToString(); Console.Error.WriteLine(error); }
var manifest=new {
    schema="combat-skill-source-pages-v1",passed,checks=assertions.Count,assertions,pages,movementSession,movementPayloadBase64,movementSha256,producer,
    scope="Production CombatTestService durable commands and paged View using the shared BusinessServer.DecorateCombatTestSkill, then original WireJson encoding. QA account/contact/owner delegates, no-op NPC membership, and exact production-shaped field-menu adapter. Map105, monsters and movement come from actual durable travel-out and movement Bind. No Host constructor, TCP/authentication/writer, Client decoder, or visual execution claim.",
    actualServicePages=true,actualProductionDecorator=true,actualDurableServiceCommands=true,
    fullBusinessServerConstructor=false,networkAuthentication=false,nativeVisualExecution=false,actualCasts=false,error
};
File.WriteAllText(Path.Combine(output,"manifest.json"),JsonSerializer.Serialize(manifest,new JsonSerializerOptions{WriteIndented=true}));
return passed?0:1;

internal sealed class SourceIdentityClock:TimeProvider
{
    private long ticks=new DateTimeOffset(2026,10,12,12,0,0,TimeSpan.Zero).Ticks-DateTimeOffset.UnixEpoch.Ticks;
    public override long TimestampFrequency=>TimeSpan.TicksPerSecond;
    public override long GetTimestamp()=>ticks;
    public override DateTimeOffset GetUtcNow()=>DateTimeOffset.UnixEpoch.AddTicks(ticks);
    internal void Advance(int ms)=>ticks=checked(ticks+(long)ms*TimeSpan.TicksPerMillisecond);
}
