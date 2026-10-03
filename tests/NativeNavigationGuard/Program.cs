using System.IO.Compression;
using Jianxia2.Shared;
using Jianxia2.Server;
const string triangle="\"navigation\":{\"kind\":\"test-triangle-fixture\",\"vertices\":[0,0,1,0,0,1],\"indices\":[0,1,2]}";
string temp=Path.Combine(Path.GetTempPath(),"source-nav-guard-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);int checks=0;
void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
void Throws(Action action,string name){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception(name);}
string Map(string name,bool production)
{string dir=Path.Combine(temp,name);Directory.CreateDirectory(dir);string file=Path.Combine(dir,"map.json");File.WriteAllText(file,"{"+(production?"\"sourceCommit\":\"10997606fbcb870f23762487239e6a5fa9f7db72\",":"")+triangle+"}");return file;}
byte[] Zip(byte[] bytes){using var output=new MemoryStream();using(var zip=new GZipStream(output,CompressionLevel.Fastest,true))zip.Write(bytes);return output.ToArray();}
try
{
    Check(NavigationSurface.Load(Map("explicit-fixture",false)).Contains(.2f,.2f),"explicit triangle test fixture remains usable");
    Throws(()=>NavigationSurface.Load(Map("source-missing",true)),"source map without native sidecar must fail closed");
    string bad=Map("source-corrupt",true);File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(bad)!,"navigation.json.gz"),[1,2,3,4,5]);Throws(()=>NavigationSurface.Load(bad),"corrupt native does not fall back");
    string wrong=Map("wrong-kind",true);File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(wrong)!,"navigation.json.gz"),Zip(System.Text.Encoding.UTF8.GetBytes("{"+triangle+"}")));Throws(()=>NavigationSurface.Load(wrong),"legacy triangles cannot masquerade as native sidecar");
    string actual=Map("valid-source",true);File.Copy(args[0],Path.Combine(Path.GetDirectoryName(actual)!,"navigation.json.gz"));Check(NavigationSurface.Load(actual).Contains(0,12),"real compressed native authority still loads");
    Throws(()=>NavigationMesh.DecodePayload(Zip(new byte[65*1024*1024]),true),"compressed input expansion limit enforced");
    Console.WriteLine($"PASS {checks} native authority/fixture/corruption/expansion guards");
}
finally{Directory.Delete(temp,true);}
