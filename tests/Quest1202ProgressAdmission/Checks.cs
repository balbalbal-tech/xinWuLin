global using System;
global using System.Linq;
using Jianxia2.Client.UI;
static class Checks
{
 static void Main()
 {
  var model=new NewQuest1202ConfirmedProgress();var owner=new NewQuest1202ProgressOwner(1,"mode",1,1,"instance");model.Observe(owner);
  if(!model.RecordAdmitted(owner,10,new string('a',64),NewQuest1202ViewPhase.Active,2))throw new Exception("baseline");
  var original=model.Current;
  if(model.RecordAdmitted(owner,11,new string('b',64),NewQuest1202ViewPhase.Active,1)||model.Current!=original)throw new Exception("higher_revision_count_regression");
  if(model.RecordAdmitted(owner,11,new string('b',64),NewQuest1202ViewPhase.NotAccepted,0)||model.Current!=original)throw new Exception("phase_regression");
  if(model.RecordAdmitted(owner,10,new string('a',64),NewQuest1202ViewPhase.Active,1)||model.Current!=original)throw new Exception("same_revision_conflict");
  if(!model.RecordAdmitted(owner,11,new string('c',64),NewQuest1202ViewPhase.Ready,3))throw new Exception("later_valid_progress");
  Console.WriteLine("Actual cumulative model rejects conflicting progress and accepts later valid progress; no client or Godot execution.");
 }
}
