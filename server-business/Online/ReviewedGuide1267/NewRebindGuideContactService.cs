using System.Collections.Immutable;
using Jianxia2.BusinessHost.SourceItems;
using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Explicit server-owned service, not a global opcode or read-session upgrade.
// Requests carry no player pose, level, reward or client-authored source record.
internal sealed class NewRebindGuideContactService:IDisposable
{
 readonly RebindMapEntrySession map;readonly NewGuide1267SourceBinding binding;readonly NewCombinedRebindContactWorld world;readonly G.IMonotonicClock clock;long sequence;bool closed,attached;
 internal NewRebindGuideContactService(RebindMapEntrySession map,NewConfiguredWorldCatalog catalog,NewGuide1267SourceBinding binding,G.IMonotonicClock clock)
 {this.map=map;this.binding=binding;this.clock=clock;world=map.WithCurrent((store,lease,journal,root)=>new NewCombinedRebindContactWorld(store,lease,journal,catalog,binding,clock));}
 void Request(long id,long revision,string hash,CombatQuestSnapshot current)
 {ObjectDisposedException.ThrowIf(closed,this);if(id<=sequence||id<1)throw new InvalidOperationException("rebind_task_sequence");sequence=id;if(revision!=current.StoreRevision||hash!=current.AggregateSha256){world.Cancel();throw new InvalidOperationException("rebind_task_root_cas");}}
 internal ImmutableArray<NewGuide1267Page> Begin1267(long id,long revision,string hash,long entityId)
 {
  lock(map.Gate)return map.WithCurrent((store,lease,journal,root)=>{
   Request(id,revision,hash,root);world.Cancel();var source=binding.Require(1267);
   if(entityId!=source.Publisher.Identity.EntityId)throw new InvalidOperationException("rebind_task_selected_entity");
   world.RequireSourceContact(1267,true,source.Publisher.Identity);
   if(root.ReviewedGuides1267!.Revision==0){world.Run(()=>store.AttachReviewedGuide1267(lease,root,world,clock));attached=true;}
   else if(!attached)throw new InvalidOperationException("rebind_task_explicit_restore_required");
   // Existing journals require the explicit cold-rebind workflow; this endpoint
   // does not silently create a second Core or rewrite owner binding history.
   world.Begin(1267,true,source.Publisher.Identity);return source.AcceptancePages;
  });
 }
 internal void Acknowledge(long id,long revision,string hash,int page,uint group,uint dialogue,string textHash)
 {lock(map.Gate)map.WithCurrent((store,lease,journal,root)=>{Request(id,revision,hash,root);world.AcknowledgePage(page,group,dialogue,textHash);return true;});}
 internal G.OperationResult Accept1267(long id,long revision,string hash)
 {lock(map.Gate)return map.WithCurrent((store,lease,journal,root)=>{Request(id,revision,hash,root);var ticket=world.Run(()=>store.PrepareReviewedGuide1267(lease,root));try{return world.Run(()=>store.ConfirmReviewedGuide1267(lease,root,ticket));}finally{world.Cancel();}});}
 internal G.OperationResult Visit1267(long id,long revision,string hash)
 {lock(map.Gate)return map.WithCurrent((store,lease,journal,root)=>{Request(id,revision,hash,root);world.Cancel();var ticket=world.Run(()=>store.PrepareReviewedGuide1267Visit(lease,root));return world.Run(()=>store.ConfirmReviewedGuide1267Visit(lease,root,ticket));});}
 internal void BeginSubmit1267(long id,long revision,string hash,long entityId)
 {lock(map.Gate)map.WithCurrent((store,lease,journal,root)=>{Request(id,revision,hash,root);world.Cancel();var source=binding.Require(1267);if(entityId!=source.Verifier.Identity.EntityId)throw new InvalidOperationException("rebind_submit_selected_entity");world.Begin(1267,false,source.Verifier.Identity);return true;});}
 internal G.OperationResult Submit1267(long id,long revision,string hash)
 {lock(map.Gate)return map.WithCurrent((store,lease,journal,root)=>{Request(id,revision,hash,root);var ticket=world.Run(()=>store.PrepareReviewedGuide1267Submit(lease,root));try{return world.Run(()=>store.ConfirmReviewedGuide1267(lease,root,ticket));}finally{world.Cancel();}});}
 internal ImmutableArray<NewGuide1267Page> Begin1268(long id,long revision,string hash,long entityId)
 {lock(map.Gate)return map.WithCurrent((store,lease,journal,root)=>{Request(id,revision,hash,root);world.Cancel();if(!attached)throw new InvalidOperationException("rebind_task_explicit_restore_required");var source=binding.Require(1268);if(entityId!=source.Publisher.Identity.EntityId)throw new InvalidOperationException("rebind_task_selected_entity");world.Begin(1268,true,source.Publisher.Identity);return source.AcceptancePages;});}
 internal G.OperationResult Accept1268(long id,long revision,string hash)
 {lock(map.Gate)return map.WithCurrent((store,lease,journal,root)=>{Request(id,revision,hash,root);var ticket=world.Run(()=>store.PrepareReviewedGuide1268(lease,root));try{return world.Run(()=>store.ConfirmReviewedGuide1267(lease,root,ticket));}finally{world.Cancel();}});}
 internal G.OperationResult Visit1268(long id,long revision,string hash)
 {lock(map.Gate)return map.WithCurrent((store,lease,journal,root)=>{Request(id,revision,hash,root);world.Cancel();var ticket=world.Run(()=>store.PrepareReviewedGuide1268Visit(lease,root));return world.Run(()=>store.ConfirmReviewedGuide1267Visit(lease,root,ticket));});}
 internal void BeginSubmit1268(long id,long revision,string hash,long entityId)
 {lock(map.Gate)map.WithCurrent((store,lease,journal,root)=>{Request(id,revision,hash,root);world.Cancel();var source=binding.Require(1268);if(entityId!=source.Verifier.Identity.EntityId)throw new InvalidOperationException("rebind_submit_selected_entity");world.Begin(1268,false,source.Verifier.Identity);return true;});}
 internal G.OperationResult Submit1268(long id,long revision,string hash)
 {lock(map.Gate)return map.WithCurrent((store,lease,journal,root)=>{Request(id,revision,hash,root);var ticket=world.Run(()=>store.PrepareReviewedGuide1268Submit(lease,root));try{return world.Run(()=>store.ConfirmReviewedGuide1267(lease,root,ticket));}finally{world.Cancel();}});}
 internal ImmutableArray<NewGuide1267Page> Begin1269(long id,long revision,string hash,long entityId)
 {lock(map.Gate)return map.WithCurrent((store,lease,journal,root)=>{Request(id,revision,hash,root);world.Cancel();if(!attached)throw new InvalidOperationException("rebind_task_explicit_restore_required");var source=binding.Require(1269);if(entityId!=source.Publisher.Identity.EntityId)throw new InvalidOperationException("rebind_task_selected_entity");world.Begin(1269,true,source.Publisher.Identity);return source.AcceptancePages;});}
 internal G.OperationResult Accept1269(long id,long revision,string hash)
 {lock(map.Gate)return map.WithCurrent((store,lease,journal,root)=>{Request(id,revision,hash,root);var ticket=world.Run(()=>store.PrepareReviewedGuide1269(lease,root));try{return world.Run(()=>store.ConfirmReviewedGuide1267(lease,root,ticket));}finally{world.Cancel();}});}
 internal G.OperationResult Visit1269(long id,long revision,string hash)
 {lock(map.Gate)return map.WithCurrent((store,lease,journal,root)=>{Request(id,revision,hash,root);world.Cancel();var ticket=world.Run(()=>store.PrepareReviewedGuide1269Visit(lease,root));return world.Run(()=>store.ConfirmReviewedGuide1267Visit(lease,root,ticket));});}
 internal void BeginSubmit1269(long id,long revision,string hash,long entityId)
 {lock(map.Gate)map.WithCurrent((store,lease,journal,root)=>{Request(id,revision,hash,root);world.Cancel();var source=binding.Require(1269);if(entityId!=source.Verifier.Identity.EntityId)throw new InvalidOperationException("rebind_submit_selected_entity");world.Begin(1269,false,source.Verifier.Identity);return true;});}
 internal G.OperationResult Submit1269(long id,long revision,string hash)
 {lock(map.Gate)return map.WithCurrent((store,lease,journal,root)=>{Request(id,revision,hash,root);var ticket=world.Run(()=>store.PrepareReviewedGuide1269Submit(lease,root));try{return world.Run(()=>store.ConfirmReviewedGuide1267(lease,root,ticket));}finally{world.Cancel();}});}
 internal void Cancel(long id,long revision,string hash){lock(map.Gate)map.WithCurrent((store,lease,journal,root)=>{Request(id,revision,hash,root);world.Cancel();return true;});}
 public void Dispose(){lock(map.Gate){closed=true;world.Dispose();}}
}
