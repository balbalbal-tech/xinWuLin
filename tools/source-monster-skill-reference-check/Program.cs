using Jianxia2.BusinessHost;
using System.Text;
using System.Security.Cryptography;
using System.Globalization;
using System.Text.Json;
byte[] bytes=File.ReadAllBytes(args[0]);
string hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
if(hash!="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47")throw new Exception("source pin");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
string[] rows=Encoding.GetEncoding(936).GetString(bytes).Split("\r\n");
string[] headers=rows[0].Split('\t');SourceMonsterBehaviorConfiguration? fixture=null;int checkedRows=0,slots=0,changed=0;var counts=new Dictionary<string,int>();var missing=new List<object>();
for(int line=1;line<rows.Length;line++) {
 if(rows[line].Length==0)continue;
 string[] cells=rows[line].Split('\t');if(cells.Length!=54)throw new Exception("source width");
 string rowId="line:"+(line+1);
 var fields=cells.Select((raw,i)=>new SourceMonsterFieldConfiguration(rowId+":cell:"+i,i,headers[i],raw,
 raw.Length==0?SourceMonsterValueState.Empty:int.TryParse(raw,out _)?SourceMonsterValueState.Integer:SourceMonsterValueState.Opaque,
 int.TryParse(raw,out int n)?n:null)).ToArray();
 SourceMonsterReferenceConfiguration Ref(int i)=>new(fields[i].SourceKey,cells[i],null,cells[i].Length==0?SourceMonsterReferenceState.NotReferenced:SourceMonsterReferenceState.UnresolvedSourceReference,"unsupported");
 var behavior=new SourceMonsterBehaviorConfiguration("5988037fa7f800370581c30c23d3b12a37655a9c",rowId,Array.AsReadOnly(fields),fields[9],fields[23],fields[24],fields[38],Ref(37),Ref(46),Ref(52));
 fixture=behavior;var view=behavior.ReadSkillReferences();
 if(view.Slots.Count!=4||view.RuntimeEnabled||!ReferenceEquals(view.Behavior,behavior)||view.MasterSource.GetProperty("sha256").GetString()!="6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5")throw new Exception("query identity");
 foreach(var slot in view.Slots){slots++;foreach(var value in new[]{slot.Id,slot.Level,slot.RawChance}){if(value.IntegerValue is null||value.StoredValue is null)throw new Exception("pinned parse unsupported");if(value.Field.RawValue!=cells[value.Field.ColumnIndex]||value.RuntimeEnabled)throw new Exception("raw value changed");}
 if(slot.Id.IntegerValue!=slot.Id.StoredValue)changed++;
 var match=slot.DeclaredIntegerMatch;counts[match.Status.ToString()]=counts.GetValueOrDefault(match.Status.ToString())+1;
 if(match.Status==SourceMonsterSkillMatchStatus.MissingMasterId)missing.Add(new{line=line+1,name=cells[0],slot=slot.Slot,raw=slot.Id.Field.RawValue,id=slot.Id.IntegerValue});
 if(match.Candidates.Count>0){var c=match.Candidates.Single();if(c.SourceSkillId!=slot.Id.IntegerValue||c.Cells.Count!=61||c.RawRowSha256.Length!=64||c.Columns[0]!="ID")throw new Exception("master identity");}
 }
 if(line+1==48){var slot=view.Slots[0];if(cells[0]!="无赖"||slot.Id.IntegerValue!=701||slot.Level.IntegerValue!=2||slot.RawChance.IntegerValue!=100||slot.DeclaredIntegerMatch.Candidates.Single().SourceLine!=663)throw new Exception("pinned701");}
 checkedRows++;
}
SourceMonsterFieldConfiguration Field(string raw)=>new("synthetic",25,"技能1编号",raw,SourceMonsterValueState.Opaque,null);
int edges=0;
foreach(var x in new[]{("",0),(" ",0),("  +701junk",701),("-1",-1),("2147483647",int.MaxValue),("-2147483648",int.MinValue),(new string('0',31)+"701",0),("nonnumeric",0),("+",0)})foreach(int bits in new[]{8,16}){var v=SourceMonsterSkillReferenceReader.ReadInteger(Field(x.Item1),bits);if(v.IntegerValue!=x.Item2||v.StoredValue!=(bits==8?(x.Item2&255):(x.Item2&65535)))throw new Exception("boundary");edges++;}
foreach(var raw in new[]{"2147483648","-2147483649","７０１","1\0",new string('0',4097)}){var v=SourceMonsterSkillReferenceReader.ReadInteger(Field(raw),16);if(v.Status!=SourceMonsterSkillIntegerStatus.Unsupported||v.IntegerValue is not null||v.StoredValue is not null)throw new Exception("unsupported");edges++;}
var replacement=fixture!.Fields.ToArray();replacement[25]=replacement[25] with { RawValue="66237" };
var projected=(fixture with { Fields=Array.AsReadOnly(replacement) }).ReadSkillReferences().Slots[0];
if(projected.DeclaredIntegerMatch.Status!=SourceMonsterSkillMatchStatus.MissingMasterId||projected.NativeStoredIdMatch.Candidates.Single().SourceSkillId!=701||projected.Id.Field.RawValue!="66237")throw new Exception("separate narrowed join");edges++;
replacement[25]=replacement[25] with { RawValue="2147483648" };
projected=(fixture with { Fields=Array.AsReadOnly(replacement) }).ReadSkillReferences().Slots[0];
if(projected.DeclaredIntegerMatch.Status!=SourceMonsterSkillMatchStatus.UnsupportedId||projected.NativeStoredIdMatch.Status!=SourceMonsterSkillMatchStatus.UnsupportedId)throw new Exception("unsupported ambiguity kept");edges++;
replacement[25]=replacement[25] with { Header="wrong" };bool rejected=false;
try{(fixture with { Fields=Array.AsReadOnly(replacement) }).ReadSkillReferences();}catch(InvalidDataException){rejected=true;}if(!rejected)throw new Exception("header drift");edges++;
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checkedRows,slots,counts,changed,missing,edges,scope="pinned source cells and authenticated master joins; no imported bundle Load or gameplay execution"}));
