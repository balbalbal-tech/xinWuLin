using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
if(args.Length!=1)throw new ArgumentException("Original source directory required; files are read and hashed, never executed.");
var pins=new[]{
 ("d529b2eba0e79b5f2acb550dbc1a72609c8270d4","ab9750dac01258d1f8d2e999d1a1ffd2c77cbca55bb2d5f6a9ab4e7d68aeb1a7"),
 ("bba6830d1a38a652b1a09321b5e9626f0c6c8c46","bf005975a96af5f379ae1de4c142028d416985d49ca601e24e9ba37c363be842"),
 ("4c2b7e22083932bf5ec69fb8a0b8820627420c08","e10ebf23ff730c8d090dc5caa987230629728b0133f57c9254cd295405454163")};
foreach(var (blob,sha) in pins){
 byte[] bytes=File.ReadAllBytes(Path.Combine(args[0],blob+".lua"));
 Check(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant()==sha);
 string text=System.Text.Encoding.Latin1.GetString(bytes);
 Check(text.Contains("{\"skill_effect_persist_time\",{{1,28800},{6,28800}}}"));
}
foreach(ushort id in new ushort[]{367,371,375})foreach(sbyte level in Enumerable.Range(1,6).Select(i=>(sbyte)i))foreach(int flat in new[]{0,7,-7,int.MaxValue,int.MinValue})foreach(int percent in new[]{0,50,-101,int.MaxValue,int.MinValue})foreach(int value in new[]{10,25,-25,int.MaxValue})foreach(int mode in new[]{0,1}){
 var f=new World(id,level,new([new(1,id,0x14,0,flat,percent,1),new(0,id,0x14,0,900,900,1),new(1,370,0x14,0,800,800,1)]));
 SummonLifetimeEffect.Apply728214(f.Target,value,mode,f);
 int modified=unchecked(flat+unchecked(28800*unchecked(100+percent))/100);
 int delta=unchecked(unchecked(modified*18)*value)/100;
 Check(f.Target.Deadline1840==(mode==0?unchecked(100+delta):unchecked(100-delta)));
 Check(f.RawReads==1&&f.SkillReads==1&&f.OwnerReads==1&&f.SeenSelector==20&&f.SeenLevel==level);
}
// Missing item only in an explicitly complete isolated owner: no phantom adjustment.
foreach(ushort id in new ushort[]{367,371,375}){
 var f=new World(id,1,new([]));SummonLifetimeEffect.Apply728214(f.Target,10,0,f);Check(f.Target.Deadline1840==51940);
}
// Raw getter runs first; its mutation changes the later skill-key and modifier lookup.
{
 var n=new Npc();var map=new SkillModifierMap([new(1,375,20,0,5,50,1)]);int skill=367;var trace=new List<string>();
 int result=SummonDurationSelector.Read6ab57e(20,6,n,(s,l)=>{trace.Add("raw");skill=375;return OriginalSummonDurationInputs.ReadProjectedRaw(367,s,l);},()=>{trace.Add("skill");return skill;},o=>{Check(ReferenceEquals(o,n));trace.Add("owner");return map;});
 Check(result==43205&&trace.SequenceEqual(new[]{"raw","skill","owner"}));
 int raw=SummonDurationSelector.Read6ab57e(20,1,null,(_,_)=>77,()=>throw new Exception(),_=>throw new Exception());Check(raw==77);
}
foreach(var input in new[]{(370,20,1),(695,20,1),(367,14,1),(367,20,0),(367,20,7)}){
 bool stopped=false;try{OriginalSummonDurationInputs.ReadProjectedRaw(input.Item1,input.Item2,input.Item3);}catch(NotSupportedException){stopped=true;}Check(stopped);
}
Console.WriteLine($"PASS {checks} checks; pinned raw 28800 -> owner type1 modifier -> actual 347 TTL; isolated owners, no Host");
sealed class Npc:ISummonLifetimeNpc{
 public int Kind15C=>13;public int OwnerIndexE8=>1;public int OwnerIdentityEC=>7;public int ReadIdentity4b9eca()=>7;public int Deadline1840{get;set;}=100;
}
sealed class World:ISummonLifetimeCalls,ISummonLifetimePlayer,ISummonLifetimeRecord,ISummonLifetimeSkill{
 public Npc Target=new(),Owner=new();readonly ushort id;readonly sbyte level;readonly SkillModifierMap modifiers;
 public int RawReads,SkillReads,OwnerReads,SeenSelector,SeenLevel;
 public World(ushort id,sbyte level,SkillModifierMap modifiers){this.id=id;this.level=level;this.modifiers=modifiers;}
 public ISummonLifetimeNpc? LookupNpc4bb42e(int i)=>i==1?Owner:null;
 public ISummonLifetimePlayer? ResolvePlayer5ffb94(ISummonLifetimeNpc n)=>ReferenceEquals(n,Owner)?this:null;
 public int Count52cf82()=>1;public ISummonLifetimeRecord At52cfbc(int i)=>i==0?this:throw new Exception();
 public int Identity04=>7;public ushort Skill0C=>id;public sbyte Level0E=>level;
 public ISummonLifetimeSkill? LookupSkill6c0140(ushort skill,int l,int z,int m)=>skill==id&&l==level&&z==0&&m==-1?this:null;
 public Func<int,int,ISummonLifetimeNpc,int> CaptureVirtual20()=> (s,l,n)=>SummonDurationSelector.Read6ab57e(s,l,n,
 (selector,lev)=>{RawReads++;SeenSelector=selector;SeenLevel=lev;return OriginalSummonDurationInputs.ReadProjectedRaw(id,selector,lev);},
 ()=>{SkillReads++;return id;},o=>{OwnerReads++;if(!ReferenceEquals(o,Owner))throw new Exception("wrong modifier owner");return modifiers;});
}
