using Jianxia2.BusinessHost.OrdinaryCombat;
static class Program
{
 static int checks;
 static void Good(Ordinary35CashChange[] changes,long last,long balance){Ordinary35CashOrder.Require(changes,10,1000,last,balance);checks++;}
 static void Bad(Ordinary35CashChange[] changes,long last,long balance){try{Ordinary35CashOrder.Require(changes,10,1000,last,balance);}catch(InvalidDataException){checks++;return;}throw new Exception("accepted bad ordered cash tail");}
 static void Main()
 {
  Good([],10,1000);
  Good([],14,1000); // Non-cash revision gaps do not manufacture transactions.
  Good([new(13,14,950,1150),new(10,11,1000,900),new(11,12,900,950)],14,1150); // NPC pay, task reward, later task in producer-group order.
  Good([new(10,11,1000,900),new(11,12,900,1000)],12,1000); // Real pay/refund positions; invocation authentication is outside this helper.
  Bad([],14,1001); // Unknown final cash difference.
  Bad([new(10,11,1000,900),new(11,12,950,1000)],12,1000); // Unknown intervening cash.
  Bad([new(10,11,1000,900),new(10,11,900,1000)],11,1000); // Duplicate actor revision.
  Bad([new(9,10,1000,900)],12,900); // Before upgrade anchor.
  Bad([new(10,12,1000,900)],12,900); // Producer mutation skipped a revision.
  Bad([new(12,13,1000,900)],12,900); // Future event.
  Bad([new(10,11,1000,-1)],11,0);
  Console.WriteLine($"{checks} actual cash-order value checks passed; producer/Store/Host not executed");
 }
}
