using Jianxia2.SourceComponents;
using System.Text.Json;
using System.Security.Cryptography;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
var edge=new NpcTemplateRawTable("a\t\tb\r\nx\ny\t"u8,false);Check(edge.RowCount==3&&edge.ColumnCount==3);Check(edge.TryReadCell(0,1,out var blank)&&blank.Length==0);Check(edge.TryReadCell(1,2,out blank)&&blank.Length==0);Check(edge.TryReadCell(2,1,out blank)&&blank.Length==0);Check(!edge.TryReadCell(3,0,out _));
Check(new NpcTemplateRawTable("\t"u8,false).ColumnCount==1);Check(new NpcTemplateRawTable("\n"u8,false).RowCount==1);Check(new NpcTemplateRawTable([] ,false).ColumnCount==0);
bool rejected=false;try{new NpcTemplateRawTable("a"u8,true);}catch(NotSupportedException){rejected=true;}Check(rejected);
byte[] bytes=File.ReadAllBytes(args[0]);Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()=="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47");
var table=new NpcTemplateRawTable(bytes,false);bytes.AsSpan().Clear(); // owner retains actual bytes
var map=table.LoadDefenseProjection();Check(map.Count==4672);
using var expected=JsonDocument.Parse(File.ReadAllText(args[1]));var first=new Dictionary<uint,int>();
foreach(var row in expected.RootElement.GetProperty("rows").EnumerateArray()){
 int index=row.GetProperty("sourceRow").GetInt32()-1;
 Check(table.TryReadCell(index,0,out var name)&&Convert.ToHexString(name.Span).ToLowerInvariant()==row.GetProperty("nameHex").GetString());
 Check(table.TryReadCell(index,2,out var cell)&&Convert.ToHexString(cell.Span).ToLowerInvariant()==row.GetProperty("cellHex").GetString());
 uint key=row.GetProperty("expectedKey").GetUInt32();first.TryAdd(key,row.GetProperty("expectedValue").GetInt32());Check(map.ReadDefendField(key)==unchecked((byte)first[key]));
}
foreach(var item in first){var npc=new NonPlayerDefenseRefresh(new int[0x2c4/4]);npc.WriteReachedDefendSeries(6,1,map.ReadDefendField(item.Key));npc.RefreshReachedNonPlayer(new(4,20,10,0));Check(npc.ReadAttribute(0x9b)==unchecked((sbyte)item.Value));}
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,table.RowCount,table.ColumnCount,keys=map.Count,conversionRequiredObserved=false,conversionSelectionNotProven=true,hostIntegrated=false}));
