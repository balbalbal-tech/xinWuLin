using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
Check(NpcDefendTemplateLookup.ReadReachedIntegerCell(true,[],7)==7);
Check(NpcDefendTemplateLookup.ReadReachedIntegerCell(false,"12"u8,7)==7);
Check(NpcDefendTemplateLookup.ReadReachedIntegerCell(true," "u8,7)==0);
Check(NpcDefendTemplateLookup.ReadReachedIntegerCell(true," -12tail"u8,7)==-12);
Check(NpcDefendTemplateLookup.ReadReachedIntegerCell(true,"+"u8,7)==0);
Check(NpcDefendTemplateLookup.ReadReachedIntegerCell(true,"-2147483648"u8,7)==int.MinValue);
Check(NpcDefendTemplateLookup.ReadReachedIntegerCell(true,"                               9"u8,7)==0);
bool overflow=false;try{NpcDefendTemplateLookup.ReadReachedIntegerCell(true,"2147483648"u8,0);}catch(ArgumentOutOfRangeException){overflow=true;}Check(overflow);
using var data=JsonDocument.Parse(File.ReadAllText(args[0]));var rows=data.RootElement.GetProperty("rows");
var owner=new NpcDefendTemplateLookup([],0);var expected=new Dictionary<uint,byte>();int blanks=0,duplicates=0,conflicts=0;
foreach(var row in rows.EnumerateArray()){
 byte[] name=Convert.FromHexString(row.GetProperty("nameHex").GetString()!);byte[] cell=Convert.FromHexString(row.GetProperty("cellHex").GetString()!);
 uint key=row.GetProperty("expectedKey").GetUInt32();int value=row.GetProperty("expectedValue").GetInt32();byte field=unchecked((byte)value);
 if(cell.All(b=>b==32))blanks++;
 Check(NpcDefendTemplateLookup.ReadReachedIntegerCell(true,cell,0)==value);
 bool fresh=!expected.ContainsKey(key);if(fresh)expected.Add(key,field);else{duplicates++;if(expected[key]!=field)conflicts++;}
 Check(owner.InsertReachedTemplateCell(name,true,cell)==fresh);Check(owner.ReadDefendField(key)==expected[key]);
}
foreach(var entry in expected){int[] attrs=new int[0x2c4/4];attrs[0x9b]=123;var npc=new NonPlayerDefenseRefresh(attrs);npc.WriteReachedDefendSeries(6,1,owner.ReadDefendField(entry.Key));npc.RefreshReachedNonPlayer(new(4,20,10,0));Check(npc.ReadAttribute(0x9b)==unchecked((sbyte)entry.Value));}
Check(rows.GetArrayLength()==4945&&blanks==1417&&owner.Count==expected.Count);
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,rows=rows.GetArrayLength(),blanks,uniqueKeys=owner.Count,duplicates,conflicts,sourceRowsReal=true,completeNpcManager=false,hostIntegrated=false}));
