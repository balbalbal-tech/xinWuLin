using System.Text.Json;
using Jianxia2.MobileWorldProtocol;

if (args.Length != 2) throw new ArgumentException("captured-wire-jsonl fresh-summary");
if (File.Exists(args[1])) throw new IOException("fresh summary required");
var frames = File.ReadLines(args[0]).Select(line =>
{
    using var doc = JsonDocument.Parse(line);
    var row = doc.RootElement;
    return (Upload: row.GetProperty("Upload").GetBoolean(),
        Packet: new Packet(row.GetProperty("Opcode").GetUInt16(),
            Convert.FromBase64String(row.GetProperty("payloadBase64").GetString()!)));
}).ToArray();
var responses = frames.Where(x => !x.Upload && x.Packet.Opcode == 188)
    .Select(x => MobileWorldCodec.DecodeSpellCastResponse(x.Packet)).Where(x => x.Error == 0).ToArray();
var stops = frames.Where(x => !x.Upload && x.Packet.Opcode == 197)
    .Select(x => MobileWorldCodec.DecodeSpellStop(x.Packet)).ToArray();
var stages = frames.Where(x => !x.Upload && x.Packet.Opcode is 193 or 194 or 195)
    .Select(x => (x.Packet.Opcode, Stage: MobileWorldCodec.DecodeSpellStage(x.Packet)))
    .Where(x => x.Stage.SpellId == 11926).ToArray();
var hurts = frames.Where(x => !x.Upload && x.Packet.Opcode == 176)
    .Select(x => MobileWorldCodec.DecodeUnitHurt(x.Packet)).Where(x => x.SpellId == 11926).ToArray();
int checks = 0;
void Check(bool ok, string label)
{
    if (!ok) throw new InvalidDataException(label);
    checks++;
    Console.WriteLine("PASS " + label);
}
Check(responses.Length == 2 && stops.Length == 2, "exactly two accepted roots and stops");
Check(stops.Count(x => x.IsCanceled) == 1, "one resolved and one cancelled root");
Check(hurts.Length == 1, "one primary hurt total");
var evidence = new List<object>();
foreach (var response in responses)
{
    var stop = stops.Single(x => x.SpellSerial == response.SpellSerial);
    var current = stages.Where(x => x.Stage.SpellSerial == response.SpellSerial).ToArray();
    ushort[] expected = stop.IsCanceled ? [193, 194] : [193, 194, 195];
    Check(current.Select(x => x.Opcode).SequenceEqual(expected), "stage prefix matches terminal " + response.SpellSerial);
    Check(current.All(x => x.Stage.InstanceId == response.InstanceId && x.Stage.Level == 1
        && x.Stage.Caster == hurts[0].Attacker && x.Stage.Target == hurts[0].Target
        && x.Stage.CastSpeed == 1 && x.Stage.SubSkillId == 0),
        "exact instance level caster target speed and primary identity " + response.SpellSerial);
    Check(current.All(x => x.Stage.AnimationTime == (x.Opcode switch { 193 => 0u, 194 => 633u, 195 => 366u, _ => throw new Exception() })),
        "actual encoded stage durations 0-633-366 " + response.SpellSerial);
    Check(stop.InstanceId == response.InstanceId, "stop retains accepted instance " + response.SpellSerial);
    evidence.Add(new
    {
        response.SpellSerial, response.InstanceId, stop.IsCanceled,
        stages = current.Select(x => new { x.Opcode, x.Stage.AnimationTime, x.Stage.SubSkillId, x.Stage.CastSpeed }).ToArray()
    });
}
File.WriteAllText(args[1], JsonSerializer.Serialize(new
{
    passed = true, checks, sourceSkill = 2458, displaySkill = 11926,
    method = "offline production codec decoding of unmodified actual TCP capture",
    wallClockPrecisionClaimed = false, casts = evidence
}, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine("FINALPASS YANGYAN_WIRE_FIELDS " + checks);
