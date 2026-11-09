using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
using var data=JsonDocument.Parse(File.ReadAllText(args[0]));var rows=data.RootElement.GetProperty("rows");
var owner=new NpcDefendTemplateLookup(Array.Empty<KeyValuePair<uint,byte>>(),0);var expected=new Dictionary<uint,byte>();int duplicates=0,conflicts=0;
foreach(var row in rows.EnumerateArray()){
 byte[] name=Convert.FromHexString(row.GetProperty("nameHex").GetString()!);uint key=row.GetProperty("expectedKey").GetUInt32();byte field=unchecked((byte)row.GetProperty("column3").GetInt32());
 bool fresh=!expected.ContainsKey(key);if(fresh)expected.Add(key,field);else{duplicates++;if(expected[key]!=field)conflicts++;}
 Check(owner.InsertReachedParsedTemplate(name,field)==fresh);Check(owner.ReadDefendField(key)==expected[key]);Check(owner.Count==expected.Count);
}
foreach(var entry in expected){
 int[] attrs=new int[0x2c4/4];attrs[0x9b]=123;var npc=new NonPlayerDefenseRefresh(attrs);
 npc.WriteReachedDefendSeries(6,1,owner.ReadDefendField(entry.Key));npc.RefreshReachedNonPlayer(new(4,20,10,0));Check(npc.ReadAttribute(0x9b)==unchecked((sbyte)entry.Value));
}
Check(owner.Count==3504&&duplicates==24&&conflicts==2);
var fold=new NpcDefendTemplateLookup(Array.Empty<KeyValuePair<uint,byte>>(),255);Check(fold.InsertReachedParsedTemplate("ABC"u8,6));Check(!fold.InsertReachedParsedTemplate("abc"u8,1));Check(fold.ReadDefendField(NpcDefendTemplateLookup.NameKey("AbC"u8))==6);
bool rejected=false;try{owner.InsertReachedParsedTemplate([],1);}catch(ArgumentException){rejected=true;}Check(rejected&&owner.Count==3504);
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,numericRows=rows.GetArrayLength(),uniqueKeys=owner.Count,duplicates,conflicts,sourceRowsReal=true,completeManagerLoaded=false,hostIntegrated=false}));
