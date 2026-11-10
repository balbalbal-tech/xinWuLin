using NameOwnerProof;
using Jianxia2.Shared.ConfiguredWorld;
using System.Reflection.Metadata;
public static class Program
{
 static int checks;static void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;}
 public static void Main()
 {
  using var m=System.Text.Json.JsonDocument.Parse(File.ReadAllText(Environment.GetEnvironmentVariable("NAME_OWNER_MANIFEST")!));var asm=typeof(Owner).Assembly;
  using var pe=new System.Reflection.PortableExecutable.PEReader(File.OpenRead(asm.Location));var md=pe.GetMetadataReader();Check(asm.ManifestModule.ModuleVersionId==md.GetGuid(md.GetModuleDefinition().Mvid),"loaded owner source PE");
  using var pp=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(Path.ChangeExtension(asm.Location,".pdb")));var pdb=pp.GetMetadataReader();var entry=pe.ReadDebugDirectory().Single(e=>e.Type==System.Reflection.PortableExecutable.DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(entry);var id=pdb.DebugMetadataHeader!.Id;
  Check(cv.Guid==new Guid(id.AsSpan(0,16))&&entry.Stamp==System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(id.AsSpan(16,4))&&cv.Age==1,"complete PDB identity");
  foreach(var source in m.RootElement.GetProperty("sources").EnumerateObject()){var d=pdb.Documents.Select(h=>pdb.GetDocument(h)).Single(d=>pdb.GetString(d.Name)==source.Name);Check(Convert.ToHexString(pdb.GetBlobBytes(d.Hash)).ToLowerInvariant()==source.Value.GetString(),"actual document "+source.Name);}
  var shared=typeof(NewCharacterDirectoryRow).Assembly;Check(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(shared.Location))).ToLowerInvariant()==m.RootElement.GetProperty("references").EnumerateObject().Single().Value.GetString(),"actual loaded Shared name-row type");
  var cases=new HashSet<uint>{0,(1u<<15)-1};for(int i=0;i<15;i++){cases.Add(1u<<i);for(int j=i+1;j<15;j++)cases.Add((1u<<i)|(1u<<j));}
  foreach(var mask in cases){var o=new Owner(mask);var result=o.Display("current-character");Check(result==(mask==0?"准入角色":null),"only complete same-owner admission may name mask="+mask);Check(o.Actions==0,"read-only property must not send or mutate mask="+mask);}
  var owner=new Owner(0);Check(owner.Display("foreign-character")==null,"authenticated task character mismatch suppresses name");Check(owner.Display("")==null,"missing authenticated task character suppresses name");
  owner.ChangeAdmittedName("PlayerName[b]甲");Check(owner.Display("current-character")=="PlayerName[b]甲","owner provider returns exact display data, rendering owns escaping");
  owner.ForeignTransport();Check(owner.Display("current-character")==null,"name immediately retires on transport replacement");
  owner=new Owner(0);owner.AdvanceReceiveGeneration();Check(owner.Display("current-character")==null,"name immediately retires on receive generation replacement");
  owner=new Owner(0);owner.ChangeLifeCharacter();Check(owner.Display("current-character")==null,"name immediately retires when life owner differs");
  Console.WriteLine($"PASS TOTAL {checks}; {cases.Count} exact production-property cases plus owner transitions; peripheral connection/lobby spies, not full Main/network");
 }
}
namespace NameOwnerProof
{
 public partial class Owner
 {
  bool gracefulExitStarted,exiting;Options? options;object? lobbyLease;Connection connection,lobbyTransport;int generation=7,lobbyGeneration=7,lobbyReceiveGeneration=3;Wire? lobbyWire;NewCharacterDirectoryRow? lobbyAdmittedCharacter;string ordinaryLifeCharacter="current-character";public int Actions;
  sealed class Options{public bool OrdinaryLobbyEnabled=true;}
  sealed class Connection{public bool Connected=true;public int ReceiveGeneration=3;public bool IsReceiveGeneration(int value)=>value==ReceiveGeneration;}
  sealed class Wire{public bool EnteredWorld=true;}
  public Owner(uint mask)
  {
   bool Flag(int bit)=>(mask&(1u<<bit))!=0;connection=new();lobbyTransport=connection;options=new();lobbyLease=new();lobbyWire=new();lobbyAdmittedCharacter=new("slot","current-character","准入角色",1,"NEW-ordinary-named-character-v1");
   gracefulExitStarted=Flag(0);if(Flag(1))options=null;else options.OrdinaryLobbyEnabled=!Flag(2);if(Flag(3))lobbyLease=null;if(Flag(4))lobbyTransport=new();if(Flag(5))lobbyGeneration=100;connection.Connected=!Flag(6);if(Flag(7))connection.ReceiveGeneration++;exiting=Flag(8);if(Flag(9))lobbyWire=null;else lobbyWire.EnteredWorld=!Flag(10);if(Flag(11))lobbyAdmittedCharacter=null;if(Flag(12))ordinaryLifeCharacter="foreign-life";if(Flag(13)&&lobbyAdmittedCharacter is{} row)lobbyAdmittedCharacter=row with{CharacterId="foreign-admitted"};if(Flag(14))generation++;
  }
  public void ChangeAdmittedName(string name)=>lobbyAdmittedCharacter=lobbyAdmittedCharacter! with{Name=name};
  public void ForeignTransport()=>connection=new();public void AdvanceReceiveGeneration()=>connection.ReceiveGeneration++;public void ChangeLifeCharacter()=>ordinaryLifeCharacter="retired-life";
 }
}
