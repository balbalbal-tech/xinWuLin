using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using Jianxia2.Client.World;
public partial class SorterBoundaryProbe : Node
{
    readonly List<string> checks=new();
    void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);checks.Add(name);GD.Print("CHECK "+name);}
    void Pair(string label,int la,int lb,int oa,int ob,int qa,int qb,float za,float zb,bool first=true)
    {
        var a=new MeshInstance3D();var b=new MeshInstance3D();var sorter=new SourceRenderOrder();
        AddChild(a);AddChild(b);AddChild(sorter);
        try{SourceRenderOrder.Track(a,la,oa,qa,za);SourceRenderOrder.Track(b,lb,ob,qb,zb);sorter._Process(0);Check(a.SortingOffset==(first?0:2048)&&b.SortingOffset==(first?2048:0),label);}
        finally{SourceRenderOrder.Forget(a);SourceRenderOrder.Forget(b);a.Free();b.Free();sorter.Free();}
    }
    public override void _Ready()
    {
        try
        {
            if(typeof(SourceRenderOrder).Assembly.ManifestModule.ModuleVersionId.ToString()!="3bbb23be-f568-40b0-a9fe-2abece979213")throw new InvalidOperationException("actual_sorter_module");
            GD.Print("SORTER MODULE 3bbb23be-f568-40b0-a9fe-2abece979213");
            Pair("layer_primary",3,4,100,-100,3100,2900,-100,100);
            Pair("authored_order_before_queue_and_z",4,4,-2,3,3100,2900,-100,100);
            Pair("queue_before_z",4,4,0,0,2900,3100,-100,100);
            Pair("source_axis_descending",4,4,0,0,3000,3000,30.955001831054688f,30.726001739501953f);
            Pair("source_axis_reverse_insertion",4,4,0,0,3000,3000,30.726001739501953f,30.955001831054688f,false);
            Pair("stable_equal_keys",4,4,0,0,3000,3000,20,20);
            var a=new MeshInstance3D();var b=new MeshInstance3D();var feet=new Node3D();var sorter=new SourceRenderOrder();var box=new BoxMesh();
            AddChild(a);AddChild(b);AddChild(feet);AddChild(sorter);
            try
            {
                SourceRenderOrder.Track(a,4,0,3000,0);SourceRenderOrder.Track(b,4,0,3000,0);sorter._Process(0);
                a.SortingOffset=999;sorter._Process(0);Check(a.SortingOffset==0&&b.SortingOffset==2048,"cache_hit_repairs_external_offset");
                SourceRenderOrder.Track(a,4,0,3000,0);sorter._Process(0);Check(b.SortingOffset==0&&a.SortingOffset==2048,"retrack_replaces_stable_identity");
                feet.Position=new Vector3(0,0,-40);SourceRenderOrder.Track(a,4,0,3000,-999,feet);SourceRenderOrder.Track(b,4,0,3000,30);sorter._Process(0);Check(a.SortingOffset==0,"feet_source_axis_not_fallback");
                feet.Position=new Vector3(0,0,-20);sorter._Process(0);Check(a.SortingOffset==2048&&b.SortingOffset==0,"feet_motion_invalidates_cached_order");
                a.Mesh=box;a.Position=new Vector3(0,0,-50);SourceRenderOrder.Track(a,4,0,3000,-999,null,true);sorter._Process(0);Check(a.SortingOffset==0,"bounds_center_source_axis_not_fallback");
                SourceRenderOrder.Forget(a);a.SortingOffset=777;sorter._Process(0);Check(a.SortingOffset==777&&b.SortingOffset==0,"forgotten_instance_not_rewritten");
            }
            finally{SourceRenderOrder.Forget(a);SourceRenderOrder.Forget(b);a.Free();b.Free();feet.Free();sorter.Free();box.Dispose();}
            GD.Print("PASS SORTER BOUNDARIES 12");GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
