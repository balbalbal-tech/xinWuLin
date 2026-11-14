using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Correlation only. Never mounts a map, authorizes movement, retries or cancels.
internal sealed class NewTravelResultClientState
{
 internal enum Phase { SendUnconfirmed, OutcomeUnknown, NotCommitted, Committed }
 internal sealed record Attempt(NewTravelCorrelatedRequest Request,Phase State,NewTravelCorrelatedResult? Result);
 readonly Dictionary<long,Attempt> attempts=[];
 object? transport;int generation,receive;long highWater,life;
 internal NewTravelAgreement? Agreement {get;private set;}
 internal Attempt? Latest {get;private set;}
 internal bool Blocked=>attempts.Values.Any(a=>a.State is Phase.SendUnconfirmed or Phase.OutcomeUnknown);
 internal bool Matches(object t,int g,int r)=>ReferenceEquals(transport,t)&&generation==g&&receive==r&&Agreement is not null;
 internal bool Admit(object t,int g,int r,NewTravelAgreement agreement)
 {
  NewConfiguredTravelResultProtocol.Validate(agreement);
  if(Agreement is not null)
  {
   if(!Matches(t,g,r)||Agreement!=agreement)throw new InvalidDataException("travel_result_join_changed");
   throw new InvalidDataException("travel_result_duplicate_join"); // Never reset the high-water mark.
  }
  transport=t;generation=g;receive=r;Agreement=agreement;return true;
 }
 internal void Retire(){transport=null;Agreement=null;attempts.Clear();Latest=null;highWater=life=0;}
 internal void ObserveLife(long current)
 {
  if(current<1)return;
  if(life!=0&&life!=current){attempts.Clear();Latest=null;}
  life=current; // Request IDs remain monotonic across lives on this connection.
 }
 internal NewTravelCorrelatedRequest Begin(object t,int g,int r,NewOrdinaryPlayerLifeScope owner,long sequence,long revision,NewTravelTarget target)
 {
  if(!Matches(t,g,r)||Blocked||sequence!=life||highWater==long.MaxValue)throw new InvalidDataException("travel_result_issue_scope");
  var request=new NewTravelCorrelatedRequest(Agreement!,checked(highWater+1),owner,sequence,revision,target);
  NewConfiguredTravelResultProtocol.Validate(request);
  highWater=request.RequestId;
  if(attempts.Count==32)attempts.Remove(attempts.Keys.Min());
  Latest=new(request,Phase.SendUnconfirmed,null);attempts.Add(request.RequestId,Latest);return request;
 }
 internal Attempt? Accept(object t,int g,int r,NewTravelCorrelatedResult result)
 {
  NewConfiguredTravelResultProtocol.Validate(result);
  if(!Matches(t,g,r)||result.Request.Agreement!=Agreement||result.Request.LifeSequence!=life)return null;
  if(!attempts.TryGetValue(result.Request.RequestId,out var old))return null;
  if(old.Request!=result.Request)throw new InvalidDataException("travel_result_fingerprint_conflict");
  if(old.Result is{} prior)
  {
   if(prior==result)return null;
   if(prior.Outcome!=NewTravelOutcome.OutcomeUnknown||result.Outcome!=NewTravelOutcome.Committed)
    throw new InvalidDataException("travel_result_terminal_conflict");
  }
  var next=new Attempt(old.Request,result.Outcome switch{NewTravelOutcome.Committed=>Phase.Committed,NewTravelOutcome.NotCommitted=>Phase.NotCommitted,_=>Phase.OutcomeUnknown},result);
  attempts[old.Request.RequestId]=next;if(Latest?.Request.RequestId==old.Request.RequestId)Latest=next;return next;
 }
}
