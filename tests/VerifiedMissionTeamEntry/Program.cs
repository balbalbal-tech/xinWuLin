using Jianxia2.BusinessScripts;
using System.Security.Cryptography;
string output=Path.GetFullPath(args[1]);if(Directory.Exists(output))throw new IOException("fresh_output_required");Directory.CreateDirectory(output);
foreach(var row in new[]{(VerifiedMissionTeamEntry.MissionPath,"mission.lua"),(VerifiedMissionTeamEntry.TeamPath,"team.lua")})
{byte[] source=VerifiedMissionTeamEntry.Read(args[0],row.Item1);File.WriteAllBytes(Path.Combine(output,row.Item2),source);Console.WriteLine(row.Item2+" "+Convert.ToHexString(SHA256.HashData(source)).ToLowerInvariant());}
Console.WriteLine("PASS pinned source adaptation; native construction check follows");
