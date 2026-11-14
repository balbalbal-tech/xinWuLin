using Jianxia2.Client.Business;
static class Checks
{
 static void Require(bool value,string name){if(!value)throw new Exception(name);}
 static void Main()
 {
  Require(NewRecordedQuestJournalSearch.Matches(1204,"寻找师父","  "),"empty preserves");
  Require(NewRecordedQuestJournalSearch.Matches(1204,"寻找师父","师父"),"title substring");
  Require(NewRecordedQuestJournalSearch.Matches(1204,"Test QUEST","quest"),"ordinal case insensitive");
  Require(NewRecordedQuestJournalSearch.Matches(1204,"其他","1204")&&NewRecordedQuestJournalSearch.Matches(1204,"其他"," #1204 "),"exact id forms");
  Require(!NewRecordedQuestJournalSearch.Matches(1204,"120","120")&&!NewRecordedQuestJournalSearch.Matches(1204,"#abc","#abc"),"no id fallback to title");
  Require(!NewRecordedQuestJournalSearch.Matches(1204,"其他","#")&&!NewRecordedQuestJournalSearch.Matches(1204,"其他","4294967296"),"invalid id");
  Require(!NewRecordedQuestJournalSearch.Matches(1204,"寻找师父","不存在"),"no match");
  Console.WriteLine("PASS 7 local search groups; no native UI or network execution.");
 }
}
