import pathlib,subprocess,sys,json,hashlib
root=pathlib.Path(__file__).resolve().parents[2];stage=pathlib.Path(sys.argv[1])
subprocess.run([sys.executable,str(root/'tests/RebindGuideDialogueNative/prepare.py'),str(stage),'--assets',sys.argv[2]],check=True)
p=stage/'Probe.cs';s=p.read_text()
s=s.replace('using var dialogueOwner=new NewRebindGuideDialogueController(selected);','using var dialogueOwner=new NewRebindTaskSessionLifetime(selected);')
for before,after in [('dialogueOwner.Current','dialogueOwner.Dialogue'),('dialogueOwner.LastOutcome','dialogueOwner.LastDialogueOutcome'),('dialogueOwner.BeginAsync','dialogueOwner.BeginDialogueAsync'),('dialogueOwner.ConfirmAsync','dialogueOwner.ConfirmDialogueAsync'),('dialogueOwner.CloseAsync','dialogueOwner.CloseDialogueAsync')]:s=s.replace(before,after)
# Replace the existing actual Cancel at the open page with the awaitable view
# detach. Subsequent QueueFree must not terminate the same selected TLS client.
old='await dialogueOwner.CloseDialogueAsync(stop.Token);Check("dialogue Close uses real Cancel",'
new='await view.DismissAsync(stop.Token);view.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Check("detached original view does not retire client",selected.Current.Code==NewRebindGuideCode.Cancelled);view=new NewRebindGuideDialogueView();AddChild(view);view.Bind(dialogueOwner);Check("dialogue Close uses real Cancel",'
assert old in s;s=s.replace(old,new)
# Each original NPC dialogue first visits the actual read form. Inspection is a
# real request serviced by the same route, not synthesized presentation facts.
old='Check("dialogue original pages open",await Begin());'
new='''var inspect=route.ProcessNextAsync(stop.Token);await dialogueOwner.ShowTasksAsync(quest,stop.Token);Check("same client reads actual task state before dialogue",await inspect&&dialogueOwner.Tasks.Current is{CanExecute:true});var taskView=new NewRebindSourceTaskEntry();AddChild(taskView);taskView.Bind(dialogueOwner.Tasks);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Check("original TaskForm before dialogue",Desc(taskView).Any(n=>n.Name=="NewSourceTaskForm"));Check("dialogue original pages open",await Begin());Check("entering dialogue retires read surface",dialogueOwner.Tasks.Current is null);taskView.QueueFree();'''
assert old in s;s=s.replace(old,new)
s=s.replace('ACTUAL_GODOT_DIALOGUE_TLS_1267_1269','ACTUAL_GODOT_LIFETIME_DIALOGUE_TLS_1267_1269');p.write_text(s)
p=stage/'NativeDialogue.csproj';s=p.read_text().replace('</Project>','<ItemGroup>'+''.join('<Compile Include="'+str(root/file)+'" />' for file in ['client/UI/NewSourceTaskFormView.cs','client/UI/NewRebindSourceTaskEntry.cs'])+'</ItemGroup></Project>');p.write_text(s)
p=stage/'manifest.json';m=json.loads(p.read_text());m['generated_lifetime_probe_sha256']=hashlib.sha256((stage/'Probe.cs').read_bytes()).hexdigest();m['lifetime_sha256']=hashlib.sha256((root/'client/Business/NewRebindTaskSessionLifetime.cs').read_bytes()).hexdigest();p.write_text(json.dumps(m,indent=2)+'\n')
