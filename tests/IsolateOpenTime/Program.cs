using Jianxia2.BusinessScripts;
using System.Security.Cryptography;
string original = Path.GetFullPath(args[0]), root = Path.GetFullPath(args[1]);
if(Directory.Exists(root)) throw new IOException("fresh_test_directory_required");
Directory.CreateDirectory(root);
byte[] before = File.ReadAllBytes(original);
var logs = new List<string>(); int n=0;
void Check(bool value,string name){if(!value)throw new Exception(name); Console.WriteLine("PASS "+name);n++;}
const string armory = @"\script\isolate\functions\armory\main.lua";
const string added = @"\script\bounded_open_time_test.lua";
long now = 1800000000; int calls=0;
var store = IsolateOpenTimeStore.Load(original,Path.Combine(root,"data"),logs.Add,()=>{calls++;return now;},TimeZoneInfo.Utc);
Check(store.Count==19 && logs.Count==0,"actual19_table_checksum");
Check(store.Get(armory)==1472381896,"actual_armory_value");
Check(store.Get(added)==0 && store.Count==19,"loaded_missing_no_insert");
Check(!store.Update(armory,0) && calls==0 && store.LastSaveSucceeded is null,"original_zero_begin_preserves_old_time");
Check(store.Update(added,0) && calls==1 && store.Get(added)==(uint)now && store.LastSaveSucceeded==true,"actual_full_save");
store.Dispose();
try {store.Get(armory);throw new Exception("disposed_accepted");} catch(ObjectDisposedException){Check(true,"disposed_rejected");}
using(var reopened=IsolateOpenTimeStore.Load(original,Path.Combine(root,"data"),logs.Add,()=>++now,TimeZoneInfo.Utc))
{
 Check(reopened.Count==20 && reopened.Get(added)==1800000000,"actual_persisted_reopen");
 Check(!reopened.Update(added,20270101),"date_before_saved_no_update");
 Check(reopened.Update(added,20280101) && reopened.Get(added)==1800000001,"later_begin_updates");
}
string corruptDir=Path.Combine(root,"checksum");Directory.CreateDirectory(corruptDir);
File.WriteAllText(Path.Combine(corruptDir,"isolate_online_time.txt"),armory+"\t1472381896\t0\t0\t0\n");
using(var corrupt=IsolateOpenTimeStore.Load(original,corruptDir,logs.Add))
 Check(corrupt.Get(armory)==1472381896 && logs.Any(x=>x.StartsWith("isolate_open_time_checksum_mismatch:")),"bad_checksum_logs_and_loads");
string failureDir=Path.Combine(root,"failure");
using(var failure=IsolateOpenTimeStore.Load(original,failureDir,logs.Add,()=>1800000002,TimeZoneInfo.Utc))
{
 string target=Path.Combine(failureDir,"isolate_online_time.txt"); File.Delete(target);Directory.CreateDirectory(target);
 Check(failure.Update(added,0) && failure.Get(added)==1800000002 && failure.LastSaveSucceeded==false,"save_failure_keeps_prefix_and_source_result");
}
Check(SHA256.HashData(before).SequenceEqual(SHA256.HashData(File.ReadAllBytes(original))),"original_resource_unchanged");
Console.WriteLine($"PASS {n} checks");
