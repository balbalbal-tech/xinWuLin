using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessHost;
if(args.Length!=1)throw new ArgumentException("original-gs-usable-table");
byte[] raw=File.ReadAllBytes(args[0]);var catalog=MobileImmediateMedicineCatalog.Load(args[0]);int checks=0;
void Check(bool yes,string label){checks++;if(!yes)throw new Exception(label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){rejected=true;}Check(rejected,label);}
var hp=catalog.Require(1,0,42,ImmediateMedicineEffect.LifePercent);var mp=catalog.Require(1,0,45,ImmediateMedicineEffect.ManaPercent);
for(int life=1;life<105;life++)for(int mana=0;mana<=110;mana++)
{
 var after=hp.Apply(life,105,mana,110);Check(after==(Math.Min(105,life+63),mana),"HP dispatch and unchanged MP");
 Check(after.Hp==MobileRootMedicinePolicy.RestoreLife(life,105),"historical HP entry compatible");
}
for(int life=1;life<=105;life++)for(int mana=0;mana<110;mana++)
{
 var after=mp.Apply(life,105,mana,110);Check(after==(life,Math.Min(110,mana+66)),"MP dispatch and unchanged HP");
 Check(after.Mp==MobileRootMedicinePolicy.RestoreMana(mana,110),"historical MP entry compatible");
}
Check(hp.IsFull(105,105,0,110)&&!mp.IsFull(105,105,0,110),"full selects effect not item instance");
Check(mp.IsFull(1,105,110,110)&&!hp.IsFull(1,105,110,110),"other full resource allowed");
foreach(var d in new[]{hp,mp})
{
 Reject(()=>d.Apply(0,105,0,110),"no revival");Reject(()=>d.Apply(106,105,0,110),"over-max HP");
 Reject(()=>d.Apply(1,105,-1,110),"negative MP");Reject(()=>d.Apply(1,105,111,110),"over-max MP");
 Reject(()=>d.Apply(1,10001,0,110),"unproven HP branch");Reject(()=>d.Apply(1,105,0,10001),"unproven MP branch");
}
Reject(()=>hp.Apply(105,105,0,110),"HP full");Reject(()=>mp.Apply(1,105,110,110),"MP full");
Reject(()=>(hp with{Effect=(ImmediateMedicineEffect)99}).Apply(1,105,0,110),"unknown effect");
Reject(()=>(hp with{Effect=(ImmediateMedicineEffect)99}).IsFull(1,105,0,110),"unknown full selector");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
byte[] Changed(int particular,Action<string[]> edit)
{
 var rows=gbk.GetString(raw).Split('\n');int index=Array.FindIndex(rows,s=>{var c=s.TrimEnd('\r').Split('\t');return c.Length==30&&c[1]=="1"&&c[2]=="0"&&c[3]==particular.ToString();});
 Check(index>=0,"real original tuple");bool cr=rows[index].EndsWith('\r');var columns=rows[index].TrimEnd('\r').Split('\t');edit(columns);rows[index]=string.Join('\t',columns)+(cr?"\r":"");return gbk.GetBytes(string.Join('\n',rows));
}
MobileImmediateMedicineCatalog Synthetic(byte[] b)=>MobileImmediateMedicineCatalog.ParseVerified(b,Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant());
// Full original table and unchanged real rows, not hand-constructed synthetic definitions.
var hpChanged=Changed(42,c=>{c[8]="61";c[12]="61";});var mpChanged=Changed(45,c=>{c[8]="62";c[12]="62";});
Check(Synthetic(hpChanged).Require(1,0,42,ImmediateMedicineEffect.LifePercent).Apply(1,105,7,110)==(65,7),"original percent columns propagate to actual Host mechanism");
Check(Synthetic(mpChanged).Require(1,0,45,ImmediateMedicineEffect.ManaPercent).Apply(9,105,0,110)==(9,68),"original MP columns propagate to actual Host mechanism");
Reject(()=>MobileImmediateMedicineCatalog.ParseVerified(hpChanged,MobileMedicineSource.Sha256),"production pin refuses modified source");
Reject(()=>Synthetic(Changed(42,c=>c[23]="script/not-authorized.lua")).Require(1,0,42,ImmediateMedicineEffect.LifePercent),"script not inferred");
Reject(()=>Synthetic(Changed(42,c=>{c[9]="imme_mana_percent_add";c[10]="60";})).Require(1,0,42,ImmediateMedicineEffect.LifePercent),"multi-effect not enabled");
Reject(()=>Synthetic(Changed(42,c=>c[15]="10")).Require(1,0,42,ImmediateMedicineEffect.LifePercent),"timed effect not enabled");
Reject(()=>Synthetic(Changed(42,c=>c[17]="1")).Require(1,0,42,ImmediateMedicineEffect.LifePercent),"PK domain not broadened");
Reject(()=>Synthetic(Changed(42,c=>c[12]="61")).Require(1,0,42,ImmediateMedicineEffect.LifePercent),"inconsistent effects rejected");
Check(File.ReadAllBytes(args[0]).SequenceEqual(raw),"original source unchanged");
Console.WriteLine($"PASS ImmediateMedicineEffects {checks}; actual Host assembly mechanism; full original-row changes; no new inventory admission");
