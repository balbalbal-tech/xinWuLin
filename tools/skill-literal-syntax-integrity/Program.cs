using System.Text;
string head = "Include(\"\\\\script\\\\skill\\\\skillfunctions.lua\")\nSKILL=";
byte[] Source(string t) => Encoding.ASCII.GetBytes(head + t);
void Reject(string t) { try { SourceLiteralSyntax.Read(Source(t)); } catch (NotSupportedException) { return; } throw new Exception("accepted bad syntax " + t); }
var tokens = SourceLiteralSyntax.Read(Source("{A={-0001000001,0001000000,1000001,99999999999999999999999999999999999999,-0,{1,100000000,Line}},B=\"keep\\\\exact\"}")).IntegerTokens;
if (tokens.Count != 7 || tokens[0].Lexeme != "-0001000001" || !tokens[0].Status.Contains("opaque") || tokens[1].Status.Contains("opaque") || tokens[4].Lexeme != "-0") throw new Exception("token fidelity");
byte[] multibyte = new byte[] { 45,45,0xd6,0xd0,0xce,0xc4,10 }.Concat(Source("{A={1,104857625}}" )).ToArray();
var result = SourceLiteralSyntax.Read(multibyte); foreach(var t in result.IntegerTokens) if(Encoding.ASCII.GetString(multibyte,t.ByteOffset,t.ByteLength)!=t.Lexeme) throw new Exception("byte spans");
string[] bad = ["{A=1} print(1)","{A=1.5}","{A=1e7}","{A=0x10}","{A=1+2}","{A=function()end}","{A=os.execute(\"x\")}","{A=Conic}","{A=1,A=2}","{A=-}","{A=+1}","{A=--[[long]]\n1}","{A={1,,2}}","{A=\"\\n\"}","{A="+new string('9',129)+"}",new string('{',15)+"1"+new string('}',15),"{A={"+string.Join(',',Enumerable.Repeat("1",65))+"}}"];
foreach(string b in bad) Reject(b);
Console.WriteLine($"OPAQUE_SYNTAX_FIXTURES_PASS: {bad.Length} rejected cases; lexical extremes, leading zeros and GB18030 comment byte offsets verified; no numeric evaluation");
