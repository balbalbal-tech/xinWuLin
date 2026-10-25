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
string[] headers=rows[0].Split('\t');int checkedRows=0,emptyRows=0;
for(int line=1;line<rows.Length;line++) {
 if(rows[line].Length==0)continue;
 string[] cells=rows[line].Split('\t');if(cells.Length!=54)throw new Exception("source width");
 string rowId="line:"+(line+1);
 var fields=cells.Select((raw,i)=>new SourceMonsterFieldConfiguration(rowId+":cell:"+i,i,headers[i],raw,
 raw.Length==0?SourceMonsterValueState.Empty:int.TryParse(raw,out _)?SourceMonsterValueState.Integer:SourceMonsterValueState.Opaque,
 int.TryParse(raw,out int n)?n:null)).ToArray();
 SourceMonsterReferenceConfiguration Ref(int i)=>new(fields[i].SourceKey,cells[i],null,cells[i].Length==0?SourceMonsterReferenceState.NotReferenced:SourceMonsterReferenceState.UnresolvedSourceReference,"unsupported");
 var behavior=new SourceMonsterBehaviorConfiguration("5988037fa7f800370581c30c23d3b12a37655a9c",rowId,Array.AsReadOnly(fields),fields[9],fields[23],fields[24],fields[38],Ref(37),Ref(46),Ref(52));
 var view=behavior.ParsedDropCount;int expected=cells[38].Length==0?0:int.Parse(cells[38],CultureInfo.InvariantCulture);
 if(!ReferenceEquals(view.Field,fields[38])||view.PackedCount!=expected||view.LowerBound!=expected||view.SignedUpperBound!=0||view.ConsumesCountDraw!=false||view.ParsingUnsupportedReason is not null||view.RuntimeEnabled||behavior.RuntimeEnabled)throw new Exception("source view mismatch");
 var preview=view.CalculateRepetition(uint.MaxValue);
 if(preview.Count!=expected||preview.State!=uint.MaxValue||preview.DrawConsumed)throw new Exception("source count preview mismatch");
 if(cells[38].Length==0)emptyRows++;checkedRows++;
}
if(checkedRows!=4952)throw new Exception("row count");
SourceMonsterFieldConfiguration Field(string raw,int column=38,string header="掉落物数量")=>new("exact-source:field",column,header,raw,SourceMonsterValueState.Opaque,null);
var ranged=SourceMonsterDropCountReader.ReadField(Field("1;3"));if(ranged.LowerBound!=1||ranged.SignedUpperBound!=3||ranged.ConsumesCountDraw!=true||ranged.CalculateRepetition(7)!=SourceMonsterDropRepetition.Calculate(196609,7))throw new Exception("range view");
var unsupported=SourceMonsterDropCountReader.ReadField(Field("１２"));
if(unsupported.ParseStatus!=SourceMonsterDropCountParseStatus.UnsupportedText||unsupported.PackedCount is not null||unsupported.LowerBound is not null||unsupported.SignedUpperBound is not null||unsupported.ConsumesCountDraw is not null||unsupported.ParsingUnsupportedReason is null||unsupported.Field.RawValue!="１２"||unsupported.RuntimeEnabled)throw new Exception("unsupported view");
bool rejected=false;try{unsupported.CalculateRepetition(0);}catch(InvalidOperationException){rejected=true;}if(!rejected)throw new Exception("unsupported preview");
foreach(var bad in new[]{Field("1",37),Field("1",38,"wrong")}) {rejected=false;try{SourceMonsterDropCountReader.ReadField(bad);}catch(InvalidDataException){rejected=true;}if(!rejected)throw new Exception("header accepted");}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checkedRows,emptyRows,edgeCases=5,hostAssemblyUsed=true,scope="source-view and arithmetic only; no imported-bundle Load, actor or gameplay execution"}));
