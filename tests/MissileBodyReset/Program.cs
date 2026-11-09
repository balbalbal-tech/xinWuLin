using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;
void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
for(int pattern=0;pattern<256;pattern++)
{
 byte[] buffer=Enumerable.Range(0,0x120).Select(i=>unchecked((byte)(i+pattern))).ToArray();
 byte[] before=(byte[])buffer.Clone();
 MissileBodyReset.Apply(buffer);
 for(int i=0;i<buffer.Length;i++)
 {
  bool sentinel=i>=0x2c&&i<0x30||i>=0x90&&i<0x94||i>=0x5c&&i<0x60;
  byte expected=sentinel?(byte)255:i>=8&&i<0xf8?(byte)0:before[i];
  Check(buffer[i]==expected);
 }
 byte[] once=(byte[])buffer.Clone();MissileBodyReset.Apply(buffer);Check(buffer.SequenceEqual(once));
}
foreach(int length in new[]{0,7,8,0xf8,0x11f,0x121,1024})
{
 byte[] b=Enumerable.Repeat((byte)0xa5,length).ToArray();
 try{MissileBodyReset.Apply(b);throw new Exception("wrong size admitted");}catch(ArgumentException){checks++;}
 Check(b.All(x=>x==0xa5));
}
// A slice must not overwrite surrounding owner storage.
byte[] owner=Enumerable.Repeat((byte)0xcc,0x140).ToArray();MissileBodyReset.Apply(owner.AsSpan(16,0x120));
Check(owner.Take(16).All(x=>x==0xcc)&&owner.Skip(16+0x120).All(x=>x==0xcc));
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,scope="actual managed-buffer mutation only, not destructor or pool release"}));
