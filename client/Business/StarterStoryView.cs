using Godot;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    internal bool TryStarterNpc(Vector2 screen, out string key)
    {
        key = "";
        if (!IsReady || _camera is null) return false;
        foreach (var (name, actor) in _npcs.Where(n => _world?.Npcs.Any(v => v.Key == n.Key && v.InteractionImplemented) == true))
        {
            Vector2 feet = _camera.UnprojectPosition(actor.GlobalPosition);
            Vector2 head = _camera.UnprojectPosition(actor.GlobalPosition + new Vector3(0, .08f, -1.12f));
            var rect = new Rect2(Math.Min(feet.X, head.X) - 30, Math.Min(feet.Y, head.Y) - 15, Math.Abs(feet.X - head.X) + 60, Math.Abs(feet.Y - head.Y) + 40);
            if (rect.HasPoint(screen)) { key = name; return true; }
        }
        return false;
    }
}
