using System.Globalization;
using System.Text;
namespace Jianxia2.Client.UI;
// Client feedback mirror of the frozen Store validator; server remains authoritative.
// Differential tests compare exact acceptance, unchanged value and error code with actual Store model DLL.
public static class NewNamedCharacterNamePolicy
{
 public const string Id="NEW-ordinary-named-character-v1";
 public static string Validate(string name)
 {
  if(string.IsNullOrEmpty(name)||!WellFormed(name))throw new InvalidDataException("fresh_character_name_text");
  if(!name.IsNormalized(NormalizationForm.FormC))throw new InvalidDataException("fresh_character_name_requires_nfc_no_automatic_rename");
  if(name[0]==' '||name[^1]==' '||name.Contains("  ",StringComparison.Ordinal))throw new InvalidDataException("fresh_character_name_whitespace");
  int count=0;
  foreach(var rune in name.EnumerateRunes())
  {
   if(++count>16)throw new InvalidDataException("fresh_character_name_scalar_length_1_16");
   var category=Rune.GetUnicodeCategory(rune);
   if(rune.Value!=32&&category is not(UnicodeCategory.UppercaseLetter or UnicodeCategory.LowercaseLetter or UnicodeCategory.TitlecaseLetter or UnicodeCategory.ModifierLetter or UnicodeCategory.OtherLetter or UnicodeCategory.DecimalDigitNumber))throw new InvalidDataException("fresh_character_name_letters_digits_internal_space_only");
  }
  return name;
 }
 private static bool WellFormed(string text)
 {
  for(int i=0;i<text.Length;i++)
  {if(char.IsControl(text[i]))return false;if(char.IsHighSurrogate(text[i])){if(i+1>=text.Length||!char.IsLowSurrogate(text[++i]))return false;}else if(char.IsLowSurrogate(text[i]))return false;}
  return true;
 }
 public static string? Error(string name){try{Validate(name);return null;}catch(InvalidDataException e){return e.Message;}}
 public static string Explanation(string code)=>code switch
 {
  "fresh_character_name_text"=>"姓名不能为空，不能包含控制字符或损坏的 Unicode。",
  "fresh_character_name_requires_nfc_no_automatic_rename"=>"姓名须已是 NFC 格式；不会自动改名或规范化。",
  "fresh_character_name_whitespace"=>"只允许姓名内部单个半角空格；不自动去除首尾空格。",
  "fresh_character_name_scalar_length_1_16"=>"姓名须为 1–16 个 Unicode 字符（补充平面字符按一个计算）。",
  _=>"只允许 Unicode 字母、十进制数字和内部单个半角空格。"
 };
}
