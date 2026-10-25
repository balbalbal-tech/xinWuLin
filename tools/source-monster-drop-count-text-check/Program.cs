using Jianxia2.BusinessHost;
using System.Text.Json;
int cases=0;
void Check(string text,bool ok,int expected=0) {var actual=SourceMonsterDropCountText.TryParse(text,out int packed);if(actual!=ok||(ok&&packed!=expected))throw new Exception("text parity: "+text);cases++;}
foreach(string text in new[]{"","0","1","2","3","4","5","6","7","10","16","20","25","30","50"})Check(text,true,text.Length==0?0:int.Parse(text));
Check("1;2",true,131073);Check("\"1;2\"",true,131073);Check(";2",true);Check("\";2",true);
Check("1;",true,1);Check("1;\"",true,1);Check("1;2;3",true,131073);Check("-1;2",true,131071);
Check("65536;1",true,131072);Check("1;-1",true,-65535);Check("9999999;9999999",true,unchecked((9999999<<16)+9999999));
Check("12345678",true);Check("1;12345678",true);Check("1;1234567\"",true);Check("\"1\"",true);
Check("  +2x",true,2);Check("1;  -2x",true,-131071);Check("abc",true);Check("-2147483648;1",true,unchecked(int.MinValue+65536));
Check("2147483648;1",false);Check("-2147483649;1",false);Check(new string('1',64),false);Check("1\0;2",false);Check("１２",false);
int sourceRows=0;
if(args.Length>0) {
 byte[] source=File.ReadAllBytes(args[0]);
 if(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(source)).ToLowerInvariant()!="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47")throw new Exception("source pin");
 System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
 foreach(string row in System.Text.Encoding.GetEncoding(936).GetString(source).Split('\n').Skip(1)) {
  if(row.Length==0)continue;
  string[] cells=row.TrimEnd('\r').Split('\t');
  if(cells.Length!=54)throw new Exception("source columns");
  string text=cells[38];
  if(text.Any(c=>c<'0'||c>'9'))throw new Exception("source not bounded decimal");
  Check(text,true,text.Length==0?0:int.Parse(text,System.Globalization.CultureInfo.InvariantCulture));sourceRows++;
 }
 if(sourceRows!=4952)throw new Exception("source row count");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",cases,sourceRows,scope="bounded text/arithmetic only; no native or gameplay execution"}));
