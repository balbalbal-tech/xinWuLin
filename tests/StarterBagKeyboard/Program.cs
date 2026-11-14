using Jianxia2.Client.UI;
static class Program
{
 static void Need(bool ok,string message){if(!ok)throw new System.Exception(message);}
 static void Main()
 {
  var g=new StarterBagEscapeGate();
  Need(g.Observe(true,false,true,true)==StarterBagEscapeGate.Decision.CloseDetails,"first escape details only");
  Need(g.Observe(true,true,true,false)==StarterBagEscapeGate.Decision.Consume,"held echo cannot close bag");
  Need(g.Observe(true,true,true,false)==StarterBagEscapeGate.Decision.Consume,"repeated echo");
  Need(g.Observe(false,false,true,false)==StarterBagEscapeGate.Decision.Pass,"release resets");
  Need(g.Observe(true,false,true,false)==StarterBagEscapeGate.Decision.Pass,"next escape existing close");
  g.Observe(true,false,true,true);
  Need(g.Observe(true,false,true,false)==StarterBagEscapeGate.Decision.Pass,"new non-echo resets without delivered release");
  g.Observe(true,false,true,true);g.Reset();
  Need(g.Observe(true,true,true,false)==StarterBagEscapeGate.Decision.Pass,"retire resets");
  Need(g.Observe(true,false,false,true)==StarterBagEscapeGate.Decision.Pass,"foreign modal no close");
  System.Console.WriteLine("PASS layered Escape, echo suppression, release/new press reset, retire, foreign modal; no UI runtime");
 }
}
