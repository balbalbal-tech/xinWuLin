namespace Jianxia2.Shared.ConfiguredWorld;
// Reserved NEW experimental transport. Registration remains opt-in in Host/Main;
// constants alone do not activate handlers or change existing Talk modes.
public static class NewConfiguredKillTaskTransport
{
 public const ushort Request=63047,Reply=63048;
 public const string SourceOption="--configured-world-kill-source";
 public const string ManualLevelNotice="NEW source Talk + Kill map1 test: real Talk1204/1207 prerequisites; ordinary committed deaths only; 1087 x3 and source200 once in the same root. No FieldV4/runtime moving monsters; no original GS AI claim.";
 // Existing generic mode/deployment/dialogue CLI and Join fields are reused with
 // an explicit new mode value NewConfiguredKillTask.Mode. Dialogue points only
 // to the validated Talk source packet; SourceOption supplies the Kill packet.
 // Join GenericTalkBindingIdentity is the whole composite Identity; Talk packets
 // use TalkInput.Identity, Kill packets use composite Identity. Never substitute
 // the Talk-only deployment digest for the complete Store deployment identity.
}
