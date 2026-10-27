using Jianxia2.Client.UI;
int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);checks++;Console.WriteLine("PASS "+n);}
var s=new NewQuest1201ViewScope(1,1,1,100013154,13154,1001,1,NewQuest1201ViewSource.PublisherRecordSha256,0,new string('a',64));
NewQuest1201ViewSnapshot Snap(int n)=>new(NewQuest1201ViewMode.NewExecutionCandidate,NewQuest1201ViewSource.PolicySha256,NewQuest1201ViewSource.QuestRowSha256,s,true,NewQuest1201ViewPhase.NotAccepted,0,0,true,false,"","",new(NewQuest1201ViewAction.Accept,n.ToString("x64"),s,30,NewQuest1201ViewSource.PolicySha256));
var m=new NewQuest1201ViewModel();for(int i=0;i<256;i++){m.Show(Snap(i),true);Check(m.TryIntent(m.Generation,NewQuest1201ViewAction.Accept,out _),"distinct intent "+i);m.Close();}
bool refused=false;try{m.Show(Snap(256),true);}catch(InvalidDataException){refused=true;}Check(refused,"bounded session refuses exhaustion");
m.Close();refused=false;try{m.Show(Snap(257),true);}catch(InvalidDataException){refused=true;}Check(refused,"ordinary close cannot bypass bounded replay history");
m.ResetSession();Check(!m.IsOpen&&!m.Pending,"new authenticated session reset closes UI");m.Show(Snap(258),true);Check(m.TryIntent(m.Generation,NewQuest1201ViewAction.Accept,out _),"new session permits fresh token");m.Close();m.Show(Snap(258),true);Check(!m.CanAccept,"repeated token stays spent in new session");
var v=s with{EntityId=100013420,SpawnId=13420,PrototypeId=1002,SourceNpcRecordSha256=NewQuest1201ViewSource.VerifierRecordSha256,QuestRevision=1};var d=new NewQuest1201ConditionModel();
NewQuest1201TalkRequest Req(long n)=>new(n,"character",v,NewQuest1201ViewMode.NewExecutionCandidate,true,true);
NewQuest1201TalkEnvelope Page(int n)=>new(n,"character",v,true,new(n.ToString("x32"),1201,NewQuest1201ViewSource.PolicySha256,1201200,1201200,0,1,NewQuest1201ConditionModel.SourceText,NewQuest1201ConditionModel.SourceTextSha256,n.ToString("x43"),DateTimeOffset.UtcNow.AddSeconds(29)));
for(int i=1;i<=256;i++){d.Expect(Req(i),true,true);Check(d.Receive(Page(i),v),"distinct page "+i);d.MarkVisibleFrame(d.Generation);Check(d.TryAcknowledge(d.Generation,out _),"single page Ack "+i);d.Dismiss();}
d.Expect(Req(257),true,true);refused=false;try{d.Receive(Page(257),v);}catch(InvalidDataException){refused=true;}Check(refused,"dialogue history bounded");d.ResetSession();Check(!d.IsOpen&&!d.Receive(Page(257),v),"reset rejects unsolicited old response");
d.Expect(Req(258),true,true);Check(!d.Receive(Page(257),v),"new request rejects old response after reset");Check(d.Receive(Page(258),v),"fresh page accepted after authenticated reset");d.MarkVisibleFrame(d.Generation);Check(d.TryAcknowledge(d.Generation,out _)&&!d.TryAcknowledge(d.Generation,out _),"new session Ack still single use");
Console.WriteLine($"RESULT {checks} PASS; pure models only, not engine");
