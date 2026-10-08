using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private async Task RunTargeted(string requested)
    {
        string fixture=Path.GetFullPath(requested),allowed=Path.GetFullPath(Path.Combine(root,"validation","private-fixture"));
        if(fixture!=allowed&&!fixture.StartsWith(allowed+Path.DirectorySeparatorChar,StringComparison.Ordinal))throw new InvalidOperationException("targeted_fixture_must_be_candidate_private_fixture");
        if(Directory.Exists(report))throw new InvalidOperationException("fresh_report_required");
        using var evidence=JsonDocument.Parse(File.ReadAllText(Path.Combine(fixture,"fixture-evidence.json")));
        var e=evidence.RootElement;string expected=e.GetProperty("SaveSha256").GetString()!;
        string source=Path.Combine(fixture,"save"),file=Path.Combine(source,"business-world.json");
        string ActualHash(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
        Check(e.GetProperty("Stage").GetString()=="genuinely-earned-precast"&&e.GetProperty("EntireHostSuitePassed").GetBoolean()&&
            !e.GetProperty("SeedReset").GetBoolean()&&!e.GetProperty("GrantedStateInjected").GetBoolean()&&ActualHash(file)==expected,"targeted input is exact hash-verified prior successful genuine pre-cast snapshot");
        // Read generated test credentials privately; never emit them, their
        // document, or account fields into a report or console line.
        using var privateLogin=JsonDocument.Parse(File.ReadAllText(Path.Combine(fixture,"private-login.json")));var login=privateLogin.RootElement;
        uint id=login.GetProperty("CharacterId").GetUInt32();long ticks=login.GetProperty("ClockTicks").GetInt64();int rabbit=login.GetProperty("TargetId").GetInt32();
        Check(id==e.GetProperty("CharacterId").GetUInt32()&&ticks==e.GetProperty("ClockTicks").GetInt64()&&rabbit==e.GetProperty("TargetId").GetInt32(),"private authentication metadata matches nonsecret fixture identity/time/target");
        var auth=new AuthRequest {Username=login.GetProperty("Username").GetString()!,Password=login.GetProperty("Password").GetString()!};
        Directory.CreateDirectory(report);Directory.CreateDirectory(temporary);
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(temporary,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        try
        {
            string copy=Path.Combine(temporary,"targeted-earned-input");CopySave(source,copy);
            Check(ActualHash(Path.Combine(copy,"business-world.json"))==expected&&ActualHash(file)==expected,"targeted copy is byte-for-byte and original input remains unchanged");
            var earned=new EarnedCheckpoint(copy,auth,id,ticks,rabbit);
            await BasicFailureContract(earned);await CanonicalIdentityFailures(earned);await IdentityBeforeApply(earned);
            Check(ActualHash(file)==expected,"all targeted branches leave original verified private fixture untouched");
            File.WriteAllText(Path.Combine(report,"report.json"),JsonSerializer.Serialize(new {
                passed=true,mode="targeted-exact-earned-fixture-reuse",freshFullSuite=false,assertions,movements,movementTicks,scenarios,
                reusedSaveSha256=expected,reusedCharacterId=id,reusedClockTicks=ticks,reusedTargetId=rabbit,
                scope="real TCP branch actions plus explicitly labeled negative issued-capability/object-identity probes; exact copied previously earned source261–279/GS35 checkpoint",
                notRerun=new[]{"fresh registration/create/full quest journey","two independently earned-owner journey","complete unchanged regression matrix","native client acceptance"},
                originalGsExecuted=false,seedReset=false,acquisitionInjected=false,originalFixtureModified=false
            },new JsonSerializerOptions{WriteIndented=true}));
            Console.WriteLine($"PASS LiveRabbitHost TARGETED {assertions} assertions; full acquisition journey not rerun");
        }
        finally {Directory.Delete(temporary,true);}
    }
}
