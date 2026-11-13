using System.Text.Json;
public static class Program
{
 public static void Main(string[] args)
 {
  if(args.Length!=1||(args[0]!="baseline"&&args[0]!="candidate"))throw new Exception("mode label only");
  var rows=new List<object>();
  // 1. Counterexample: newer B is selected while accepted old walk leaves B.
  var gap=new ControlledPortalSelection();gap.Contact("B");gap.Outstanding();gap.Select("B");
  rows.Add(gap.Capture("gap:selected"));gap.SupplyValidSameEpochPosition(21,9);gap.Tick();
  rows.Add(gap.Capture("gap:away"));
  // 2. A later contact position is explicitly supplied to both versions.
  // It is not treated as a real server response or inferred from a command.
  var complete=new ControlledPortalSelection();complete.Contact("B");complete.Outstanding();complete.Select("B");
  complete.SupplyValidSameEpochPosition(21,9);complete.Tick();
  complete.SupplyValidSameEpochPosition(22,0,"B");complete.Tick();complete.Tick();
  rows.Add(complete.Capture("completion:once"));
  // 3. C is distant, so latest C overwrites a B queue without sending B.
  var newer=new ControlledPortalSelection();newer.Contact("B");newer.Outstanding();newer.Select("B");newer.Select("C");
  newer.SupplyValidSameEpochPosition(21,9);newer.Tick();newer.SupplyValidSameEpochPosition(22,10,"C");newer.Tick();newer.Tick();
  rows.Add(newer.Capture("newer:C"));
  // 4. Controlled Escape branch clears only local pending/queued intent.
  var cancel=new ControlledPortalSelection();cancel.Contact("B");cancel.Outstanding();cancel.Select("B");cancel.ControlledEscapeCancellation();
  rows.Add(cancel.Capture("cancel:retained_old_command"));cancel.SupplyValidSameEpochPosition(21,9);cancel.Tick();
  rows.Add(cancel.Capture("cancel:late_position"));
  // 5. Existing admission rejection paths.
  foreach(string name in new[]{"sent","stale_epoch","unavailable","member","health"})
  {
   var reject=new ControlledPortalSelection();reject.Contact("B");
   if(name=="sent")reject.SentSetup();
   if(name=="unavailable")reject.Unavailable("B");
   if(name=="member")reject.MemberDenied();
   if(name=="health")reject.HealthDenied();
   reject.Select("B",name=="stale_epoch"?6:7);
   rows.Add(reject.Capture("guard:"+name));
  }
  // 6. No outstanding command near/far behavior and controlled retirement.
  var near=new ControlledPortalSelection();near.Contact("B");near.Select("B");near.Tick();near.Tick();rows.Add(near.Capture("existing:near"));
  var far=new ControlledPortalSelection();far.Select("B");far.Tick();far.SupplyValidSameEpochPosition(21,0,"B");far.Tick();far.Tick();rows.Add(far.Capture("existing:far"));
  var retire=new ControlledPortalSelection();retire.Contact("B");retire.Outstanding();retire.Select("B");retire.RetireControlled();retire.Tick();rows.Add(retire.Capture("existing:retired"));
  if(rows.Count!=14)throw new Exception("row inventory");
  Console.WriteLine(JsonSerializer.Serialize(new{Schema="portal-newer-selection-controlled-v1",Mode=args[0],Groups=6,Rows=rows}));
 }
}
