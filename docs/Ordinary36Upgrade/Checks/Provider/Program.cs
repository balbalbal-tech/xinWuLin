using Jianxia2.BusinessHost.ActiveSkills;
static class Program {
 static void Need(bool x,string s){if(!x)throw new Exception(s);}
 static void Main(string[] args){
 var asm=typeof(ConfiguredJiayeLevelTwo).Assembly;
 byte[] Read(string n){using var s=asm.GetManifestResourceStream(n)!;using var m=new MemoryStream();s.CopyTo(m);return m.ToArray();}
 var helper=Read("OrdinaryJiaye.LevelHelper");
 foreach(var id in new[]{179,180}){
 var bytes=Read(id==179?"OrdinaryJiaye.ChildSource":"OrdinaryJiaye.ReplacementSource");
 var old=SourceChildStageParameters.Compile(id,SourceSkillLiteralReader.ReadLevel(helper,bytes,1,7));
 Need(old.Magic.Damage.X==(id==179?75:105),"parsed_L1_values");
 var row=ConfiguredJiayeLevelTwo.Create(id,2);
 Need(row.Level==2&&row.SkillId==id&&row.DamageX==(id==179?80:110),"actual_L2_provider");
 Need(row.UseAr==(id==179?1:0)&&row.UseRange==96&&row.MissileWaitRaw==0,"actual_master_fields");
 Need(row.SubProbability==0&&row.SubFactor==0&&row.PersistRaw==2,"actual_child_scalars");
 bool rejected=false;try{ConfiguredJiayeLevelTwo.Create(id,1);}catch(NotSupportedException){rejected=true;}Need(rejected,"new_provider_does_not_replace_L1");
 }
 Console.WriteLine("PASS actual embedded child L2 provider + parser/Compile/factory/master fields; parsed original L1 values; not old L1 embedded snapshot or runtime config/owner/application validation");
 }
}
