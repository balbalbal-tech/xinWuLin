using Jianxia2.Server.GS.SourceSpawnSelection;
int checks=0;
void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
void Reject(Action a,string name){bool rejected=false;try{a();}catch(ArgumentException){rejected=true;}Check(rejected,name);}
uint state=0;Check(Recovered_InitialPointSelector.Next(ref state,0)==0&&state==0,"zero bound preserves seed");
Check(Recovered_InitialPointSelector.Next(ref state,64)==5&&state==0x7385,"LCG first");
uint expected=unchecked(state*0xf25U+0x7385U);Check(Recovered_InitialPointSelector.Next(ref state,17)==expected%17&&state==expected,"LCG continuation");
SourceAnchor[] anchors=[new(1000,2000),new(3000,4000),new(5000,6000)];
var use=new int[3];state=0;
var first=Recovered_InitialPointSelector.Select(anchors,3,use,ref state,(_,_)=>0);
Check(first.AnchorIndex==0&&use.SequenceEqual(new[]{1,0,0}),"first unused");
Check(first.RandomDraws.Count==1&&first.RandomDraws[0].Bound==64,"unused skips anchor RNG");
Check(first.AcceptedProbeSteps==249&&first.TerrainQueries==250,"249 probes plus initial");
var second=Recovered_InitialPointSelector.Select(anchors,3,use,ref state,(_,_)=>0);
Check(second.AnchorIndex==1&&use.SequenceEqual(new[]{1,1,0}),"state persists second unused");
use=[1,1,1];state=0;
var fallback=Recovered_InitialPointSelector.Select(anchors,3,use,ref state,(_,_)=>5);
Check(fallback.AnchorIndex==2&&fallback.RandomDraws.Count==2&&fallback.RandomDraws[0].Bound==3,"all used random fallback");
Check(fallback.Selected==anchors[2]&&fallback.AcceptedProbeSteps==0&&use[2]==2,"blocked first retains base and use");
use=[0,0,0];state=0;
var few=Recovered_InitialPointSelector.Select(anchors,1,use,ref state,(_,_)=>0);
Check(few.RandomDraws.Count==2&&few.TerrainQueries==249,"count larger than number skips initial checks");
use=[0,0,0];state=0;int calls=0;
var four=Recovered_InitialPointSelector.Select(anchors,3,use,ref state,(_,_)=>{calls++;return (byte)4;});
Check(four.AnchorIndex==0&&four.Selected==anchors[0]&&four.AcceptedProbeSteps==0&&calls==2,"4 accepted for anchor not probe");
use=[0,0,0];state=0;calls=0;
var skip=Recovered_InitialPointSelector.Select(anchors,3,use,ref state,(x,y)=>{calls++;return x==1000&&y==2000?(byte)5:(byte)1;});
Check(skip.RandomDraws.Count==2&&calls==4,"all invalid initial then random and first probe");
// Exact cardinal results and all 64 starting direction slots, using explicit synthetic seed/terrain.
for(uint seed=0;seed<64;seed++){
 uint s=seed;int[] counts=[0];var p=Recovered_InitialPointSelector.Select([new(1000,2000)],1,counts,ref s,(_,_)=>0);
 Check(p.Direction64==(int)(unchecked(seed*0xf25U+0x7385U)%64),"direction slot");
 Check(p.AcceptedProbeSteps==249&&counts[0]==1&&p.RandomDraws.Count==1,"all clear finite boundary");
 if(p.Direction64==0)Check(p.Selected==new SourceAnchor(1000,2498),"direction0");
 if(p.Direction64==16)Check(p.Selected==new SourceAnchor(502,2000),"direction16");
 if(p.Direction64==32)Check(p.Selected==new SourceAnchor(1000,1502),"direction32");
 if(p.Direction64==48)Check(p.Selected==new SourceAnchor(1498,2000),"direction48");
}
for(int stop=1;stop<=250;stop++){
 state=0;int[] counts=[0];int probe=0;
 var p=Recovered_InitialPointSelector.Select([new(1000,2000)],0,counts,ref state,(_,_)=>++probe==stop?(byte)4:(byte)0);
 Check(p.AcceptedProbeSteps==Math.Min(stop-1,249)&&probe==Math.Min(stop,249),"probe stop exact");
}
// Unknown callbacks preserve effects already performed, never invent terrain or silently retry.
state=0;use=[0,0,0];bool unknown=false;
try{Recovered_InitialPointSelector.Select(anchors,3,use,ref state,(_,_)=>null);}catch(InvalidOperationException){unknown=true;}
Check(unknown&&state==0&&use.All(x=>x==0),"unknown initial before side effects");
state=0;use=[0,0,0];unknown=false;
try{Recovered_InitialPointSelector.Select(anchors,0,use,ref state,(_,_)=>null);}catch(InvalidOperationException){unknown=true;}
Check(unknown&&state!=0&&use.Sum()==1,"unknown probe preserves prefix consumption");
state=0;int[] overflow=[int.MaxValue];
Recovered_InitialPointSelector.Select([new(1000,2000)],0,overflow,ref state,(_,_)=>1);
Check(overflow[0]==int.MinValue,"native dword usage wrap");
Reject(()=>{uint s=0;Recovered_InitialPointSelector.Select([],0,[],ref s,(_,_)=>0);},"empty rejected");
Reject(()=>{uint s=0;Recovered_InitialPointSelector.Select(anchors,3,[],ref s,(_,_)=>0);},"counter length rejected");
Reject(()=>{uint s=0;Recovered_InitialPointSelector.Select([new(int.MaxValue,0)],1,[0],ref s,(_,_)=>0);},"finite coordinate overflow rejected");
Reject(()=>{uint s=0;Recovered_InitialPointSelector.Select(new SourceAnchor[32768],0,new int[32768],ref s,(_,_)=>0);},"signed short count rejected");
// Caller-side synthetic creator failure: selection effects are already committed, not a living-NPC claim.
uint failedState=7,controlState=7;int[] failedCounts=[0,0,0],controlCounts=[0,0,0];
var failedSelection=Recovered_InitialPointSelector.Select(anchors,3,failedCounts,ref failedState,(_,_)=>0);
var controlSelection=Recovered_InitialPointSelector.Select(anchors,3,controlCounts,ref controlState,(_,_)=>0);
bool SyntheticCreatorFailure(SourceSelectionResult _) => false;
Check(!SyntheticCreatorFailure(failedSelection),"synthetic creator reports failure");
Check(failedState==controlState&&failedCounts.SequenceEqual(controlCounts),"failed creation retains consumed prefix");
var afterFailure=Recovered_InitialPointSelector.Select(anchors,3,failedCounts,ref failedState,(_,_)=>0);
var afterControl=Recovered_InitialPointSelector.Select(anchors,3,controlCounts,ref controlState,(_,_)=>0);
Check(afterFailure.AnchorIndex==afterControl.AnchorIndex&&afterFailure.Selected==afterControl.Selected,"next selection not rewound");
Check(failedState==controlState&&failedCounts.SequenceEqual(controlCounts),"continuation state same");
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,syntheticTerrain=true,originalGsExecuted=false,hostWired=false}));
