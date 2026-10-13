using Godot;
using Jianxia2.Client.World;

namespace Jianxia2.Client.QA;

// Tiny native UI/lifetime fixture, not a live server or original-model test.
// IDs are injected only into empty QA actor roots; production loading is unchanged.
public partial class OverheadHealthBarProbe : Node
{
    private int _checks;
    private void Check(bool pass, string name)
    { if (!pass) throw new InvalidOperationException(name); _checks++; GD.Print("PASS " + name); }
    private async Task Frames()
    { await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    public override async void _Ready()
    {
        Node3D? world = null;
        try
        {
            world = new Node3D(); AddChild(world);
            var camera = new Camera3D { Projection = Camera3D.ProjectionType.Orthogonal, Size = 7,
                RotationDegrees = new(-90, 0, 0), Position = new(0, 14, 0), Far = 30, Current = true };
            world.AddChild(camera);
            var actors = new List<ActorView>();
            for (int i = 0; i < 80; i++)
            {
                var actor = new ActorView(); world.AddChild(actor);
                typeof(ActorView).GetProperty(nameof(ActorView.EntityId))!.SetValue(actor, (uint)(105001 + i));
                actor.UpdateState(new((i % 10 - 5) * .12f, 0, (i / 10 - 4) * .12f), false, false, true);
                Check(actor.SetOverheadHealth(1, 1, 100, 100), "authority_bound_" + i); actors.Add(actor);
            }
            await Frames();
            Check(ActorOverheadHealthBar.ResourceDiagnostic == "original_bg_0033_bg_0038_ready", "verified_original_atlas_loaded");
            var nodes = actors.Select(a => a.OverheadHealth!).ToArray();
            Check(nodes.Length == 80 && nodes.All(n => n.Visible && n.MouseFilter == Control.MouseFilterEnum.Ignore), "80_visible_nonblocking_bars");
            for (int pass = 0; pass < 100; pass++) foreach (var actor in actors) actor.SetOverheadHealth(1, 1, 100, 100);
            Check(actors.Select(a => a.OverheadHealth).SequenceEqual(nodes) && nodes.All(n => n.ChangedDraws == 1), "unchanged_snapshots_reuse_nodes_and_draw_cache");
            Check(!actors[0].SetOverheadHealth(2, 2, 80, 100), "same_instance_generation_change_rejected");
            actors[0].SetSelected(true); await Frames();
            Check(nodes[0].Visible && nodes[1].Visible, "selected_and_unselected_both_visible");
            actors[0].SetOverheadHealth(1, 2, 0, 100); await Frames();
            Check(nodes[0].Visible && nodes[0].State!.Fraction == 0, "authority_zero_during_life_hold_keeps_empty_bar");
            actors[0].UpdateState(actors[0].Position, false, true, true); await Frames();
            Check(!nodes[0].Visible, "presented_death_hides_bar");
            actors[1].UpdateState(new(1000, 0, 1000), false, false, true); await Frames();
            Check(!nodes[1].Visible, "out_of_view_culled");
            actors[2].Visible = false; await Frames(); Check(!nodes[2].Visible, "hidden_actor_hides_bar");
            // Original UnitIcon2D projects into a UI panel: scenery depth does
            // not gate bars. No PhysicsRayQuery/occlusion dependency exists.
            Check(nodes[3].State!.Hp == 100 && nodes[3].Visible, "screen_overlay_independent_of_world_depth");
            world.QueueFree(); await Frames(); world = null;
            Check(nodes.All(n => !GodotObject.IsInstanceValid(n)), "actor_retirement_frees_bars");
            GD.Print("OVERHEAD_HEALTH_NODE_PASS " + _checks); GetTree().Quit(0);
        }
        catch (Exception error)
        {
            if (world is not null && GodotObject.IsInstanceValid(world)) world.QueueFree();
            GD.PrintErr("OVERHEAD_HEALTH_NODE_FAIL " + error); GetTree().Quit(1);
        }
    }
}
