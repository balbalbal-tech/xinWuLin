using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
if(args.Length!=1)throw new ArgumentException("Supply the existing SHA-pinned shaolin-navigation.json.gz path");
var path=args[0];
if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant()!=ShaolinTravelProfile.NavigationBinarySha256)throw new Exception("nav hash");
var nav=ShaolinTravelProfile.Load(path);var target=XuanmingPresence.Visible.Position;
var observations=new List<object>();int accepted=0,blockedSegment=0,outside=0;
if(!ShaolinTravelProfile.TryQuantize(target.X,target.Z,out var exact))throw new Exception("target quantize");
observations.Add(new{kind="exactNpc",contact=nav.CanContactXuanming(exact),inside=nav.Contains(exact),projected=ShaolinTravelProfile.Project(exact)});
foreach(double radius in new[]{0.25,0.5,0.75,0.99})for(int i=0;i<32;i++)
{
 double theta=2*Math.PI*i/32;double x=target.X+radius*Math.Cos(theta),z=target.Z+radius*Math.Sin(theta);
 if(!ShaolinTravelProfile.TryQuantize(x,z,out var p))throw new Exception("sample quantize");
 bool inside=nav.Contains(p),contact=nav.CanContactXuanming(p);var point=ShaolinTravelProfile.Project(p);
 if(contact){accepted++;if(accepted==1)observations.Add(new{kind="nearAccepted",x=point.X,z=point.Z,contact});}
 if(!inside)outside++;
 else if(!contact&&AdventureNavigation.Distance(point,target)<=ShaolinTravelProfile.ContactRadius)
 {blockedSegment++;if(blockedSegment==1)observations.Add(new{kind="insideRadiusSegmentRejected",x=point.X,z=point.Z,inside,contact});}
}
if(nav.CanContactXuanming(exact with{Map=100}))throw new Exception("wrong map admitted");
if(ShaolinTravelProfile.TryQuantize(double.NaN,target.Z,out _)||ShaolinTravelProfile.TryQuantize(target.X,double.PositiveInfinity,out _))throw new Exception("nonfinite admitted");
if(!ShaolinTravelProfile.TryQuantize(target.X+2,target.Z,out var far)||nav.CanContactXuanming(far))throw new Exception("far admitted");
Console.WriteLine(JsonSerializer.Serialize(new{navSha256=ShaolinTravelProfile.NavigationBinarySha256,observations,accepted,blockedSegment,outside,wrongMapRejected=true,nonfiniteQuantizationRejected=true,overDistanceRejected=true,scope="real source CPU geometry, not world/Store/native entry"}));
if(accepted==0)throw new Exception("no reachable contact witness within sampled NPC neighborhood");
