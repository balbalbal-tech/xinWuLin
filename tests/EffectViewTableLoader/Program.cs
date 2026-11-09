using Jianxia2.SourceComponents;
using System.Text;
int n=0;void Check(bool b){n++;if(!b)throw new Exception($"check {n}");}
var t=EffectViewNotification.LoadReachedRawTable(Encoding.ASCII.GetBytes("label\ta\tb\tc\td\te\tf\textra\r\n999\t-1\t65536\t65537\t\t  +695junk\t-65537\t777\r\n1\t42\r\n"),false);
ushort[] expected={65535,0,1,0,695,65535};for(int c=0;c<6;c++)Check(t[0,c]==expected[c]);
Check(t[1,0]==42);for(int r=1;r<164;r++)for(int c=0;c<6;c++)if(r!=1||c!=0)Check(t[r,c]==0);
try{EffectViewNotification.LoadReachedRawTable([],true);throw new Exception();}catch(NotSupportedException){Check(true);}
byte[] raw=File.ReadAllBytes(args[0]);var actual=EffectViewNotification.LoadReachedRawTable(raw,false);
// Independent raw original-file oracle: original data has ordinary tab/CRLF rows.
var lines=Encoding.Latin1.GetString(raw).Split('\n');int nonzero=0,matches695=0,sends=0;
for(int r=0;r<164;r++)for(int c=0;c<6;c++)
{
 string[] fields=r+1<lines.Length?lines[r+1].TrimEnd('\r').Split('\t'):[];
 int parsed=c+1<fields.Length&&!string.IsNullOrWhiteSpace(fields[c+1])?int.Parse(fields[c+1]):0;
 Check(actual[r,c]==unchecked((ushort)parsed));if(parsed!=0)nonzero++;if(parsed==695)matches695++;
}
Check(nonzero==336);
// Every observed positive skill is fed through the actual notification selector.
var skills=new HashSet<int>();for(int r=0;r<164;r++)for(int c=0;c<6;c++)if(actual[r,c]!=0)skills.Add(actual[r,c]);
foreach(int skill in skills)
{
 int expectedRows=0;for(int r=0;r<164;r++){bool hit=false;for(int c=0;c<6;c++)hit|=actual[r,c]==skill;if(hit)expectedRows++;}
 int emitted=0;actual.NotifyReached70f7a0(skill,1,123,_=>0,()=>17,(recipient,p)=>{Check(recipient==17&&p.Length==7&&p[0]==0x4d);emitted++;});Check(emitted==expectedRows);sends+=emitted;
}
Console.WriteLine($"PASS {n} checks; source nonzero={nonzero}, distinct={skills.Count}, skill695 cells={matches695}, notifications={sends}. Transport callback is synthetic.");
