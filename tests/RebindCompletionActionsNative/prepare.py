import pathlib, subprocess, sys, json, hashlib
root=pathlib.Path(__file__).resolve().parents[2];stage=pathlib.Path(sys.argv[1])
subprocess.run([sys.executable,str(root/'tests/RebindCompletionNative/prepare.py'),str(stage),sys.argv[2]],check=True)
p=stage/'Probe.cs';s=p.read_text()
needle='foreach(uint quest in new uint[]{1267,1268,1269})'
assert needle in s
s=s.replace(needle,'''async Task RejectNativeAction(string name,NewRebindGuideCompletionController.Intent rejected)
{
 var exact=store.ReadCommittedBytes();completionView.BindAction(completion,rejected);await ClickCompletion(completionView);
 Check(name+" uses sole receiver",await route.ProcessNextAsync(stop.Token));await WaitUi(()=>!completionView.IsPending);
 Check(name+" fails closed without confirmation or root change",completion.LastReply?.Code==NewRebindGuideCode.Rejected&&completion.Confirmation is null&&store.ReadCommittedBytes().SequenceEqual(exact));
 Check(name+" disables consumed action",Desc(completionView).OfType<Button>().Single(b=>b.Name=="NewRebindCompletionConfirm").Disabled);completionView.Dismiss();
}
await RejectNativeAction("unaccepted1269 arrival",completion.PrepareVisit(1269));
await RejectNativeAction("1267 arrival away from landmark",completion.PrepareVisit(1267));
await RejectNativeAction("unrecognized NPC submission contact",completion.PrepareSubmission(1267,long.MaxValue));
'''+needle)
needle='Check("actual landmark reaches Ready",await Round(()=>completion.ExecuteAsync(visit,stop.Token))&&completion.LastReply?.Code==NewRebindGuideCode.Visited);'
assert needle in s
s=s.replace(needle,'''completionView.BindAction(completion,visit);Check("binding visit sends no request",!completionView.IsPending&&completion.IsCurrent(visit));await ClickCompletion(completionView);
 Check("native arrival waits without duplicate execution",completionView.IsPending&&!await completion.ExecuteAsync(visit,stop.Token));
 Check("native arrival uses sole receiver",await route.ProcessNextAsync(stop.Token));await WaitUi(()=>!completionView.IsPending);
 Check("actual native landmark reaches Ready",completion.LastReply?.Code==NewRebindGuideCode.Visited);completionView.Dismiss();''')
for needle in [
 'Check("original NPC submit contact",await Round(()=>completion.ExecuteAsync(submitContact,stop.Token))&&completion.LastReply?.Code==NewRebindGuideCode.SubmitReady);',
 'Check("explicit submit contact after dismissal",await Round(()=>completion.ExecuteAsync(submitContact,stop.Token)));',
 'Check("explicit submit contact after movement",await Round(()=>completion.ExecuteAsync(submitContact,stop.Token)));']:
 assert needle in s
 s=s.replace(needle,'''completionView.BindAction(completion,submitContact);Check("binding NPC check sends no request",!completionView.IsPending&&completion.IsCurrent(submitContact));await ClickCompletion(completionView);
 Check("native NPC check waits without duplicate execution",completionView.IsPending&&!await completion.ExecuteAsync(submitContact,stop.Token));
 Check("native NPC check uses sole receiver",await route.ProcessNextAsync(stop.Token));await WaitUi(()=>!completionView.IsPending);
 Check("native NPC check opens a separate payout confirmation",completion.LastReply?.Code==NewRebindGuideCode.SubmitReady&&completion.Confirmation is not null&&Desc(completionView).OfType<Button>().Single(b=>b.Name=="NewRebindCompletionConfirm").Text=="确认提交任务");
 Check("native contact did not automatically pay",store.Read().TotalExperience==70+650*(quest-1267));''')
s=s.replace('ACTUAL_NATIVE_UNIFIED_COMPLETION','ACTUAL_NATIVE_UNIFIED_COMPLETION_ACTIONS');p.write_text(s)
m=json.loads((stage/'manifest.json').read_text());m['generated_probe_sha256']=hashlib.sha256(s.encode()).hexdigest();m['action_fixture_sha256']=hashlib.sha256(pathlib.Path(__file__).read_bytes()).hexdigest();(stage/'manifest.json').write_text(json.dumps(m,indent=2)+'\n')
print('PREPARED_INDEPENDENT_NATIVE_ARRIVAL_CONTACT_AND_CONFIRMATION')
