using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
if(args.Length is<1 or>2)throw new ArgumentException("synthetic save directory [expected error fragment]");
string path=Path.Combine(args[0],"business-world.json");var before=SHA256.HashData(File.ReadAllBytes(path));
try{using var store=new BusinessStore(args[0],tumoDemoEnabled:true,bladeRootEnduranceEnabled:true);throw new Exception("old Host accepted v2 state");}
catch(Exception e) when(e is InvalidDataException or JsonException){if(args.Length==2&&!e.Message.Contains(args[1],StringComparison.Ordinal))throw;Console.WriteLine("Old Host rejected: "+e.GetType().Name+":"+e.Message);}
if(!before.SequenceEqual(SHA256.HashData(File.ReadAllBytes(path))))throw new Exception("old Host rewrote rejected save");
Console.WriteLine("PASS actual previous Host rejects v2 save without writing save");
