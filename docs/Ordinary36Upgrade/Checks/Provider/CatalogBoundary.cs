using System.Text;
namespace Jianxia2.BusinessHost.ActiveSkills;
// Explicit outer catalog boundary: parses the existing real master bytes only.
// No runtime configuration, owner, registry, server or application is loaded.
internal sealed record TestRow(int? MaxLevel,IReadOnlyList<string> Cells);
internal sealed class SourceSkillConfiguration {
 internal static SourceSkillConfiguration Current {get;}=new();
 internal IReadOnlyList<string> Columns {get;}
 private readonly Dictionary<int,TestRow> rows=new();
 private SourceSkillConfiguration(){Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var lines=File.ReadAllLines(Environment.GetCommandLineArgs()[1],Encoding.GetEncoding(936));Columns=lines[0].Split('\t');foreach(var line in lines.Skip(1)){var cells=line.Split('\t');if(cells.Length==Columns.Count&&int.TryParse(cells[0],out var id)&&id is 36 or 179 or 180)rows.Add(id,new(int.Parse(cells[2]),cells));}}
 internal TestRow Require(int id)=>rows[id];
}
