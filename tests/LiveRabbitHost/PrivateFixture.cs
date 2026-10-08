using System.Security.Cryptography;
using System.Text.Json;

internal sealed partial class StarterTownSuite
{
    private void ExportSuccessfulFixture()
    {
        string? requested=Environment.GetEnvironmentVariable("LIVE_RABBIT_PRESERVE_FIXTURE_DIR");
        if(string.IsNullOrEmpty(requested))return;
        var earned=preservedCheckpoint??throw new InvalidOperationException("successful_genuine_checkpoint_required");
        string allowed=Path.GetFullPath(Path.Combine(root,"validation","private-fixture"));string destination=Path.GetFullPath(requested);
        if(destination!=allowed&&!destination.StartsWith(allowed+Path.DirectorySeparatorChar,StringComparison.Ordinal))
            throw new InvalidOperationException("private_fixture_must_remain_in_candidate_validation_private_fixture");
        if(Directory.Exists(destination)||File.Exists(destination))throw new InvalidOperationException("fresh_private_fixture_directory_required");
        Directory.CreateDirectory(destination);
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(destination,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        CopySave(earned.Save,Path.Combine(destination,"save"));
        // Credentials are test-generated and remain only in this explicitly
        // private folder. No auth values or account fields reach reports/logs.
        string authFile=Path.Combine(destination,"private-login.json");
        File.WriteAllText(authFile,JsonSerializer.Serialize(new {earned.Auth.Username,earned.Auth.Password,CharacterId=earned.Id,ClockTicks=earned.Ticks,TargetId=earned.RabbitId}));
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(authFile,UnixFileMode.UserRead|UnixFileMode.UserWrite);
        string hash=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(destination,"save","business-world.json")))).ToLowerInvariant();
        File.WriteAllText(Path.Combine(destination,"fixture-evidence.json"),JsonSerializer.Serialize(new {
            Stage="genuinely-earned-precast",CharacterId=earned.Id,ClockTicks=earned.Ticks,TargetId=earned.RabbitId,SaveSha256=hash,
            CreatedThrough="real TCP registration male1011 source261–279, genuine 武师 GS35L1 learning, canonical movement",
            SeedReset=false,GrantedStateInjected=false,EntireHostSuitePassed=true
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
