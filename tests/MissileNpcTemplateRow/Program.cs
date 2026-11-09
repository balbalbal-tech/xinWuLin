using Jianxia2.SourceComponents;
using System.Security.Cryptography;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
byte[] raw=File.ReadAllBytes("server-business/Online/CombatTestMap/Resources/npcs.original.txt");
C(Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant()=="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47");
var table=new NpcTemplateRawTable(raw,false);
for(int row=1;row<=table.RowCount;row++)
{
 var rows=new Rows{Records=new[]{(0x25b,row)}};
 var result=MissileNpcTemplateRow.ResolveReached6ab184(rows,9,table);
 table.TryReadCell(row-1,0,out var original);
 if(original.IsEmpty||original.Span[0]==0){C(result is null);continue;}
 var bytes=new byte[32];original.Span[..Math.Min(31,original.Length)].CopyTo(bytes);
 C(result.HasValue);C(result!.Value.PhysicalRow==row);C(result.Value.Name32.SequenceEqual(bytes));
 C(result.Value.NameKey==NpcDefendTemplateLookup.NameKey(bytes));
 C(rows.Trace.SequenceEqual(new[]{"count:9","record:9:0:60","record:9:0:56"}));
}
var invalid=new Rows{Records=new[]{(0x25b,0),(0x25b,2)}};
C(MissileNpcTemplateRow.ResolveReached6ab184(invalid,1,table)is null);C(invalid.Trace.Count==3);
invalid=new Rows{Records=new[]{(0x25b,table.RowCount+1)}};C(MissileNpcTemplateRow.ResolveReached6ab184(invalid,1,table)is null);
int validRow=1;while(!table.TryReadCell(validRow-1,0,out var found)||found.IsEmpty)validRow++;
var mixed=new Rows{Records=new[]{(5,123),(0x25b,validRow)}};
C(MissileNpcTemplateRow.ResolveReached6ab184(mixed,2,table)!.Value.PhysicalRow==validRow);
C(mixed.Trace.SequenceEqual(new[]{"count:2","record:2:0:60","count:2","record:2:1:60","record:2:1:56"}));
var dynamicRows=new Rows{Records=new[]{(1,0),(0x25b,2)},Counts=new Queue<int>(new[]{2,0})};
C(MissileNpcTemplateRow.ResolveReached6ab184(dynamicRows,1,table)is null);
var tiny=new NpcTemplateRawTable(System.Text.Encoding.ASCII.GetBytes("header\nx \t1\n"+new string('A',40)+"\t2\n"),false);
var spaced=MissileNpcTemplateRow.ResolveReached6ab184(new Rows{Records=new[]{(0x25b,2)}},0,tiny)!.Value;
C(spaced.Name32[1]==32);C(spaced.NameKey!=NpcDefendTemplateLookup.NameKey(new byte[]{120}));
var truncated=MissileNpcTemplateRow.ResolveReached6ab184(new Rows{Records=new[]{(0x25b,3)}},0,tiny)!.Value;
C(truncated.Name32.Take(31).All(b=>b==65)&&truncated.Name32[31]==0);
C(MissileNpcTemplateRow.ResolveReached6ab184(new Rows{Records=Array.Empty<(int,int)>()},0,tiny)is null);
Console.WriteLine($"PASS {n} checks; {table.RowCount} original physical rows; no NPC creation/Host");
class Rows:IMissileNpcEffectRows
{
 public (int Id,int Row)[]Records=Array.Empty<(int,int)>();public Queue<int>?Counts;public List<string>Trace=new();
 public int ReadCount(int l){Trace.Add($"count:{l}");return Counts?.Dequeue()??Records.Length;}
 public int ReadRecordDword(int l,int i,int field){Trace.Add($"record:{l}:{i}:{field}");return field==0x3c?Records[i].Id:field==0x38?Records[i].Row:throw new Exception();}
}
