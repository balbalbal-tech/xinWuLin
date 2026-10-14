using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
var hero = ObjGuid.Create(1, 11); var instance = InstGuid.Create(1, 25, 1); int checks = 0;
void Check(bool ok, string label) { if (!ok) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
Packet Make(ObjGuid guid, string name = "测试", Action<ObjectCreateBody>? edit = null)
{
    ObjectCreateBody body = guid.TypeId == 10
        ? new CreatureCreateBody { Creature = new() { SpawnId = 24849, NameOverride = name }, Unit = new() { CharPrototypeId = 1116 }, Locatable = new() { ModelId = 4075 } }
        : new PlayerCreateBody { Player = new() { Name = name, CreateConfigId = 1011 }, Unit = new() { CharPrototypeId = 900 } };
    body.Locatable.InstanceGuidConsumedDiscarded = instance; body.Locatable.Position = new(74, 0, 79); body.Values32[4] = 80;
    edit?.Invoke(body); return MobileWorldCodec.EncodeCreateObject(new(guid, body), hero);
}
void Reject(Action action, string label) { bool fail = false; try { action(); } catch (Exception e) when (e is InvalidDataException or InvalidOperationException or ProtocolException) { fail = true; } Check(fail, label); }
var a = ObjGuid.Create(2, 10); var b = ObjGuid.Create(3, 10); var p = ObjGuid.Create(2, 11);
var scope = new New_OrdinaryRenderScope(hero, instance, 3);
foreach (var guid in new[] { a, b, p }) scope.Receive(Make(guid));
Check(scope.Entries.Count() == 3, "three_entries_explicit_capacity");
var entry = scope.Registry.FindController(a)!; var token = entry.CreationIdentity;
scope.Receive(Make(a, "更新", body => body.Locatable.Position = new(76, 0, 80)));
Check(ReferenceEquals(entry, scope.Registry.FindController(a)) && ReferenceEquals(token, entry.CreationIdentity), "refresh_stable_identity");
Check(scope.Project(entry).Name == "更新" && scope.Project(entry).Position.X == 76, "latest_projection");
int count = entry.RefreshCount;
Reject(() => scope.Receive(Make(a, edit: body => body.Locatable.ModelId = 5)), "unknown_asset");
Check(entry.RefreshCount == count && scope.Project(entry).Name == "更新", "invalid_refresh_atomic");
Reject(() => scope.Receive(Make(p, edit: body => ((PlayerCreateBody)body).Player.CreateConfigId = 1012)), "unknown_player_asset");
Reject(() => scope.Receive(Make(p, edit: body => ((PlayerCreateBody)body).Player.VisibleEquipment.Add(new()))), "equipment_without_asset_provider");
Reject(() => scope.Receive(Make(a, edit: body => body.Locatable.InstanceGuidConsumedDiscarded = default)), "wrong_instance");
Reject(() => scope.Receive(Make(a, edit: body => body.Unit.Move.IsMoving = true)), "unsupported_movement");
Reject(() => scope.Receive(Make(a, edit: body => body.Locatable.AttachGuid = p)), "unsupported_attachment");
Reject(() => scope.Receive(Make(a, edit: body => body.Locatable.Position = new(float.NaN, 0, 0))), "nonfinite_position");
Reject(() => scope.Receive(Make(a, "\n")), "invalid_name");
Reject(() => scope.Receive(new(82, [1, 2])), "truncated_frame");
Reject(() => scope.Receive(Make(ObjGuid.Create(4, 10))), "bounded_capacity");
scope.Receive(MobileWorldCodec.EncodeRemoveObject(a)); Check(!entry.Alive && !scope.Current(entry), "delete_retires_entry");
scope.Receive(Make(a)); Check(!ReferenceEquals(token, scope.Registry.FindController(a)!.CreationIdentity), "same_guid_new_creation");
Check(scope.Registry.FindController(p) is not null, "same_uid_different_tid_is_distinct");
scope.Receive(MobileWorldCodec.EncodeRemoveObject(ObjGuid.Create(999, 10))); Check(scope.Entries.Count() == 3, "unknown_delete_noop");
scope.Retire(); Check(!scope.Current(entry) && !scope.Entries.Any(), "retire_invalidates_scope");
Reject(() => scope.Receive(Make(a)), "retired_ingress_rejected");
Console.WriteLine($"PASS {checks}/{checks}");
