using Godot;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using Jianxia2.Client.World;
public partial class Probe:Node
{
 public override void _Ready(){try{System.Runtime.Loader.AssemblyLoadContext.GetLoadContext(typeof(Probe).Assembly)!.Resolving+=(_,name)=>{string path=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Release/"+name.Name+".dll");return File.Exists(path)?System.Runtime.Loader.AssemblyLoadContext.GetLoadContext(typeof(Probe).Assembly)!.LoadFromAssemblyPath(path):null;};Run();GetTree().Quit();}catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
 void Run(){var a=typeof(ActorView).Assembly; if(a!=typeof(Probe).Assembly||a.GetReferencedAssemblies().Any(x=>x.Name=="Jianxia2.Client"))throw new Exception("actor_type_identity");
 string binary=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Release/ActorViewThinBaseline.dll");using var pe=new PEReader(File.OpenRead(binary));var md=pe.GetMetadataReader();if(md.GetGuid(md.GetModuleDefinition().Mvid)!=a.ManifestModule.ModuleVersionId)throw new Exception("loaded_pe_mvid");if(md.TypeDefinitions.Count(h=>md.GetString(md.GetTypeDefinition(h).Name)=="ActorView")!=1)throw new Exception("actor_definition");
 using var provider=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(Path.ChangeExtension(binary,".pdb")));var pdb=provider.GetMetadataReader();int actorDocs=0;
 foreach(var h in pdb.Documents){var d=pdb.GetDocument(h);string path=pdb.GetString(d.Name);if(!Path.GetFileName(path).StartsWith("ActorView")||!path.Contains("/client/",StringComparison.Ordinal))continue;if(!SHA256.HashData(File.ReadAllBytes(path)).SequenceEqual(pdb.GetBlobBytes(d.Hash)))throw new Exception("source_pdb_identity:"+path);actorDocs++;}if(actorDocs!=47)throw new Exception("partial_count:"+actorDocs);
 if(System.Environment.GetEnvironmentVariable("NPC_PICK_PROBE")=="1"){NpcPickProbe.Run(this);return;}
 using var loader=new SourceModelLoader(4,16*1024*1024,"/workspace/scratch/82170c2f696a/npc-skill-slot-audit-publication-20261108/client/assets/characters");var actor=new ActorView{ProcessMode=ProcessModeEnum.Disabled};AddChild(actor);actor.Initialize(100013186,"baseline","res://assets/characters/monster_10001.gltf",Colors.White,true,loader);
 var player=(AnimationPlayer)typeof(ActorView).GetField("_anim",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(actor)!;if(!actor.NativePresentation||actor.SourceMeshCount<1||player is null||!actor.IsAncestorOf(player))throw new Exception("real_model");
 foreach(string role in new[]{"idle","run","attack","hurt","death"}){string clip=player.GetAnimationList().Single(n=>n==role||n.EndsWith("/"+role,StringComparison.Ordinal));var animation=player.GetAnimation(clip);if(animation.Length<=0||animation.GetTrackCount()<1)throw new Exception("source_role");player.Play(clip);player.Advance(0);if(!player.IsPlaying())throw new Exception("play");GD.Print("ROLE "+role+" tracks="+animation.GetTrackCount());}
 GD.Print("PASS actual ActorView 47 PDB documents, one local PE type, zero old Client reference, native model and five AnimationPlayer roles; NOT Main/TCP/V4 intent acceptance");actor.QueueFree();WindupProbe.Run(this);}
}
