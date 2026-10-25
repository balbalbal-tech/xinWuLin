using Jianxia2.BusinessHost;
int checks=0;
int[] values=[int.MinValue,-65537,-65536,-257,-256,-255,-254,-242,-250,-1,0,1,2,6,14,255,256,257,258,262,270,65535,65536,65537,int.MaxValue];
foreach(int g in values)foreach(int d in values)foreach(int p in values)
{
    var original=new SourceDropItemTuple(g,d,p);var view=original.ProjectNativeLookupKey();
    int bg=g&255,bd=d&255,wp=p&65535;bool forced=(bg==2&&bd==14)||(bg==1&&bd==6);
    var reason=bg==2&&bd==14?SourceNativeItemParticularReason.ForcedOneForTruncatedGenre2Detail14:bg==1&&bd==6?SourceNativeItemParticularReason.ForcedOneForTruncatedGenre1Detail6:SourceNativeItemParticularReason.LowWordPreserved;
    if(view.OriginalTuple!=original||view.TruncatedTuple!=new SourceDropItemTuple(bg,bd,wp)||view.LookupTuple!=new SourceDropItemTuple(bg,bd,forced?1:wp)||view.ParticularForced!=forced||view.ParticularReason!=reason||view.RuntimeEnabled||view.TruncationChanged!=(original!=view.TruncatedTuple))throw new Exception($"projection mismatch {original}");
    checks++;
}
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new {status="PASS",checks,runtimeEnabled=false,scope="pure key projection boundary checks; no lookup, item issuance or native execution"}));
