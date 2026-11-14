using System.Globalization;
namespace Jianxia2.Client.Business;

// Local matching only. A matched row is not a live task or an execution permission.
public static class NewRecordedQuestJournalSearch
{
 public static bool Matches(uint questId,string title,string? query)
 {
  string value=query?.Trim()??"";
  if(value.Length==0)return true;
  bool explicitId=value[0]=='#';
  string id=explicitId?value[1..]:value;
  if(explicitId||id.All(char.IsAsciiDigit))
   return uint.TryParse(id,NumberStyles.None,CultureInfo.InvariantCulture,out uint parsed)&&parsed==questId;
  return title.Contains(value,StringComparison.OrdinalIgnoreCase);
 }
}
