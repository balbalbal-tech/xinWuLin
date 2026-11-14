using Jianxia2.BusinessHost.Quest293Transactions;
using Jianxia2.BusinessHost.Quest294Transactions;

if(args.Length!=1)throw new InvalidOperationException("explicit fixed source root required");
var source=Quest294SourceCatalog.Load(args[0]);
if(source.ActualFileDigests.Count!=6||Quest294SourceCatalog.Files.Any(f=>source.ActualFileDigests[f.Path]!=f.Sha256))throw new Exception("source hashes");
void Require(bool b,string tag){if(!b)throw new Exception(tag);}
void Reject(Action action,string tag){try{action();}catch(InvalidDataException){return;}throw new Exception("accepted: "+tag);}
// Semantically unchanged bytes may differ. SourceDigest remains the historical catalog identity.
string scratch=Path.Combine(Path.GetTempPath(),"quest294-loaded-source-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(scratch);
try {
 foreach(var f in Quest294SourceCatalog.Files){var target=Path.Combine(scratch,f.Path);Directory.CreateDirectory(Path.GetDirectoryName(target)!);File.Copy(Path.Combine(args[0],f.Path),target);}
 var mainFile=Path.Combine(scratch,"settings/gtask/gtask_main.txt");var originalMain=File.ReadAllBytes(mainFile);
 var lf=System.Text.Encoding.Latin1.GetString(originalMain).Replace("\r\n","\n");File.WriteAllBytes(mainFile,System.Text.Encoding.Latin1.GetBytes(lf));
 var changed=Quest294SourceCatalog.Load(scratch);Require(changed.SourceDigest==source.SourceDigest,"LF must not change historical identity");
 File.WriteAllBytes(mainFile,System.Text.Encoding.Latin1.GetBytes(lf.Replace("\n","\r\n")));
 Require(Quest294SourceCatalog.Load(scratch).SourceDigest==source.SourceDigest,"CRLF accepted");
 var lua=Path.Combine(scratch,"script/task/global_task/gtask_head.lua");File.AppendAllText(lua,"\n-- nonfunctional audit comment\n",System.Text.Encoding.ASCII);
 var commented=Quest294SourceCatalog.Load(scratch);Require(commented.SourceDigest==source.SourceDigest&&commented.ActualFileDigests["script/task/global_task/gtask_head.lua"]!=source.ActualFileDigests["script/task/global_task/gtask_head.lua"],"comment allowed with different audit digest");
 var text=System.Text.Encoding.Latin1.GetString(originalMain);Require(text.Contains("\t294\t"),"fixture row");File.WriteAllBytes(mainFile,System.Text.Encoding.Latin1.GetBytes(text.Replace("\t294\t","\t999294\t")));
 Reject(()=>Quest294SourceCatalog.Load(scratch),"required task ID missing");File.WriteAllBytes(mainFile,originalMain);
 File.WriteAllBytes(lua,new byte[2*1024*1024+1]);Reject(()=>Quest294SourceCatalog.Load(scratch),"read budget");
 File.Delete(lua);bool missingRejected=false;try{Quest294SourceCatalog.Load(scratch);}catch(FileNotFoundException){missingRejected=true;}Require(missingRejected,"missing required file");
} finally {Directory.Delete(scratch,true);}

Dictionary<int,long> Seed(){var t=Enumerable.Range(2968,40).ToDictionary(i=>i,i=>0L);t[3017]=8192|15;t[3359]=21;t[3360]=1;return t;}
var tasks=Seed();var accepted=Quest294SourceDelta.Accept(tasks,100,3,50);
Require(accepted.Tasks[2968]==294&&accepted.CounterBefore==1&&accepted.CounterAfter==2&&accepted.ExperienceAfter==100&&accepted.Tasks[3359]==21,"accept exact transformation");
Require(tasks[2968]==0&&tasks[3360]==1,"input unchanged");
var finished=Quest294SourceDelta.Finish(accepted.Tasks,100,accepted.ActiveSlot,2,3,50);
Require(finished.Tasks[2968]==0&&finished.Tasks[3017]==(8192|16384|15)&&finished.ExperienceAfter==120&&finished.Tasks[3360]==2&&finished.Tasks[3359]==21,"finish exact transformation");
foreach(var (cells,weight) in new[]{(2,50L),(3,49L)}){
 Reject(()=>Quest294SourceDelta.Accept(tasks,100,cells,weight),"accept reserve");
 Reject(()=>Quest294SourceDelta.Finish(accepted.Tasks,100,2968,2,cells,weight),"finish reserve");
}
var missing=Seed();missing[3017]=15;Reject(()=>Quest294SourceDelta.Accept(missing,100,3,50),"completed283 alone is insufficient");
var wrong=Seed();wrong[3360]=0;Reject(()=>Quest294SourceDelta.Accept(wrong,100,3,50),"counter origin");
var occupied=Seed();occupied[2978]=1;Reject(()=>Quest294SourceDelta.Accept(occupied,100,3,50),"auxiliary slot occupied");
Reject(()=>Quest294SourceDelta.Accept(accepted.Tasks,100,3,50),"duplicate accept");
Reject(()=>Quest294SourceDelta.Finish(tasks,100,2968,2,3,50),"finish without acceptance");
Reject(()=>Quest294SourceDelta.Finish(accepted.Tasks,100,2968,1,3,50),"wrong acceptance counter");
Reject(()=>Quest294SourceDelta.Finish(finished.Tasks,120,2968,2,3,50),"duplicate finish");
var c293=new Quest293BalanceCheckpoint((2,100,100),1,6);var c294=new Quest294BalanceCheckpoint((4,120,120),1,6);
c293.Before(3,100);c294.Before(3,100);c293.Before(5,120);c294.Before(5,120);c293.Complete(140);c294.Complete(140);
Reject(()=>new Quest294BalanceCheckpoint((4,100,100),1,6).Before(5,120),"accept checkpoint mismatch");
Reject(()=>new Quest294BalanceCheckpoint((4,120,120),1,6).Before(4,120),"accept and XP revision collision");
Console.WriteLine("PASS non-blocking audit hashes, LF/CRLF and Lua-comment Load, required row/file/budget rejection, and294 row load; exact accept/finish delta and prerequisites; reserve and duplicate rejection; independent293/294 acceptance balance observations");
Console.WriteLine("BOUNDARY pure only: no complete receipts/transaction/Store/Host/client/native executed; real ResourceAssetBytes; only XP policy facade is explicit");
