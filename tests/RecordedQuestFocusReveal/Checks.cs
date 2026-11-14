using Jianxia2.Client.UI;
static class Checks
{
 static void Main(){
  Check(100,500,100,10,30,100); // already visible
  Check(100,500,100,-20,30,80); // above
  Check(100,500,100,90,30,120); // below
  Check(100,500,100,10,130,110); // oversized: show start
  Check(0,500,100,-20,30,0);Check(490,500,100,90,30,500);
  Check(100,500,0,10,30,100);Check(100,500,100,float.NaN,30,100);
  Console.WriteLine("PASS 8 reveal-offset checks; exact helper only, no native UI.");
 }
 static void Check(float offset,float max,float viewport,float top,float height,float expected){if(NewRecordedQuestJournalView.RevealOffset(offset,max,viewport,top,height)!=expected)throw new Exception("reveal_offset");}
}
