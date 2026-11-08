using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
using var json=JsonDocument.Parse(File.ReadAllText(args[0]));int rows=0;
foreach(var row in json.RootElement.GetProperty("rows").EnumerateArray()){
 byte[] name=Convert.FromHexString(row.GetProperty("nameHex").GetString()!);uint key=NpcDefendTemplateLookup.NameKey(name);Check(key==row.GetProperty("expectedKey").GetUInt32());
 byte field=NonPlayerDefenseRefresh.DefendSeriesByteFromReachedColumn3(row.GetProperty("column3").GetInt32());
 var table=new NpcDefendTemplateLookup(new[]{KeyValuePair.Create(key,field)},255);Check(table.ReadDefendField(key)==field);Check(table.ReadDefendField(key^1)==255);
 int[] attrs=new int[0x2c4/4];attrs[0x9b]=unchecked((sbyte)table.ReadDefendField(key));var owner=new NonPlayerDefenseRefresh(attrs);owner.WriteReachedDefendSeries(6,0,table.ReadDefendField(key));owner.RefreshReachedNonPlayer(new(4,100,20,0));Check(owner.ReadAttribute(0x9b)==6);rows++;
}
Check(NpcDefendTemplateLookup.NameKey([])==0);Check(NpcDefendTemplateLookup.NameKey(new byte[]{0,65})==0);
Check(NpcDefendTemplateLookup.NameKey("ABC"u8)==NpcDefendTemplateLookup.NameKey("abc"u8));
Check(NpcDefendTemplateLookup.NameKey(new byte[]{0x81,65})==NpcDefendTemplateLookup.NameKey(new byte[]{0x81,97}));
Check(NpcDefendTemplateLookup.NameKey(new byte[]{65,0,90})==NpcDefendTemplateLookup.NameKey("a"u8));
bool blocked=false;try{NpcDefendTemplateLookup.NameKey(new byte[64].Select(_=>(byte)65).ToArray());}catch(ArgumentException){blocked=true;}Check(blocked);
blocked=false;try{_ =new NpcDefendTemplateLookup(new[]{KeyValuePair.Create(1U,(byte)1),KeyValuePair.Create(1U,(byte)2)},0);}catch(ArgumentException){blocked=true;}Check(blocked);
Console.WriteLine(JsonSerializer.Serialize(new{checks,rows,passed=true,realSourceNames=true,oneRowObservedLookup=true,fullManagerLoaded=false,hostIntegrated=false}));
