using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business.ConfiguredWorld;
// Controlled exact source slices, NOT Main, keyboard routing, ACK or admission.
public sealed class ControlledPortal
{
 private NewConfiguredWorldPosition? position=new(25,1,7,20,0,0);
 private NewConfiguredPortalStatus[] portals=[new(new("fixture-portal",25,1,1,"fixture",0,0,8,1,0,0,"controlled"),true,"")];
 private string? pendingPortal="fixture-portal";private bool travelSent;
 private (double X,double Z)? queuedMove;private long? commandRevision;private long commandEpoch=7;
 private bool FieldPortalTravelAllowed=true;
 private sealed class Options {public bool FieldAiV4Enabled=false;}
 private sealed class Manual {public bool CanEnterWorld=true;}
 private Options? options=new();private Manual manualLevel=new();
 private sealed class Presentation {public int Calls;public void RefreshPortalFeedback(string? key,bool sent){if(key is not null||sent)throw new Exception("unexpected feedback");Calls++;}}
 private sealed class Status {public string Text="";}
 private sealed class Viewport {public int Handled;public void SetInputAsHandled()=>Handled++;}
 private Presentation presentation=new();private Status status=new();private Viewport viewport=new();
 private Viewport GetViewport()=>viewport;
 public bool Contact=true;public int ContactCalls,HealthCalls,CancelNpcCalls,ClearFieldCalls;
 public readonly List<NewConfiguredWorldTravelRequest> Sent=new();
 private bool FieldPortalMemberAllowed(NewConfiguredPortal p)=>p.Key=="fixture-portal";
 private bool PortalContactReady(NewConfiguredPortal p){ContactCalls++;return Contact;}
 private bool BeginPlayerHealthTravel(NewConfiguredPortal p){HealthCalls++;return true;}
 private void CancelNpcApproach()=>CancelNpcCalls++;
 private void ClearFieldAiMap()=>ClearFieldCalls++;
 private Task SendWarningFencedTravel(NewConfiguredWorldTravelRequest r){Sent.Add(r);return Task.CompletedTask;}
 public void Tick()=>TickPortalTravel();
 public void Outstanding(long revision=20){commandRevision=revision;commandEpoch=7;}
 public void Queue()=>queuedMove=(2,3);
 public void SupplyLaterPosition(){position=new(25,1,7,21,2,3);commandRevision=null;}
 public bool Pending=>pendingPortal is not null;
 public bool Queued=>queuedMove is not null;
 public bool SentFlag=>travelSent;
 public long? Command=>commandRevision;
 public long CommandEpoch=>commandEpoch;
 public int Handled=>viewport.Handled;
 public int FeedbackCalls=>presentation.Calls;
 public string StatusText=>status.Text;
 public void ControlledEscapeCancellation()
 {
  // Only the real policy predicate and verbatim branch body. No InputEvent dispatch.
  if(NewConfiguredPortalFeedback.CanCancelIntent(pendingPortal is not null,travelSent))
{pendingPortal=null;queuedMove=null;presentation.RefreshPortalFeedback(null,false);status.Text="已取消传送意图；已发送的步行仍由服务器处理，不会自动传送";GetViewport().SetInputAsHandled();return;}
 }
    private void TickPortalTravel()
    {
        if(position is null)return;
        if(FieldPortalTravelAllowed&&pendingPortal is{ } key&&!travelSent&&commandRevision is null&&queuedMove is null&&(options?.FieldAiV4Enabled!=true||manualLevel.CanEnterWorld))
        {
            var p=portals.FirstOrDefault(s=>s.Portal.Key==key&&s.Available)?.Portal;
            if(p is null||!FieldPortalMemberAllowed(p)){pendingPortal=null;return;}
            if(PortalContactReady(p))
            {if(!BeginPlayerHealthTravel(p))return;travelSent=true;CancelNpcApproach();if(options?.FieldAiV4Enabled==true)ClearFieldAiMap();_ =SendWarningFencedTravel(new NewConfiguredWorldTravelRequest(position.MapEpoch,position.Revision,key));}
        }
    }
}
