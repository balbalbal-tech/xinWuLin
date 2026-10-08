using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;

if(args.Length != 1)throw new ArgumentException("PROBE");
string probe=args[0],temp=Path.Combine(Path.GetTempPath(),"lifecycle-probe-"+Guid.NewGuid().ToString("N"));
int assertions=0;
void Check(bool value,string label){assertions++;if(!value)throw new Exception("CHECK_FAILED: "+label);}
try
{
    using var f=new ProposalFixture(temp);
    uint other=0;
    if(probe=="notice") { other=f.AddOwner();f.Service.NotifyWholeTargetUnavailable(other,false); }
    WholeHostSession? session=new(f.Id,f.Owner.Generation,1,1);
    f.Service.ConfigureWholeSessionFence(f.Store,_=>session,()=>true);
    var context=f.Service.BeginWholeProposalSession(f.Id);
    if(probe=="dirty")f.Store.BeforeReplace=()=>{f.State.AdventurePlayers[f.Id].Experience++;throw new IOException("contaminate then fail root checkpoint");};
    Check(f.Cast().Accepted,"cast accepted");
    if(probe=="dirty")
    {
        bool rejected=false;try{f.Service.PrepareWholeLifecycleTransition(context,WholeLifecycleChange.Movement,10400);}catch(InvalidOperationException e){rejected=e.Message=="whole_proposal_unowned_dirty_state";}
        Check(rejected,"unowned dirty callback state rejected");
    }
    else
    {
        var p=f.Service.PrepareNextWholeTransition(context,10400)!;
        if(probe=="issuer")
        {
            var altered=p.CopySnapshot();altered.AdventurePlayers[f.Id].Experience++;BusinessStore.Validate(altered);
            var forged=new PreparedWholeTransition(f.Service,f.Id,10400,f.Bytes(),altered,f.Owner.LastEventId,context);
            var disk=File.ReadAllBytes(f.File);var before=f.Bytes();
            Check(f.Service.ApplyWholeTransition(f.Store,forged).Code=="whole_proposal_wrong_owner","constructor forgery rejected");
            Check(disk.SequenceEqual(File.ReadAllBytes(f.File))&&before.SequenceEqual(f.Bytes()),"no forged disk/live divergence");
        }
        else if(probe=="notice")
        {
            bool blocked=false;f.Store.BeforeReplace=()=>{try{f.Service.TakeWholeMutationNotices();}catch(InvalidOperationException e){blocked=e.Message=="whole_proposal_notice_reentry";}};
            Check(f.Service.ApplyWholeTransition(f.Store,p).Applied,"outer apply successful");
            Check(blocked,"drain reentry blocked");
            Check(f.Service.TakeWholeMutationNotices().SetEquals(new[]{f.Id,other})&&f.Service.TakeWholeMutationNotices().Count==0,"each notice drained once");
        }
        else if(probe=="postreplace")
        {
            f.Store.AfterWholeTransitionReplace=()=>f.State.AdventurePlayers[f.Id].Experience++;
            Check(f.Service.ApplyWholeTransition(f.Store,p).Code=="whole_proposal_commit_faulted","post-replace canonical mismatch latches");
            Check(!f.Service.IsSaved&&f.Store.WholeTransitionUnpublished&&f.Service.TakeWholeMutationNotices().Count==0,"no false saved or notification");
        }
        else throw new ArgumentException("unknown probe");
    }
    Console.WriteLine(JsonSerializer.Serialize(new{passed=true,probe,assertions}));
}
finally{Directory.Delete(temp,true);}
