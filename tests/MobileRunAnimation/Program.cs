using Jianxia2.Client.World;
int checks = 0;
void Check(bool value, string label) { if (!value) throw new Exception(label); checks++; }
foreach (int body in new[] { 1, 2 })
{
 var actor = new ActorView { ModelPath = body == 1 ? "res://assets/characters/player_unity_1011.gltf" : "res://assets/characters/player_unity_10212.gltf" };
 Check(actor.Resolve("run") == "run", "legacy alias");
 actor.ConfigureDirectSourceLocomotion();
 Check(actor.Clip == "" && !actor.BufferedMode, "invalidate alias without motion buffer");
 Check(actor.Resolve("run") == "locomotion_run", "unarmed run");
 Check(actor.Resolve("idle") == "locomotion_idle", "unarmed idle");
 foreach (uint item in new uint[] {1001, 2249, 1010, 0})
 {
  actor.Equip(item);
  foreach (bool running in new[] {false, true})
  {
   var s = SourceEquippedLocomotion.Select(body, SourceEquippedLocomotion.ThirdClass(item), running);
   string expected = item == 0 || s.SourceClip.Length == 0 ? s.FallbackAlias : "source_equipped/" + s.SourceClip;
   Check(actor.Resolve(running ? "run" : "idle") == expected, $"body {body} item {item} running {running}");
   Check(s.Index == body * 10000 + SourceEquippedLocomotion.ThirdClass(item) * 100 + (running ? 3 : 0), "source state index");
  }
 }
 actor.Clip = "run"; actor.ConfigureDirectSourceLocomotion();
 Check(actor.Clip == "run", "per-frame configuration preserves loop cache");
 foreach (string action in new[] {"attack", "hurt", "death", "skill"})
 {
  actor.Clip = action; actor.ConfigureDirectSourceLocomotion();
  Check(actor.Clip == action && actor.Resolve(action) == action, "nonlocomotion unchanged");
 }
}
var buffered = new ActorView(); buffered.Buffered();
Check(buffered.Resolve("run") == "locomotion_run", "existing buffered selection unchanged");
Check(new ActorView().Resolve("run") == "run", "legacy unopted unchanged");
Check(SourceEquippedLocomotion.Select(1,0,true).SourceClip == "k_walk_m1", "original unarmed Run clip");
Check(SourceEquippedLocomotion.Select(1,4,true).SourceClip == "d_walk_m1", "original sword Run clip");
Check(SourceEquippedLocomotion.Select(1,3,true).SourceClip == "d_walk_m1", "original blade Run clip");
Check(SourceEquippedLocomotion.Select(1,9,true).SourceClip == "c_walk_m1", "original male staff Run clip");
Check(SourceEquippedLocomotion.Select(2,9,true).SourceClip == "", "female staff source gap preserved");
var skill = new ActorView { Clip = "skill" }; skill.ConfigureDirectSourceLocomotion();
Check(skill.Clip == "skill", "first configuration preserves active skill");
Console.WriteLine($"PASS {checks} checks; production selector/configuration with engine boundary doubles, not renderer.");
