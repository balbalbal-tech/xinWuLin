using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
public partial class MobileNpcApproachCheck : Node
{
    public override void _Ready()
    {
        int checks=0; void Check(bool ok,string label){if(!ok)throw new InvalidOperationException(label);checks++;}
        try
        {
            var endpoint=typeof(BusinessMain).GetMethod("MobileNpcApproachEndpoint",BindingFlags.NonPublic|BindingFlags.Static)!;
            Vector3f End(Vector3f a,Vector3f b)=>(Vector3f)endpoint.Invoke(null,new object[]{a,b})!;
            var hero=new Vector3f(5,0,5);
            Check(End(hero,hero)==hero,"zero direction remains stable");
            Check(End(hero,new(5.5f,0,5))==hero,"inside original1m stays put");
            Check(End(hero,new(6,0,5))==hero,"exact original1m stays put");
            var target=End(hero,new(10,0,5));Check(target==new Vector3f(9,0,5),"far target endpoint uses original1m stop");
            var diagonal=End(hero,new(8,0,9));Check(Math.Abs(diagonal.X-7.4f)<.00001&&Math.Abs(diagonal.Z-8.2f)<.00001,"diagonal original1m radial endpoint");
            // Synthetic bounded native-format convex nav fixture; no map/scene import.
            using var doc=JsonDocument.Parse("""{"kind":"unity-native-navmesh-v16","vertices":[0,0,20,0,20,20,0,20],"polygons":[{"vertices":[0,1,2,3]}],"portals":[]}""");
            var nav=Jianxia2.Shared.NavigationMesh.FromJson(doc.RootElement);
            MobileRepeatedPathState New(){var p=new MobileRepeatedPathState(ObjGuid.Create(1,11),hero,new(1,0,0));p.SetNavigation(nav);p.Install(new(1,2,4));p.DrainActions();p.AcknowledgmentQueued();return p;}
            var path=New();var op=path.TryWalk(target)!;Check(path.ReachedOperation is null&&ReferenceEquals(path.ActiveOperation,op),"start owns operation without arrival proof");
            Check(path.DrainActions().Where(x=>x.Packet is not null).Select(x=>x.Packet!.Opcode).SequenceEqual(new ushort[]{47}),"actual start queues47 only");
            path.Advance(op,.125);Check(path.ReachedOperation is null&&path.Motion.Moving,"partial progress never reports arrival");
            for(int i=0;i<7;i++)path.Advance(op,.125);
            Check(path.Motion.Position==target&&!path.Motion.Moving&&ReferenceEquals(path.ReachedOperation,op),"natural exact endpoint stamps own reached operation");
            Check(path.DrainActions().Where(x=>x.Packet is not null).Select(x=>x.Packet!.Opcode).SequenceEqual(new ushort[]{49}),"natural arrival queues actual49");
            path.Advance(op,1);Check(path.DrainActions().Count==0,"obsolete callback cannot duplicate49");
            var next=path.TryWalk(new(12,0,5))!;Check(path.ReachedOperation is null,"new command invalidates old reached proof");path.DrainActions();
            Check(path.RequestStop()&&path.ReachedOperation is null&&!path.Motion.Moving,"manual49 is never natural arrival");path.DrainActions();
            Check(!path.TryComplete(next)&&path.ReachedOperation is null,"obsolete completion after manualstop rejected");
            var zero=path.TryWalk(path.Motion.Position)!;Check(ReferenceEquals(path.ReachedOperation,zero),"zero path is a real complete transaction");
            Check(path.DrainActions().Where(x=>x.Packet is not null).Select(x=>x.Packet!.Opcode).SequenceEqual(new ushort[]{47,49}),"zero path keeps47 then49");
            Check(path.TryWalk(new(21,0,5)) is null&&path.DrainActions().Count==0,"unreachable clear segment sends nothing");
            var a=path.TryWalk(new(12,0,5))!;path.DrainActions();var b=path.TryWalk(new(13,0,5))!;path.DrainActions();path.Advance(a,10);
            Check(ReferenceEquals(path.ActiveOperation,b)&&path.ReachedOperation is null,"replacement rejects old callback");
            path.Retire();Check(path.ReachedOperation is null&&path.ActiveOperation is null&&path.IsRetired,"scope retirement clears both tokens");
            path.Advance(b,10);Check(path.DrainActions().Count==0,"retired callback cannot emit49");
            GD.Print($"MOBILE_NPC_APPROACH_PASS checks={checks}");GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
