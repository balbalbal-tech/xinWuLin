using Jianxia2.Client.UI;
using Jianxia2.Shared;

int checks = 0;
void Check(bool ok, string label) { if (!ok) throw new Exception(label); ++checks; Console.WriteLine("PASS " + label); }
MobileRootMedicineItem Item(long id, uint slot) => new(id, 1, MobileRootMedicineContract.WireGuid(42,id), MobileRootMedicineContract.WireGuid(42,id),
    1, slot, MobileRootMedicineContract.InitialQuantity(id), MobileRootMedicineContract.IsHp(id) ? 34501u : 34511u);
var state = new MobileRootMedicineState { CharacterId=42, Generation=1, MovementSession=new('a',32), MapId=8,
    StateSequence=2, Revision=1, PlayerRevision=2, PositionRevision=1, Granted=true, Saved=true,
    Hp=40, MaxHp=105, Mp=30, MaxMp=110, Items=[Item(7,18),Item(5,8),Item(6,12),Item(4,3)] };
Check(MobileRootMedicineContract.IsStateValid(state), "fixture uses exact authoritative four-stack contract");
MobileRootMedicineQuickUseView Project(MobileRootMedicineState? s, bool hp=true, bool ready=true, bool pending=false,
    bool failed=false, long? currentHp=40, long? maxHp=105, long? currentMp=30, long? maxMp=110, bool canUse=true) =>
    MobileRootMedicineQuickUse.Project(s,ready,pending,failed,hp,currentHp,maxHp,currentMp,maxMp,_=>canUse);
var hpView=Project(state);var mpView=Project(state,hp:false);
Check(hpView.Ready && hpView.Quantity==100 && hpView.Revision==1 && hpView.Item?.SourceInstanceId==4,"HP total aggregates99+1 and chooses exact deterministic stack");
Check(mpView.Ready && mpView.Quantity==100 && mpView.Item?.SourceInstanceId==6,"MP total and stack are independent");
Check(ReferenceEquals(hpView.Item,state.Items.Single(i=>i.SourceInstanceId==4)),"projection retains exact current item object rather than cloning authority");
Check(hpView.Reason.Contains("点击一次") && !hpView.Reason.Contains("成功"),"ready text describes submission only, never fabricated success");
foreach(bool hp in new[]{true,false})
{
    var pending=Project(state,hp:hp,pending:true,ready:false);
    Check(!pending.Ready && pending.Badge=="等待" && pending.Quantity==100,"pending preserves confirmed count and blocks kind="+hp);
    Check(pending.Reason.Contains("不在本地") && pending.Reason.Contains("请勿重复"),"pending explicitly waits for server kind="+hp);
    Check(!Project(state,hp:hp,currentHp:0).Ready && Project(state,hp:hp,currentHp:0).Badge=="死亡","death blocks both medicine kinds="+hp);
    Check(!Project(state,hp:hp,failed:true).Ready && Project(state,hp:hp,failed:true).Reason.Contains("I/F4"),"failure offers explicit read-only recovery kind="+hp);
    Check(!Project(state,hp:hp,canUse:false).Ready && Project(state,hp:hp,canUse:false).Badge=="忙碌","live moving/cast/operation gate blocks kind="+hp);
}
Check(!Project(state,currentHp:105).Ready && Project(state,currentHp:105).Reason.Contains("HP已满"),"fullHP never consumes");
Check(!Project(state,hp:false,currentMp:110).Ready && Project(state,hp:false,currentMp:110).Reason.Contains("MP已满"),"fullMP never consumes");
Check(Project(state,hp:false,currentHp:105).Ready,"fullHP does not block nonfullMP for living owner");
Check(Project(state,currentMp:110).Ready,"fullMP does not block nonfullHP");
Check(!Project(state,currentHp:null).Ready && !Project(state,maxHp:null).Ready,"unknown HP or maxHP fails closed");
Check(!Project(state,hp:false,currentMp:null).Ready && !Project(state,hp:false,maxMp:null).Ready,"unknown MP or maxMP fails closed");
Check(!Project(state,currentHp:106).Ready && !Project(state,hp:false,currentMp:111).Ready,"out-of-domain resources fail closed");
Check(!Project(state,hp:false,currentMp:-1).Ready && !Project(state,hp:false,maxMp:100).Ready,"negative MP and wrong cap fail closed");
Check(!Project(state,ready:false).Ready && Project(state,ready:false).Badge=="未同步","non-ready snapshot cannot use retained quantity");
Check(Project(null).Quantity is null && !Project(null).Ready,"unknown inventory is not displayed as zero");
Check(!Project(state with {Saved=false}).Ready,"unsaved state cannot grant readiness");
var invalid=state with {Items=[state.Items[0],state.Items[0]]};
Check(Project(invalid).Quantity is null && !Project(invalid).Ready,"malformed duplicate snapshot grants no count or use");
var unclaimed=state with {Granted=false, Revision=0, Items=[],CanSupply=true};
Check(MobileRootMedicineContract.IsStateValid(unclaimed) && Project(unclaimed).Badge=="未领" && Project(unclaimed).Reason.Contains("按 K"),"unclaimed has explicit K action but no automatic supply");
var oneLeft=state with {Revision=100,HpUsed=99,Items=state.Items.Where(i=>i.SourceInstanceId!=4).ToArray()};
Check(MobileRootMedicineContract.IsStateValid(oneLeft) && Project(oneLeft).Quantity==1 && Project(oneLeft).Item?.SourceInstanceId==5,"next explicit click may use confirmed survivingHP stack after99 are gone");
var exhausted=state with {Revision=101,HpUsed=100,Items=state.Items.Where(i=>!MobileRootMedicineContract.IsHp(i.SourceInstanceId)).ToArray()};
Check(MobileRootMedicineContract.IsStateValid(exhausted) && !Project(exhausted).Ready && Project(exhausted).Badge=="耗尽" && Project(exhausted).Quantity==0,"confirmed depletion disablesHP and displays zero");
Check(Project(exhausted,hp:false).Ready && Project(exhausted,hp:false).Quantity==100,"HP depletion preserves MP inventory and eligibility");
var replacement=state with {StateSequence=3, Items=state.Items.Select(i=>i with {}).ToArray()};
Check(ReferenceEquals(Project(replacement).Item,replacement.Items.Single(i=>i.SourceInstanceId==4)) && !ReferenceEquals(Project(replacement).Item,hpView.Item),"equal-value state replacement immediately rebinds current item identity");
for(int i=0;i<100;i++){_ = Project(state,pending:true);_ = Project(state);}
Check(state.Revision==1 && state.Hp==40 && state.Mp==30 && state.Items.Sum(i=>(long)i.Count)==200,"repeated render never decrements stacks, restores resources, submits, or retries");
Check(Project(state,pending:true,failed:true).Badge=="等待","uncertain pending remains pending even when another failure indication exists");
Console.WriteLine($"ROOT_MEDICINE_QUICK_USE_FINALPASS {checks}");
