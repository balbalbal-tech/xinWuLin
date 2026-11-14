using Jianxia2.Client.UI;
static class Checks {
 static void Need(bool v,string s){if(!v)throw new Exception(s);}
 static NewConfirmedTaskRecord R(uint q,long rev,string phase,int n)=>new(q,"own"+q,q==1201?"QuestRevision/Checkpoint":"StoreRevision/Aggregate",rev,new string('a',64),phase,n,q==1202?3:1,"title","history");
 static void Main(){
 var m=new NewConfirmedTaskRecords();object owner=new();m.Observe(owner);foreach(uint id in new uint[]{1201,1202,1203})m.ObserveSource(id,"own"+id);
 Need(m.Admit(owner,R(1201,200,"Active",0))&&m.Admit(owner,R(1202,2,"Active",1))&&m.Admit(owner,R(1203,1,"Ready",1)),"independent version domains");
 m.Select(1202);Need(m.Current?.QuestId==1202,"local selection");var held=m.Current;
 Need(!m.Admit(owner,R(1202,1,"Active",0))&&!m.Admit(owner,R(1202,2,"Ready",3))&&m.Current==held,"stale or same-root conflict");
 Need(!m.Admit(owner,R(1202,3,"Active",2) with{SourceOwner="foreign"}),"typed owner mismatch");Need(m.Current==held,"foreign incoming cannot evict current");
 Need(m.Admit(owner,R(1202,3,"Ready",3)),"cumulative progress no player life reset");
 Need(!m.Admit(owner,R(1201,201,"Active",0) with{RevisionDomain="StoreRevision/Aggregate"}),"no root mixing");
 m.ObserveSource(1202,"replacement");Need(m.Rows.All(x=>x.QuestId!=1202)&&m.Rows.Any(x=>x.QuestId==1201),"actual owner observation retires only corresponding row without incoming");
 Need(!m.Admit(owner,R(1202,99,"Completed",3))&&m.Admit(owner,R(1202,0,"Active",0) with{SourceOwner="replacement"}),"old owner blocked; new verified record accepted after observation");
 object next=new();m.Observe(next);Need(m.Rows.Count==0&&m.Current is null&&!m.Admit(owner,R(1201,201,"Ready",1)),"owner retirement");
 m.ObserveSource(1201,"own1201");
 Need(m.Admit(next,R(1201,0,"NotAccepted",0)),"fresh owner independent");m.Observe(null);Need(m.Rows.Count==0,"disconnect clear");
 Console.WriteLine("PASS: three independent typed domains, readonly selection, stale/equivocal roots, typed owner mismatch, cumulative progress and disconnect retirement. Pure model only.");
 }
}
