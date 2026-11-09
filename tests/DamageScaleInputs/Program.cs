using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
var log=new List<string>();var source=new Npc("s",log);var target=new Npc("t",log);
int[] edges={int.MinValue,-1001,-1,0,1,1000,int.MaxValue};
foreach(int a in edges)foreach(int b in edges)foreach(int lo in edges)foreach(int hi in edges){
 source.Value=a;target.Value=b;log.Clear();var cache=new DamageFirstScaleCache(99,lo,hi);
 int expected=unchecked(99+a+unchecked(a-b));if(expected<lo)expected=lo;if(expected>hi)expected=hi;
 Check(cache.Evaluate(source,target)==expected);Check(string.Join(',',log)=="s:1cf,s:1cd,t:1ce");
 log.Clear();int read(int id){log.Add("c:"+id.ToString("x"));return id==0x1c?lo:hi;}
 expected=unchecked(1000+a-b);if(expected<lo)expected=lo;if(expected>hi)expected=hi;
 Check(DamageSecondScaleInput.Evaluate(source,target,read)==expected);
 Check(string.Join(',',log)=="s:flags,c:1c,c:1d,s:1db,t:1dc");
}
foreach(int sf in new[]{0,1,0x200,-1})foreach(int tf in new[]{0,1,0x200,-1}){
 source.Flags=sf;target.Flags=tf;log.Clear();int read(int id){log.Add("c:"+id.ToString("x"));return 1000;}
 Check(DamageSecondScaleInput.Evaluate(source,target,read)==1000);
 bool both=(sf&0x200)!=0&&(tf&0x200)!=0;Check(log.Contains(both?"c:1e":"c:1c"));Check(log.Contains("t:flags")==((sf&0x200)!=0));
}
log.Clear();Check(new DamageFirstScaleCache(99,100,0).Evaluate(null,target)==99);
Check(DamageSecondScaleInput.Evaluate(source,null,_=>throw new Exception())==1000);Check(log.Count==0);
// Real recovered callee algorithms feed the previous arithmetic owner; all NPC/settings are synthetic.
source.Flags=0;source.Value=0;target.Value=0;var stage=new DamageTerminalScale(1001);
stage.ApplyReachedFirstResult(new DamageFirstScaleCache(50,-100,100).Evaluate(source,target));
Check(stage.Amount==1501);int settings(int id)=>id==0x1c?0:500;
stage.ApplyReachedSecondResult(DamageSecondScaleInput.Evaluate(source,target,settings));Check(stage.Amount==750);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,recoveredCalleesComposed=true,npcAndSettingsSynthetic=true,hostIntegrated=false}));
sealed class Npc(string name,List<string> log):IDamageScaleNpc {public int Flags;public int Value;public int ReadFlags138(){log.Add(name+":flags");return Flags;}public int ReadAttribute(int id){log.Add(name+":"+id.ToString("x"));return Value;}}
