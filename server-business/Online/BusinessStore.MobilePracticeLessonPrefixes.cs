namespace Jianxia2.BusinessHost;
internal static partial class MobilePracticeSkillPolicy
{
    private static void RequireOtherLessonPrefix(StoredMobilePracticeSkill current,StoredMobilePracticeSkill prefix,long time,string operation)
    {
        if(prefix.SecondLearning is {} second&&(time<second.LearnedMs||operation==second.OperationId||PracticeHash(current.SecondLearning)!=PracticeHash(second))||
           prefix.FuhuLearning is {} fuhu&&(time<fuhu.LearnedMs||operation==fuhu.OperationId||PracticeHash(current.FuhuLearning)!=PracticeHash(fuhu))||
           prefix.WeituoLearning is {} weituo&&(time<weituo.LearnedMs||operation==weituo.OperationId||PracticeHash(current.WeituoLearning)!=PracticeHash(weituo))||
           prefix.DaxumiLearning is {} daxumi&&(time<daxumi.LearnedMs||operation==daxumi.OperationId||PracticeHash(current.DaxumiLearning)!=PracticeHash(daxumi))||
           prefix.WenshuLearning is {} wenshu&&(time<wenshu.LearnedMs||operation==wenshu.OperationId||PracticeHash(current.WenshuLearning)!=PracticeHash(wenshu)))
            throw new InvalidDataException("mobile_practice_other_lesson_prefix");
    }
    internal static void RequireNewLesson(StoredMobilePracticeSkill owner,long time,string operation)=>RequireOtherLessonPrefix(owner,owner,time,operation);
}
internal static partial class MobilePracticeSkillPolicy
{
 internal static IReadOnlyList<MobilePracticeImpactReceipt> DamageImpacts(MobilePracticeRootReceipt root)=>
  MobilePracticeMissileSource.IsMissileRoot(RootSkill(root))?(root.MissileLedger??throw new InvalidDataException("wenshu_ledger_missing")).Events
   .Where(e=>e.Kind=="collision").SelectMany(e=>e.Cells??[]).Select(c=>c.Impact).ToArray():root.Impacts;
 internal static MobilePracticeRootReceipt CancelMissileRoot(MobilePracticeRootReceipt root,long now,long metricRevision,string reason)
 {
  if(!MobilePracticeMissileSource.IsMissileRoot(RootSkill(root)))return root with{Status="cancelled"};
  var ledger=root.MissileLedger??throw new InvalidDataException("wenshu_ledger_missing");
  if(ledger.Events.Count>=64)throw new InvalidOperationException("wenshu_cancel_capacity");
  var e=new MobileWenshuEvent(ledger.Events.Count+1L,"cancel",ledger.Events.LastOrDefault()?.Frame??0,now,metricRevision,checked(metricRevision+1)){Reason=reason};
  return root with{Status="cancelled",MissileLedger=ledger with{Events=ledger.Events.Append(e).ToArray()}};
 }
}
