using Jianxia2.BusinessScripts;
string seed=Path.GetFullPath(args[0]),dir=Path.GetFullPath(args[1]);
if(Directory.Exists(dir))throw new IOException("fresh_test_directory_required");
int n=0,clockCalls=0;long now=DateTimeOffset.Parse("2026-10-15T23:30:00Z").ToUnixTimeSeconds();
var logs=new List<(int,string,int)>();var persistence=new List<string>();
void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);n++;}
var zone=TimeZoneInfo.CreateCustomTimeZone("test-plus-two",TimeSpan.FromHours(2),"test-plus-two","test-plus-two");
const string armory=@"\script\isolate\functions\armory\main.lua",added=@"\script\phase3_test.lua";
using(var host=new IsolatePhase3Host(seed,dir,persistence.Add,(c,s,f)=>logs.Add((c,s,f)),()=>{clockCalls++;return now;},zone))
{
 Check(host.DateYmd()=="20261016"&&clockCalls==1,"fresh_clock_local_date");
 Check(host.GetOpenTime(armory)==1472381896,"real_loaded_table");
 Check(!host.UpdateOpenTime(armory,0)&&host.LastUpdate is {Changed:false,SaveSucceeded:null}&&clockCalls==1,"unchanged_no_fake_save");
 Check(host.UpdateOpenTime(added,0)&&host.LastUpdate is {Changed:true,SaveSucceeded:true}&&host.GetOpenTime(added)==(uint)now,"actual_full_table_persistence");
 Check(!host.UpdateOpenTime(added,0)&&host.LastUpdate!.SaveSucceeded is null,"no_stale_save_success");
 string table=Path.Combine(dir,"isolate_online_time.txt");File.Move(table,table+".saved");Directory.CreateDirectory(table);
 Check(host.UpdateOpenTime(added,20271015)&&host.LastUpdate is {Changed:true,SaveSucceeded:false}&&persistence.Any(x=>x.StartsWith("isolate_open_time_save_failed:")),"real_save_failure_receipt");
 Directory.Delete(table);File.Move(table+".saved",table);
 host.WriteGsLog(6,"actual init log",0);Check(logs.SequenceEqual(new[]{(6,"actual init log",0)}),"real_log_delegate");
}
using(var host=new IsolatePhase3Host(seed,dir,persistence.Add,(c,s,f)=>logs.Add((c,s,f))))
{Check(host.GetOpenTime(added)==(uint)now,"reopened_persisted_value");host.Dispose();try{host.DateYmd();throw new Exception("accepted_disposed");}catch(ObjectDisposedException){Check(true,"disposed_rejects");}}
Console.WriteLine($"PASS {n} host binding checks; no Isolate phase executed");
