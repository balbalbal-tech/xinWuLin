extern alias LegacyHost;
global using INewConfiguredAll31CombatSession = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.INewConfiguredAll31CombatSession;
global using INewConfiguredQuestPersistence = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.INewConfiguredQuestPersistence;
global using INewConfiguredWorldPersistence = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.INewConfiguredWorldPersistence;
global using NewConfiguredWorldCatalog = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredWorldCatalog;
global using NewConfiguredPopulationCatalog = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredPopulationCatalog;
global using NewConfiguredQuest1201Save = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredQuest1201Save;
global using NewConfiguredOrdinaryReactionSource = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredOrdinaryReactionSource;
global using INewConfiguredInventoryReaderFactory = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.INewConfiguredInventoryReaderFactory;
global using NewConfiguredInventoryOwner = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredInventoryOwner;
global using NewConfiguredInventoryReadAdapter = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredInventoryReadAdapter;
global using NewConfiguredOrdinaryChasePolicy = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredOrdinaryChasePolicy;
global using NewConfiguredOrdinaryChaseRoute = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredOrdinaryChaseRoute;
global using NewConfiguredOrdinaryPlayerLifeSession = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredOrdinaryPlayerLifeSession;
global using NewConfiguredOrdinaryProximityAcquisition = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredOrdinaryProximityAcquisition;
global using NewConfiguredOrdinaryProximityPolicy = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredOrdinaryProximityPolicy;
global using NewConfiguredOrdinaryRetaliationPolicy = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredOrdinaryRetaliationPolicy;
global using NewConfiguredOrdinaryWarningGate = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredOrdinaryWarningGate;
global using NewDefaultGenericQuestStartup = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewDefaultGenericQuestStartup;
global using NewFieldMonsterSkillConfiguration = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewFieldMonsterSkillConfiguration;
global using NewFieldPlayerHealthConfiguration = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewFieldPlayerHealthConfiguration;
global using NewFieldProactiveConfiguration = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewFieldProactiveConfiguration;
global using NewFieldPrototypePolicySet = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewFieldPrototypePolicySet;
global using NewFieldPrototypeStartup = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewFieldPrototypeStartup;
global using NewFieldV3PolicySet = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewFieldV3PolicySet;
global using NewFieldV3Startup = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewFieldV3Startup;
global using NewGenericTalk1204SourceBinding = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewGenericTalk1204SourceBinding;
global using NewGenericTalk1204Startup = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewGenericTalk1204Startup;
global using NewGuide1206Binding = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewGuide1206Binding;
global using NewKillTaskBinding = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewKillTaskBinding;
global using NewMapScopedFieldPolicyBundle = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewMapScopedFieldPolicyBundle;
global using NewMapScopedFieldStartup = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewMapScopedFieldStartup;
global using NewOrdinaryRetaliationPermit = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewOrdinaryRetaliationPermit;
global using NewTalkFamilyBinding = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewTalkFamilyBinding;
global using NewTalkFamilyStartup = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewTalkFamilyStartup;
global using NewTalkKillStartup = LegacyHost::Jianxia2.BusinessHost.ConfiguredWorld.NewTalkKillStartup;

using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
static class LegacyDonorIdentity
{
 internal static void Verify(string root)
 {
  var pins=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(Path.Combine(root,"input-pins.json")))!;
  var map=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(Path.Combine(root,"legacy-type-sources.json")))!;
  var assembly=typeof(NewConfiguredWorldCatalog).Assembly;string path=Path.GetFullPath("/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0/Jianxia2.BusinessHost.dll");
  void Check(bool yes,string label){if(!yes)throw new InvalidDataException("legacy donor "+label);Console.WriteLine("PASS legacy donor "+label);}
  string Hash(byte[] data)=>Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();
  Check(Path.GetFullPath(assembly.Location)==path,"exact aliased loaded old Host path");
  string pdb=Path.ChangeExtension(path,".pdb");Check(Hash(File.ReadAllBytes(path))==pins[path]&&Hash(File.ReadAllBytes(pdb))==pins[pdb],"pinned PE/PDB");
  using var pe=new PEReader(File.OpenRead(path));var md=pe.GetMetadataReader();var mvid=md.GetGuid(md.GetModuleDefinition().Mvid);
  Check(mvid==Guid.Parse("6b223c97-8f34-4d14-86db-ae03b591b086")&&mvid==assembly.ManifestModule.ModuleVersionId,"old MVID identity");
  using var stream=File.OpenRead(pdb);using var provider=MetadataReaderProvider.FromPortablePdbStream(stream);var reader=provider.GetMetadataReader();var id=reader.DebugMetadataHeader!.Id;
  var entry=pe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(entry);
  Check(cv.Guid==new Guid(id.AsSpan(0,16))&&cv.Age==1&&entry.Stamp==System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(id.AsSpan(16,4)),"CodeView GUID age stamp");
  var sum=pe.ReadPdbChecksumDebugDirectoryData(pe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.PdbChecksum));var bytes=File.ReadAllBytes(pdb);bytes.AsSpan(reader.DebugMetadataHeader.IdStartOffset,20).Clear();Check(sum.AlgorithmName=="SHA256"&&sum.Checksum.SequenceEqual(SHA256.HashData(bytes)),"normalized PDB checksum");
  var docs=reader.Documents.Select(x=>reader.GetDocument(x)).ToDictionary(x=>Path.GetFullPath(reader.GetString(x.Name)),x=>Convert.ToHexString(reader.GetBlobBytes(x.Hash)).ToLowerInvariant(),StringComparer.Ordinal);
  Check(docs.Count==820,"exact OLD 820 documents, not current Host");
  foreach(var pair in docs)Check(pair.Key.StartsWith("/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/",StringComparison.Ordinal)&&File.Exists(pair.Key)&&Hash(File.ReadAllBytes(pair.Key))==pair.Value,"frozen source "+Path.GetFileName(pair.Key));
  Check(map.Count==35&&map.Values.Distinct().Count()==32,"35 aliases /32 source documents");
  foreach(var pair in map)Check(assembly.GetType("Jianxia2.BusinessHost.ConfiguredWorld."+pair.Key,false) is not null&&docs.TryGetValue(pair.Value,out var h)&&h==pins[pair.Value],"exact legacy type/source "+pair.Key);
  Check(assembly.GetCustomAttributesData().Any(a=>a.AttributeType.FullName=="System.Runtime.CompilerServices.InternalsVisibleToAttribute"&&(a.ConstructorArguments[0].Value as string)=="Jianxia2.BusinessHost.Tests"),"existing friend only");
 }
}
