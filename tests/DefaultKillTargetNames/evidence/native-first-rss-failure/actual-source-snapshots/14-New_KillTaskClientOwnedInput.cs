using System.Collections.Immutable;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// Read-only conversion of independently validated owned Shared input. No Join acceptance.
internal sealed class NewKillTaskClientOwnedInput
{
 internal NewKillTaskBindingInput Composite {get;}
 internal NewTalkFamilyBindingInput Talk=>Composite.TalkInput;
 internal NewKillTaskClientBinding Kill {get;}
 internal NewKillTaskClientOwnedInput(NewKillTaskBindingInput input)
 {
  ArgumentNullException.ThrowIfNull(input);Composite=input;
  Kill=new(input.Identity,Array.AsReadOnly(input.KillDefinitions.Select(d=>new NewKillTaskClientDefinition(d.QuestId,d.Title,d.TargetPrototypeId,d.RequiredCount,d.SourceExperience,d.Publisher,d.Verifier){SourceBeforePreview=Preview(d.QuestId)}).ToArray()));
 }
 internal ImmutableArray<NewTalkFamilyDisplayPage> BeforePages(uint questId)
 =>Composite.KillDefinitions.SingleOrDefault(d=>d.QuestId==questId)?.BeforePages??ImmutableArray<NewTalkFamilyDisplayPage>.Empty;
 internal string Preview(uint questId)
 {var pages=BeforePages(questId);return pages.IsEmpty?"":"来源前言（仅预览，不计击杀进度）\n"+string.Join("\n\n",pages.Select((p,i)=>$"{i+1}/{pages.Length}  {p.Text}"));}
 // These seven source pages are preview only: advancing them grants no capability,
 // sends no ACK, and cannot affect server credit or the current snapshot.
}
