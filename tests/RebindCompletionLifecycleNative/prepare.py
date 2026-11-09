import pathlib, subprocess, sys, json, hashlib
root=pathlib.Path(__file__).resolve().parents[2];stage=pathlib.Path(sys.argv[1])
subprocess.run([sys.executable,str(root/'tests/RebindCompletionActionsNative/prepare.py'),str(stage),sys.argv[2]],check=True)
p=stage/'Probe.cs';s=p.read_text()
needle='using var resumedTransport=new SslStream(server.GetStream(),false);'
assert needle in s;s=s.replace(needle,'using var resumedTransport=new GatedServerTls(server.GetStream());')
# Actual native mouse helper, including its viewport hit-test, for the Cancel button.
a=s.index(' async Task ClickCompletion(');b=s.index('\nasync Task Run(',a)
helper=s[a:b].replace('ClickCompletion(', 'ClickCompletionCancel(').replace('NewRebindCompletionConfirm','NewRebindCompletionCancel')
s=s[:b]+helper+s[b:]
needle='var dismissed=completion.Confirmation!;completionView.Bind(completion,dismissed);completionView.Dismiss();'
assert needle in s;s=s.replace(needle,'''var dismissed=completion.Confirmation!;completionView.Bind(completion,dismissed);
 var beforeClose=selected.Current;var rootBeforeClose=store.ReadCommittedBytes();
 if(quest==1267){await ClickCompletionCancel(completionView);Check("actual Cancel mouse dismisses unsent confirmation",!completionView.Visible);}
 else if(quest==1268){Input.ParseInputEvent(new InputEventKey{Keycode=Key.Escape,Pressed=true});await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Input.ParseInputEvent(new InputEventKey{Keycode=Key.Escape,Pressed=false});await WaitUi(()=>!completionView.Visible);Check("actual Escape key dismisses unsent confirmation",true);}
 else{completionView.QueueFree();await WaitUi(()=>!GodotObject.IsInstanceValid(completionView));Check("actual ExitTree revokes unsent confirmation",completion.Confirmation is null);completionView=new NewRebindGuideCompletionView();AddChild(completionView);}
 Check("native dismissal sends nothing and preserves root",ReferenceEquals(selected.Current,beforeClose)&&store.ReadCommittedBytes().SequenceEqual(rootBeforeClose));''')
needle='completionView.Bind(completion,confirmation);await ClickCompletion(completionView);'
assert needle in s
s=s.replace(needle,'''if(quest==1269)
 {
  completionView.Bind(completion,confirmation);resumedTransport.Arm();await ClickCompletion(completionView);
  Check("final actual click is pending before reply",completionView.IsPending);
  var pendingServer=route.ProcessNextAsync(stop.Token);await resumedTransport.Blocked.WaitAsync(stop.Token);
  Check("real payout committed before gated reply delivery",resumedTransport.BlockedReply?.Code==NewRebindGuideCode.Submitted&&resumedTransport.BlockedReply.ReceiptId.Length==64&&store.Read().TotalExperience==2020);
  var committedBeforeDismiss=store.ReadCommittedBytes();await ClickCompletionCancel(completionView);
  Reject("pending native Cancel retires shared connection",()=>{_=selected.Current;});
  Check("dismissal cannot roll back committed reward",store.ReadCommittedBytes().SequenceEqual(committedBeforeDismiss)&&completion.LastReply is null&&completion.Confirmation is null&&!completionView.IsPending);
  resumedTransport.Release();try{await pendingServer;}catch(Exception e)when(e is IOException or ObjectDisposedException){Check("closed client may reject gated reply",true);}
  Check("consumed pending confirmation cannot retry",!await completion.ConfirmAsync(confirmation,stop.Token));
  break;
 }
 completionView.Bind(completion,confirmation);await ClickCompletion(completionView);''')
needle='await Run(()=>lifetime.ShowTasksAsync(1269,stop.Token));Check("original task adapter displays confirmed receipt",lifetime.Tasks.Current is not null&&lifetime.Tasks.IsCurrent(lifetime.Tasks.Current));'
assert needle in s;s=s.replace(needle,'Check("pending dismissal intentionally leaves no client confirmation",completion.LastReply is null);')
s+='''
// Test-only scheduling of the real server reply. No fake reply or additional reader.
sealed class GatedServerTls(Stream inner):SslStream(inner,false)
{
 readonly TaskCompletionSource<bool> blocked=new(TaskCreationOptions.RunContinuationsAsynchronously),release=new(TaskCreationOptions.RunContinuationsAsynchronously);
 int armed;
 internal Task Blocked=>blocked.Task;
 internal NewRebindGuideReply? BlockedReply{get;private set;}
 internal void Arm(){if(Interlocked.Exchange(ref armed,1)!=0||blocked.Task.IsCompleted)throw new InvalidOperationException("reply_gate_once");}
 internal void Release()=>release.TrySetResult(true);
 public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer,CancellationToken cancellationToken=default)
 {
  if(Interlocked.Exchange(ref armed,0)==1){BlockedReply=NewRebindGuideProtocol.DecodeReply(buffer.Span[4..]);blocked.TrySetResult(true);await release.Task.WaitAsync(cancellationToken);}
  await base.WriteAsync(buffer,cancellationToken);
 }
}
'''
s=s.replace('ACTUAL_NATIVE_UNIFIED_COMPLETION_ACTIONS','ACTUAL_NATIVE_UNIFIED_COMPLETION_LIFECYCLE');p.write_text(s)
m=json.loads((stage/'manifest.json').read_text());m['generated_probe_sha256']=hashlib.sha256(s.encode()).hexdigest();m['lifecycle_fixture_sha256']=hashlib.sha256(pathlib.Path(__file__).read_bytes()).hexdigest();(stage/'manifest.json').write_text(json.dumps(m,indent=2)+'\n')
print('PREPARED_REAL_CANCEL_ESCAPE_EXITTREE_AND_GATED_COMMITTED_REPLY')
