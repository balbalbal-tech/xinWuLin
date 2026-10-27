import json
from pathlib import Path
T=Path(__file__).resolve().parents[1];x=json.loads((T/'evidence/actual-import.json').read_text());rows=[]
for name in ['hurt','death']:
 c=next(c for c in x['clips'] if c['name']==name);assert c['length']==1 and c['tracks']==({'hurt':22,'death':25}[name])
 rows.append(' private static readonly Track[] '+name.capitalize()+' = {\n'+',\n'.join('  new('+str(t['kind'])+','+json.dumps(t['path'])+',31)' for t in c['channels'])+'\n };')
code='''namespace Jianxia2.Client.Business;
// Exact Godot4.6.3 AppendFromBuffer import of pinned Wulai source. Source99 channels != runtime tracks.
public static class NewWorldImportedMotionContract
{
 public sealed record Track(int Kind,string Path,int Keys);
'''+ '\n'.join(rows)+'''
 public static IReadOnlyList<Track> Expected(string clip)=>clip switch{"hurt"=>Array.AsReadOnly(Hurt),"death"=>Array.AsReadOnly(Death),_=>Array.Empty<Track>()};
 public static bool Validate(string clip,double length,IReadOnlyList<Track> actual,IReadOnlyList<double[]> times)
 {
  var expected=Expected(clip);
  if(expected.Count==0||length!=1d||actual.Count!=expected.Count||times.Count!=expected.Count)return false;
  for(int i=0;i<expected.Count;i++)
  {
   if(actual[i]!=expected[i]||times[i].Length!=31)return false;
   for(int k=0;k<31;k++)if(!double.IsFinite(times[i][k])||Math.Abs(times[i][k]-k/30d)>0.000001)return false;
  }
  return true;
 }
}
'''
(T/'overlay/client/Business/NewWorldImportedMotionContract.cs').write_text(code)
