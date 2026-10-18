using Jianxia2.BusinessHost;
using Jianxia2.Client.Business;

int passed=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);passed++;}
string? Reject(bool two,params MobileSelectionOccupant[] occupants)=>MobileSelectionAdmission.Rejection(two,occupants);
var other=new MobileSelectionOccupant(false,false,true);
var sameAccountOther=new MobileSelectionOccupant(false,true,true);
var exactOwner=new MobileSelectionOccupant(true,true,false);
var invalidOwner=new MobileSelectionOccupant(true,true,true);
Check(Reject(false) is null&&Reject(true) is null,"empty admits in both existing modes");
Check(Reject(false,other)==MobileSelectionAdmission.CapacityReached,"capacity one still rejects another account");
Check(Reject(false,sameAccountOther)==MobileSelectionAdmission.AccountOccupied&&Reject(true,sameAccountOther)==MobileSelectionAdmission.AccountOccupied,"same account other character rejected without exposing identity");
Check(Reject(true,other) is null&&Reject(true,other,other)==MobileSelectionAdmission.CapacityReached,"capacity two keeps one-other admission and third rejection");
Check(Reject(false,exactOwner) is null&&Reject(true,exactOwner,other) is null,"exact owned character takeover remains allowed");
Check(Reject(false,invalidOwner)==MobileSelectionAdmission.Unsupported&&Reject(true,invalidOwner,sameAccountOther)==MobileSelectionAdmission.Unsupported&&Reject(true,other,other,sameAccountOther)==MobileSelectionAdmission.AccountOccupied,"original per-peer guard order and deferred capacity decision preserved");
Check(MobileLoginFeedback.Describe(MobileSelectionAdmission.AccountOccupied).Contains("不同账号")&&MobileLoginFeedback.Describe(MobileSelectionAdmission.CapacityReached).Contains("人数已满")&&MobileLoginFeedback.Describe(MobileSelectionAdmission.Unsupported).Contains("角色配置")&&MobileLoginFeedback.Describe("mobile_session_replaced").Contains("本账号的新登录替代"),"known refusal and replaced session use exact display reasons");
Check(MobileLoginFeedback.Describe(null)=="连接中断"&&MobileLoginFeedback.Describe("future_error\r\n")=="future_error"&&MobileLoginFeedback.Describe(new string('x',200)).Length==160,"unknown reasons remain bounded without fabricated interpretation");
var notice=new MobileSelectionRejectionNotice();
var scope=new MobileSelectionNoticeScope(Guid.NewGuid(),1,2,101);
notice.Bind(scope,"catalog-current","选择角色未完成：人数已满");
Check(notice.Consume(scope,"catalog-old") is null&&notice.Consume(scope,"catalog-current")=="选择角色未完成：人数已满"&&notice.Consume(scope,"catalog-current") is null,"only correlated catalog rebuild restores current notice once");
notice.Bind(scope,"catalog-old","old refusal");notice.Clear();
bool cleared=notice.Consume(scope,"catalog-old") is null;
notice.Bind(scope,"catalog-old","old refusal");notice.Bind(scope,"catalog-next",null);
cleared&=notice.Consume(scope,"catalog-old") is null&&notice.Consume(scope,"catalog-next") is null;
notice.Bind(scope,null,"send failed");cleared&=notice.Consume(scope,"catalog-old") is null;
foreach(var changed in new[]{scope with{Facade=Guid.NewGuid()},scope with{Connection=2},scope with{Authentication=3},scope with{Character=102}})
{notice.Bind(scope,"catalog-current","old refusal");cleared&=notice.Consume(changed,"catalog-current") is null&&notice.Consume(scope,"catalog-current") is null;}
Check(cleared,"new owner generation or highlighted role, cancellation and ordinary/failed sends cannot revive old notice");
Console.WriteLine($"FINALPASS {passed} admission and display checks; no socket, session takeover, Host or rendered UI executed.");
