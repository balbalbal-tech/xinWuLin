using Jianxia2.BusinessHost.Quest293Transactions;
using Jianxia2.BusinessHost.Quest294Transactions;
using Jianxia2.BusinessHost.Quest295Transactions;

if(args.Length!=1)throw new InvalidOperationException("explicit fixed source root required");
var source=Quest295SourceCatalog.Load(args[0]);
if(source.ActualFileDigests.Count!=6||Quest295SourceCatalog.Files.Any(f=>source.ActualFileDigests[f.Path]!=f.Sha256))throw new Exception("source hashes");
void Require(bool b,string tag){if(!b)throw new Exception(tag);}
void Reject(Action action,string tag){try{action();}catch(InvalidDataException){return;}throw new Exception("accepted: "+tag);}
// Semantically unchanged bytes may differ. SourceDigest remains the historical catalog identity.
string scratch=Path.Combine(Path.GetTempPath(),"quest295-loaded-source-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(scratch);
try {
 foreach(var f in Quest295SourceCatalog.Files){var target=Path.Combine(scratch,f.Path);Directory.CreateDirectory(Path.GetDirectoryName(target)!);File.Copy(Path.Combine(args[0],f.Path),target);}
 var mainFile=Path.Combine(scratch,"settings/gtask/gtask_main.txt");var originalMain=File.ReadAllBytes(mainFile);
 var lf=System.Text.Encoding.Latin1.GetString(originalMain).Replace("\r\n","\n");File.WriteAllBytes(mainFile,System.Text.Encoding.Latin1.GetBytes(lf));
 var changed=Quest295SourceCatalog.Load(scratch);Require(changed.SourceDigest==source.SourceDigest,"LF must not change historical identity");
 File.WriteAllBytes(mainFile,System.Text.Encoding.Latin1.GetBytes(lf.Replace("\n","\r\n")));
 Require(Quest295SourceCatalog.Load(scratch).SourceDigest==source.SourceDigest,"CRLF accepted");
 var lua=Path.Combine(scratch,"script/task/global_task/gtask_head.lua");File.AppendAllText(lua,"\n-- nonfunctional audit comment\n",System.Text.Encoding.ASCII);
 var commented=Quest295SourceCatalog.Load(scratch);Require(commented.SourceDigest==source.SourceDigest&&commented.ActualFileDigests["script/task/global_task/gtask_head.lua"]!=source.ActualFileDigests["script/task/global_task/gtask_head.lua"],"comment allowed with different audit digest");
 var text=System.Text.Encoding.Latin1.GetString(originalMain);Require(text.Contains("\t295\t"),"fixture row");File.WriteAllBytes(mainFile,System.Text.Encoding.Latin1.GetBytes(text.Replace("\t295\t","\t999295\t")));
 Reject(()=>Quest295SourceCatalog.Load(scratch),"required task ID missing");File.WriteAllBytes(mainFile,originalMain);
 File.WriteAllBytes(lua,new byte[2*1024*1024+1]);Reject(()=>Quest295SourceCatalog.Load(scratch),"read budget");
 File.Delete(lua);bool missingRejected=false;try{Quest295SourceCatalog.Load(scratch);}catch(FileNotFoundException){missingRejected=true;}Require(missingRejected,"missing required file");
} finally {Directory.Delete(scratch,true);}

Dictionary<int,long> Seed(){var t=Enumerable.Range(2968,40).ToDictionary(i=>i,i=>0L);t[3017]=8192|16384|15;t[3359]=21;t[3360]=2;return t;}
var tasks=Seed();var accepted=Quest295SourceDelta.Accept(tasks,140,3,50);
Require(accepted.Tasks[2968]==295&&accepted.CounterBefore==2&&accepted.CounterAfter==3&&accepted.ExperienceAfter==140&&accepted.Tasks[3359]==21,"accept NEW finite2to3, unchanged XP");
Require(tasks[2968]==0&&tasks[3360]==2,"input unchanged");
var finished=Quest295SourceDelta.Finish(accepted.Tasks,140,accepted.ActiveSlot,3,3,50);
Require(finished.Tasks[2968]==0&&finished.Tasks[3017]==(8192|16384|32768|15)&&finished.ExperienceAfter==160&&finished.Tasks[3360]==3&&finished.Tasks[3359]==21,"finish exact transformation");
foreach(var (cells,weight) in new[]{(2,50L),(3,49L)}){
 Reject(()=>Quest295SourceDelta.Accept(tasks,140,cells,weight),"accept reserve");
 Reject(()=>Quest295SourceDelta.Finish(accepted.Tasks,140,2968,3,cells,weight),"finish reserve");
}
var missing=Seed();missing[3017]=8192|15;Reject(()=>Quest295SourceDelta.Accept(missing,140,3,50),"completed293 alone insufficient");
var wrong=Seed();wrong[3360]=1;Reject(()=>Quest295SourceDelta.Accept(wrong,140,3,50),"NEW counter origin");
Reject(()=>Quest295SourceDelta.Accept(accepted.Tasks,140,3,50),"duplicate accept");
Reject(()=>Quest295SourceDelta.Finish(tasks,140,2968,3,3,50),"finish without acceptance");
Reject(()=>Quest295SourceDelta.Finish(accepted.Tasks,140,2968,2,3,50),"wrong acceptance counter");
Reject(()=>Quest295SourceDelta.Finish(finished.Tasks,160,2968,3,3,50),"duplicate finish");
var c293=new Quest293BalanceCheckpoint((2,100,100),1,8);var c294=new Quest294BalanceCheckpoint((4,120,120),1,8);var c295=new Quest295BalanceCheckpoint((6,140,140),1,8);
foreach(var (revision,balance) in new[]{(3L,100L),(5L,120L),(7L,140L)}){c293.Before(revision,balance);c294.Before(revision,balance);c295.Before(revision,balance);}
c293.Complete(160);c294.Complete(160);c295.Complete(160);
Reject(()=>new Quest295BalanceCheckpoint((6,120,120),1,8).Before(7,140),"accept checkpoint mismatch");
Reject(()=>new Quest295BalanceCheckpoint((6,140,140),1,8).Before(6,140),"accept and XP revision collision");
Console.WriteLine("PASS actual295 six-source semantic load, audit-only byte hashes, NEW finite2to3 and Exp20 source delta, reserve/prerequisite/replay bounds, three independent acceptance balance observations");
Console.WriteLine("BOUNDARY no Store/Host/receipt transaction/native execution; actualResourceAssetBytes, explicit XP policy facade only");
