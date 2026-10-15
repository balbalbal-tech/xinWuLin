using Jianxia2.BusinessScripts;
using System.Text;

if(args.Length!=2)throw new ArgumentException("resources fixtureDirectory");
int checks=0;
const string path=@"\fixture\event_target.lua";
using var owner=new New_IsolatedEventDispatch(()=>DateTimeOffset.UtcNow.ToUnixTimeSeconds());
owner.LoadCenter(VerifiedEventFireEntry.Read(args[0]));
owner.ExecuteCenter("EventImpl:_init()");
owner.LoadTarget(path,File.ReadAllBytes(Path.Combine(args[1],"target.lua")));
int record=owner.CaptureTargetFunction(path,"fixture_record");
int throwing=owner.CaptureTargetFunction(path,"fixture_record_then_error");
owner.ValidateTargetFunction(path,"fixture_record",record);
owner.ValidateTargetFunction(path,"fixture_record_then_error",throwing);checks+=2;
owner.ExecuteCenter(Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(args[1],"center-cases.lua"))));
owner.ExecuteCenter("fixture_center_exact_any()");
owner.ExecuteTarget(path,"fixture_assert_count(2); fixture_assert_call(1,7,'payload',7,'exact'); fixture_assert_call(2,7,'payload','#any#','any')");checks+=4;
owner.ExecuteTarget(path,"fixture_reset()");
owner.ExecuteCenter("fixture_center_wildcard_only()");
owner.ExecuteTarget(path,"fixture_assert_count(1); fixture_assert_call(1,8,'payload','#any#','any')");checks+=2;
owner.ExecuteTarget(path,"fixture_reset()");
owner.ExecuteCenter("fixture_center_frequency()");
owner.ExecuteTarget(path,"fixture_assert_frequency_pair()");checks++;
owner.ExecuteTarget(path,"fixture_reset()");
owner.ExecuteCenter("fixture_center_frequency_one()");
owner.ExecuteTarget(path,"fixture_assert_count(1); fixture_assert_call(1,4,'freq_payload',2,'freq2')");checks+=2;
owner.ExecuteTarget(path,"fixture_reset()");
int errors=owner.TargetErrorCount;
owner.ExecuteCenter("fixture_center_handler_error()");
owner.ExecuteTarget(path,"fixture_assert_count(2); fixture_assert_call(1,9,'error_payload',11,'error'); fixture_assert_call(2,9,'error_payload',12,'after_error')");checks+=4;
if(owner.TargetErrorCount!=errors+1||!owner.LastTargetError.Contains("fixture_handler_error_after_write",StringComparison.Ordinal))
    throw new InvalidOperationException("actual_target_error_not_observed");checks++;
owner.ValidateTargetFunction(path,"fixture_record",record);checks++;
owner.RetireTarget(path);
try{owner.ValidateTargetFunction(path,"fixture_record",record);throw new Exception("stale_reference_accepted");}
catch(InvalidOperationException){checks++;}
Console.WriteLine($"PASS {checks} real non-game target VM Fire checks; no gameplay handler execution");
