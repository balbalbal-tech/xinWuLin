using System.Reflection;
using Jianxia2.Client.Networking.OrdinaryObjects;
var type=typeof(New_OrdinaryRenderProjection).Assembly.GetType("Jianxia2.Client.Business.MobileBootstrapAssets",true)!;
var method=type.GetMethod("VerifyOrdinaryCreature",BindingFlags.Static|BindingFlags.NonPublic)!;
var entries=args.Length>1?new[]{OrdinaryNpcPresentations.Require(Enum.Parse<OrdinaryAssetContract>(args[1]))}:OrdinaryNpcPresentations.Entries;
int count=0;
foreach(var e in entries){var result=method.Invoke(null,new object[]{args[0],e.Asset,CancellationToken.None});if(result is not System.Collections.IEnumerable rows)throw new Exception("closure");int n=0;foreach(var _ in rows)n++;if(n!=(e.RightProp is null?1:2))throw new Exception("closure count");count++;}
Console.WriteLine($"PASS actual resource closure for {count} configured NPC assets");
