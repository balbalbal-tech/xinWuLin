using System.Text.Json;
public static class Program
{
 public static void Main(string[] args)
 {
  if(args.Length!=1||(args[0]!="baseline"&&args[0]!="candidate"))throw new Exception("mode label only");
  var rows=new List<object>();
  foreach(string name in new[]{"none","ground","B","C","reject"})
  {
   var f=new ControlledStopReceipt();f.Begin();
   if(name=="ground")f.Ground();
   if(name is "B" or "C" or "reject")f.Select("B");
   if(name=="C")f.Select("C");
   rows.Add(f.Capture(name+":queued"));
   f.Receipt(accepted:name!="reject");rows.Add(f.Capture(name+":receipt"));
   // Exact Host ordering supplied as a fixture input, not simulated socket delivery.
   f.State(name=="reject"?20:21);rows.Add(f.Capture(name+":state"));
  }
  var old=new ControlledStopReceipt();old.Begin();old.Select("B");rows.Add(old.Capture("old_id:queued"));
  old.Receipt(id:99);rows.Add(old.Capture("old_id:ignored"));
  old.Receipt();rows.Add(old.Capture("old_id:receipt"));
  old.State(21);rows.Add(old.Capture("old_id:state"));
  if(rows.Count!=19)throw new Exception("row inventory");
  Console.WriteLine(JsonSerializer.Serialize(new{Schema="portal-stop-receipt-controlled-v1",Mode=args[0],Groups=6,Rows=rows}));
 }
}
