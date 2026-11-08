import pathlib, subprocess, sys, json, hashlib, xml.etree.ElementTree as E
root = pathlib.Path(__file__).resolve().parents[2]
stage = pathlib.Path(sys.argv[1])
subprocess.run([sys.executable, str(root/'tests/RebindUnifiedPresentationNative/prepare.py'), str(stage), sys.argv[2]], check=True)
p = stage/'Probe.cs'; s = p.read_text()
needle = 'var completion=new NewRebindGuideCompletionController(selected);'
assert needle in s
s = s.replace(needle, needle+'var completionView=new NewRebindGuideCompletionView();AddChild(completionView);')
needle = 'var dismissed=completion.Confirmation!;completion.Dismiss();'
assert needle in s
s = s.replace(needle, 'var dismissed=completion.Confirmation!;completionView.Bind(completion,dismissed);completionView.Dismiss();')
needle = 'var staleConfirmation=completion.Confirmation!;'
assert needle in s
s = s.replace(needle, needle+'completionView.Bind(completion,staleConfirmation);')
needle = 'Check("same-root movement invalidates payout confirmation",completion.Confirmation is null&&!await completion.ConfirmAsync(staleConfirmation,stop.Token));'
assert needle in s
s = s.replace(needle, needle+'''await WaitUi(()=>Desc(completionView).OfType<Button>().Single(b=>b.Name=="NewRebindCompletionConfirm").Disabled);Check("native stale payout button disabled",Desc(completionView).OfType<Button>().Single(b=>b.Name=="NewRebindCompletionConfirm").Disabled);completionView.Dismiss();''')
needle = 'Check("explicit completion confirmation",await Round(()=>completion.ConfirmAsync(confirmation,stop.Token)));'
assert needle in s
s = s.replace(needle, '''completionView.Bind(completion,confirmation);await ClickCompletion(completionView);
 Check("native payout waits with disabled confirm",completionView.IsPending&&Desc(completionView).OfType<Button>().Single(b=>b.Name=="NewRebindCompletionConfirm").Disabled);
 Check("native pending confirmation cannot resend",!await completion.ConfirmAsync(confirmation,stop.Token));
 Check("native completion uses sole receiver",await route.ProcessNextAsync(stop.Token));await WaitUi(()=>!completionView.IsPending);
 Check("native completion shows durable receipt",Desc(completionView).OfType<Label>().Single(b=>b.Name=="NewRebindCompletionStatus").Text.Contains(completion.LastReply!.ReceiptId)&&completion.LastReply.Code==NewRebindGuideCode.Submitted);''')
needle = 'Check("payout confirmation cannot repeat",!await completion.ConfirmAsync(confirmation,stop.Token));'
assert needle in s
s = s.replace(needle, needle+'completionView.Dismiss();')
# Reuse the existing actual InputEvent mouse helper, changing only the target view/button.
a = s.index(' async Task ClickConfirm('); b = s.index('\nasync Task Run(', a)
helper = s[a:b].replace('ClickConfirm(', 'ClickCompletion(').replace('NewRebindGuideDialogueView view', 'NewRebindGuideCompletionView view').replace('NewRebindDialogueConfirm', 'NewRebindCompletionConfirm')
helper = helper.replace('throw new Exception("dialogue_button_outside")', 'throw new Exception($"completion_button_outside point={point} viewport={GetViewport().GetVisibleRect()} view={view.GetGlobalRect()} button={button.GetGlobalRect()}")')
s = s[:b]+helper+s[b:]
s = s.replace('ACTUAL_NATIVE_UNIFIED_PRESENTATION_AND_MOVEMENT','ACTUAL_NATIVE_UNIFIED_COMPLETION')
p.write_text(s)
project = E.parse(stage/'NativeDialogue.csproj'); group=E.SubElement(project.getroot(),'ItemGroup')
file='client/UI/NewRebindGuideCompletionView.cs'; E.SubElement(group,'Compile',Include=str(root/file))
project.write(stage/'NativeDialogue.csproj',encoding='unicode')
m=json.loads((stage/'manifest.json').read_text());m['generated_probe_sha256']=hashlib.sha256(s.encode()).hexdigest();m['sources'][file]=hashlib.sha256((root/file).read_bytes()).hexdigest();(stage/'manifest.json').write_text(json.dumps(m,indent=2)+'\n')
print('PREPARED_INDEPENDENT_NATIVE_COMPLETION_NOT_DEFAULT_CLIENT')
