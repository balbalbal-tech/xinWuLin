using Jianxia2.BusinessScripts;
string output=Path.GetFullPath(args[2]);if(Directory.Exists(output))throw new IOException("fresh_output_required");Directory.CreateDirectory(output);
void Save(string name,byte[] bytes)=>File.WriteAllBytes(Path.Combine(output,name),bytes);
Save("01-mission.lua",VerifiedMissionTeamEntry.Read(args[0],VerifiedMissionTeamEntry.MissionPath));
Save("02-team.lua",VerifiedMissionTeamEntry.Read(args[0],VerifiedMissionTeamEntry.TeamPath));
foreach(var row in new[]{(VerifiedAutoexecLeafEntries.TimePath,"03-time.lua"),(VerifiedAutoexecLeafEntries.StringPath,"04-string.lua"),(VerifiedAutoexecLeafEntries.LingshiPath,"05-lingshi.lua"),(VerifiedAutoexecLeafEntries.TaskValuesPath,"06-task-values.lua"),(VerifiedAutoexecLeafEntries.TongbanStringsPath,"07-tongban-strings.lua")}) Save(row.Item2,VerifiedAutoexecLeafEntries.Read(args[1],row.Item1));
Save("08-ktabfile.lua",VerifiedTabFileConstructionEntry.Read(args[1]));
Console.WriteLine("PASS eight exact source inputs; actual Lua construction follows");
