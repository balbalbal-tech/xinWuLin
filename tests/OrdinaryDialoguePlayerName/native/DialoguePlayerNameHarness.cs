using System.Reflection.Metadata;
using Godot;
using System.Reflection;
using Expression=System.Linq.Expressions.Expression;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class DialoguePlayerNameHarness:Node
{
 const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 Func<NewTalkFamilyRequest,Task>? deferredSend;
 string? playerDisplayName;string characterId="native-owner";
 Control view=null!;object context=null!;Type contextType=null!;NewTalkFamilyBindingInput binding=null!;NewTalkFamilyDisplayDefinition definition=null!;
 readonly List<NewTalkFamilyRequest> sent=[];readonly Dictionary<uint,NewConfiguredEntityState> actors=[];
 object transport=new();long generation=1;NewConfiguredWorldPosition position=null!;int checks;string notice="",asset="";byte[] backup=[];
 object? Call(string name,params object?[] args){try{return view.GetType().GetMethod(name,Flags)!.Invoke(view,args);}catch(TargetInvocationException e){throw e.InnerException!;}}
 void Check(bool yes,string message){if(!yes)throw new Exception("FAIL "+message);GD.Print("PASS "+(++checks)+" "+message);}
 string Hex(char c)=>new(c,64);
 NewConfiguredEntityState Actor(NewTalkFamilyDisplayNpc n)=>new(new(n.EntityId,n.SpawnId,n.MapId,n.PrototypeId,0,n.Name,"Npc",n.X,n.Y,n.Z,n.Heading,"original identity/fixture geometry",false,null,null,null,null,"creature_spawn",n.SourceSha256),1,true);
 void Context(NewConfiguredEntityState npc){position=new(1,10001,1,1,npc.Entity.X,npc.Entity.Z);context=Activator.CreateInstance(contextType,transport,(int)generation,characterId,generation,position,true)!;contextType.GetProperty("PlayerDisplayName",Flags)!.SetValue(context,playerDisplayName);}
 void Fresh(NewConfiguredEntityState npc){generation++;transport=new();Context(npc);Call("Bind",binding);sent.Clear();}
 NewTalkFamilyReply Capability(NewTalkFamilyRequest r,string phase,string action,long revision=0,char hash='a')=>new(1,NewConfiguredTalkFamily.Mode,binding.Identity,1204,r.RequestId,"Capability","ok",r.Scope with{RootRevision=revision,RootSha256=Hex(hash)},new(1204,phase,phase=="Ready"?1:0,0,0,1,2,""),new(1204,action,Hex('b'),10000));
 NewTalkFamilyReply Commit(NewTalkFamilyRequest r,string phase,long revision,char hash,long xp=0)=>new(1,NewConfiguredTalkFamily.Mode,binding.Identity,1204,r.RequestId,"Committed","ok",r.Scope with{RootRevision=revision,RootSha256=Hex(hash)},new(1204,phase,phase is "Ready" or "Completed"?1:0,xp,xp,1,2,phase=="Completed"?Hex('f'):""),PersistenceAcknowledged:true);

 void VerifyRuntime()
 {
  var fixture=GetType().Assembly;
  foreach(var type in new[]{typeof(NewDefaultGenericDialogueView),typeof(Jianxia2.Client.Business.NewDefaultGenericClientCoordinator),typeof(Jianxia2.Client.Business.NewTalkFamilyClientState),typeof(Jianxia2.Client.Business.NewDefaultGenericClientView),typeof(SourcePrefabView),typeof(NewSourceTaskFormView),typeof(SourceScrollRegion),typeof(SourcePrefabImage),typeof(NewSourceTaskFormResourceException),typeof(SourceDepthButton)})
   Check(type.Assembly==fixture,"actual current source type compiled in fixture: "+type.Name);
  using var manifest=System.Text.Json.JsonDocument.Parse(System.IO.File.ReadAllText(System.Environment.GetEnvironmentVariable("DIALOGUE_MANIFEST")!));
  foreach(var assembly in new[]{fixture,typeof(NewTalkFamilyReply).Assembly})
  {
   var entry=manifest.RootElement.GetProperty("runtime_assemblies").GetProperty(assembly.GetName().Name!);string file=entry.GetProperty("file").GetString()!;
   using var pe=new System.Reflection.PortableExecutable.PEReader(System.IO.File.OpenRead(file));var md=pe.GetMetadataReader();
   Check(assembly.FullName==AssemblyName.GetAssemblyName(file).FullName&&assembly.ManifestModule.ModuleVersionId==md.GetGuid(md.GetModuleDefinition().Mvid),"loaded identity matches manifest PE: "+assembly.GetName().Name);
   string hash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.IO.File.ReadAllBytes(file))).ToLowerInvariant();
   if(entry.TryGetProperty("sha256",out var pinned))Check(hash==pinned.GetString(),"fixed dependency SHA matches");
   using var pdb=System.Reflection.Metadata.MetadataReaderProvider.FromPortablePdbStream(System.IO.File.OpenRead(System.IO.Path.ChangeExtension(file,".pdb")));var docs=pdb.GetMetadataReader();
   var cvEntry=pe.ReadDebugDirectory().Single(e=>e.Type==System.Reflection.PortableExecutable.DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(cvEntry);var id=docs.DebugMetadataHeader!.Id;
   Check(cv.Guid==new Guid(id.AsSpan(0,16))&&cv.Age==1&&cvEntry.Stamp==System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(id.AsSpan(16,4)),"complete PDB identity matches: "+assembly.GetName().Name);
   var sum=pe.ReadPdbChecksumDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==System.Reflection.PortableExecutable.DebugDirectoryEntryType.PdbChecksum));var bytes=System.IO.File.ReadAllBytes(System.IO.Path.ChangeExtension(file,".pdb"));bytes.AsSpan(docs.DebugMetadataHeader.IdStartOffset,20).Clear();
   Check(sum.AlgorithmName=="SHA256"&&sum.Checksum.SequenceEqual(System.Security.Cryptography.SHA256.HashData(bytes)),"normalized PDB checksum matches: "+assembly.GetName().Name);
   if(assembly==fixture)foreach(var source in manifest.RootElement.GetProperty("sources").EnumerateObject())
   {var doc=docs.Documents.Select(h=>docs.GetDocument(h)).Single(d=>docs.GetString(d.Name)==source.Name);Check(Convert.ToHexString(docs.GetBlobBytes(doc.Hash)).ToLowerInvariant()==source.Value.GetString(),"actual compiled source: "+System.IO.Path.GetFileName(source.Name));}
   GD.Print("RUNTIME_IDENTITY "+assembly.FullName+" PE="+file+" SHA256="+hash+"; loaded MVID matched fixed PE/PDB, not loaded-memory hashing");
  }
 }
 public override async void _Ready()
 {
  try
  {
   VerifyRuntime();
   var config=System.IO.Path.GetFullPath(System.Environment.GetEnvironmentVariable("JX2_NORMAL_QA_CONFIG")??"../../config/new-configured-world");binding=NewTalkFamilyBindingInput.Compile(System.IO.File.ReadAllBytes(config+"/talk-family-source-deployment.v1.json"),System.IO.File.ReadAllBytes(config+"/npc-readonly-source.v1.json.gz"),System.IO.File.ReadAllBytes(config+"/talk-family-source-dialogue.v1.json"));definition=binding.Definitions.Single(d=>d.QuestId==1204);
   var pub=Actor(definition.Publisher);var verifier=Actor(definition.Verifier);actors[pub.Entity.EntityId]=pub;actors[verifier.Entity.EntityId]=verifier;
   var assembly=typeof(NewSourceTaskFormView).Assembly;contextType=assembly.GetType("Jianxia2.Client.Business.NewTalkFamilyClientContext")!;view=(Control)Activator.CreateInstance(assembly.GetType("Jianxia2.Client.Business.NewDefaultGenericClientView")!)!;
   var canvas=new CanvasLayer();AddChild(canvas);canvas.AddChild(view);GetTree().Root.Size=new(1280,720);Context(pub);
   var method=view.GetType().GetMethod("Configure",Flags)!;var delegateType=method.GetParameters()[1].ParameterType;Func<object?> getter=()=>context;
   var getContext=Expression.Lambda(delegateType,Expression.Convert(Expression.Invoke(Expression.Constant(getter)),delegateType.GetMethod("Invoke")!.ReturnType)).Compile();
   Func<NewTalkFamilyRequest,Task> send=r=>{sent.Add(r);return deferredSend?.Invoke(r)??Task.CompletedTask;};Func<uint,NewConfiguredEntityState?> actor=id=>actors.GetValueOrDefault(id);Action<string> status=s=>notice=s;method.Invoke(view,[send,getContext,actor,status]);Fresh(pub);
   Call("Activate",1204u,pub);await Frames();Check(sent.Count==1&&sent[0].Operation==NewTalkFamilyOperation.Inspect,"opening original task only inspects, never accepts");
   Call("Receive",Capability(sent.Last(),"NotAccepted","Accept"));await Frames();Check(Nodes(view).OfType<SourcePrefabView>().Single().SourcePath=="Assets/Resources/TaskForm.prefab"&&Text().Contains(definition.Title),"normal adapter uses retained original TaskForm and actual canonical title");Check(Text().Contains("原任务正文未提供"),"missing QUEST_DESC is explicit, not synthesized");
   using(var original=System.Text.Json.JsonDocument.Parse(binding.NpcJson))
   {
    var npc=original.RootElement.GetProperty("npcs").EnumerateArray().Single(n=>n.GetProperty("entityId").GetUInt32()==pub.Entity.EntityId);var choice=npc.GetProperty("choices").EnumerateArray().Single(c=>c.GetProperty("key").GetString()=="quest:1204:publisher");var group=choice.GetProperty("dialogueGroups").EnumerateArray().Single(g=>g.GetProperty("timing").GetString()=="before"&&g.GetProperty("phase").GetString()=="Accept");var raw=Nodes(view).OfType<RichTextLabel>().Single(r=>r.Name=="NewSourceTaskCondition").GetMeta("unity_source_text").AsString();int cursor=0;
    foreach(var sourceLine in group.GetProperty("lines").EnumerateArray()){string text=sourceLine.GetProperty("text").GetString()!;int found=raw.IndexOf(text,cursor,StringComparison.Ordinal);Check(found>=cursor,"actual TaskForm exact acceptance prelude "+sourceLine.GetProperty("dialogueId").GetUInt32());cursor=found+text.Length;}
   }
   Check(Text().Contains("仅预览，不推进任务")&&Text().Contains("原任务正文未提供")&&sent.Count==1,"source acceptance preview is not condition ACK or QUEST_DESC");
   var scroll=Nodes(view).OfType<SourceScrollRegion>().Single(r=>r.Name=="NewSourceTaskTextScroll");scroll.RefreshBounds();Check(scroll.Maximum>0,"original scroll contains complete prelude and rewards");scroll.SetOffset(scroll.Maximum);await Frames();Check(sent.Count==1,"reading prelude end sends no action");scroll.SetOffset(0);await Frames();
   var accept=Button("NewSourceTaskAction");await Click(accept);var accepting=sent.Last();Check(accepting.Operation==NewTalkFamilyOperation.Execute&&accepting.Action=="Accept"&&Button("NewSourceTaskAction").Disabled,"actual authored Accept click issues only one granted capability and locks");
   var actualOwner=(Jianxia2.Client.Business.NewDefaultGenericClientCoordinator)view.GetType().GetField("coordinator",Flags)!.GetValue(view)!;
   var actualState=(Jianxia2.Client.Business.NewTalkFamilyClientState)actualOwner.GetType().GetField("state",Flags)!.GetValue(actualOwner)!;
   Check(actualOwner.Current is{Waiting:true,Action:null,CanExecute:false},"real Execute owner emits Waiting with no remaining action capability");
   Check(actualState.Capability is null&&actualState.Pending?.Operation==NewTalkFamilyOperation.Execute,"real state consumes capability before waiting presentation");
   Check(!Button("NewSourceTaskAction").IsVisibleInTree(),"waiting feedback does not reveal or re-enable hidden owner action");
   var pendingCondition=Nodes(view).OfType<RichTextLabel>().Single(n=>n.Name=="NewSourceTaskCondition");
   Check(pendingCondition.GetParsedText().StartsWith("等待服务器确认本次操作。\n不会自动重试。\n\n",StringComparison.Ordinal)&&pendingCondition.IsVisibleInTree(),"actual owner waiting message appears before retained condition and source prelude");
   foreach(var resolution in new[]{new Vector2I(1280,720),new Vector2I(960,540)})
   {
    GetTree().Root.Size=resolution;await Frames();
    var firstLine=pendingCondition.GetThemeFont("normal_font").GetStringSize("等待服务器确认本次操作。",HorizontalAlignment.Left,-1,pendingCondition.GetThemeFontSize("normal_font_size"));
    var visibleScroll=Nodes(view).OfType<SourceScrollRegion>().Single(n=>n.Name=="NewSourceTaskTextScroll");
    var firstLineRect=pendingCondition.GetGlobalTransform()*new Rect2(Vector2.Zero,firstLine);
    Check(firstLine.X<=pendingCondition.Size.X&&GetViewport().GetVisibleRect().Encloses(firstLineRect)&&visibleScroll.GetGlobalRect().Encloses(firstLineRect)&&visibleScroll.Offset==0,$"waiting first line fits actual font and starts in visible scroll at {resolution}");
   }
   GetTree().Root.Size=new(1280,720);await Frames();Check(sent.Count==2,"waiting rendering and resize do not issue another request");
   var count=sent.Count;Button("NewSourceTaskAction").EmitSignal(Godot.Button.SignalName.Pressed);Check(sent.Count==count,"disabled pending action callback cannot duplicate Accept");Call("Receive",Commit(accepting,"Active",1,'c'));await Frames();Check((!Button("NewSourceTaskAction").IsVisibleInTree()||Text().Contains("重新核验"))&&sent.Count==count,"confirmed accept permits only explicit read reinspection, never a local next mutation");
   Check(!Text().Contains("等待服务器确认本次操作。"),"definitive Accept reply removes waiting prefix without inferring another action");
   Context(verifier);Call("Activate",1204u,verifier);Call("Receive",Capability(sent.Last(),"Active","Talk",1,'c'));await Frames();await Click(Button("NewSourceTaskAction"));var talking=sent.Last();Check(talking.Action=="Talk","original authored action forwards explicit granted BeginTalk");
   var p=definition.Pages[0];var page=new NewTalkFamilyPage(1204,new string('d',32),p.ConditionIndex,p.GroupId,p.DialogueId,0,definition.Pages.Length,p.Text,p.TextSha256,Hex('e'),10000);
   Call("Receive",new NewTalkFamilyReply(1,NewConfiguredTalkFamily.Mode,binding.Identity,1204,talking.RequestId,"Page","ok",talking.Scope,new(1204,"Active",0,0,0,1,2,""),Page:page));var beforeVisible=sent.Count;Check(Button("NewDefaultGenericDialogueAcknowledge").Disabled,"new source page cannot be acknowledged before a visible frame");Button("NewDefaultGenericDialogueAcknowledge").EmitSignal(Godot.Button.SignalName.Pressed);Check(sent.Count==beforeVisible,"early direct activation cannot bypass visible-frame gate");await Frames();Check(Nodes(view).OfType<SourcePrefabView>().Single().SourcePath=="Assets/Resources/DialogueForm.prefab"&&Text().Contains(SourcePrefabView.PlainSourceText(p.Text,"NpcName","PlayerName"))&&Nodes(view).OfType<RichTextLabel>().Single(r=>r.Name=="NewDefaultGenericDialogueText").GetMeta("unity_source_text").AsString().EndsWith(p.Text),"actual original DialogueForm shows exact admitted source text");
   Check(Text().Contains("确认本页（不直接发奖）")&&!Text().Contains("等待服务器确认本页"),"admitted actionable page keeps explicit confirmation label");
   count=sent.Count;await Frames();Check(sent.Count==count,"rendering and waiting frames never automatically ACK");await Click(Button("NewDefaultGenericDialoguePageShield"));Check(sent.Count==count,"original page-area click does not acknowledge source text");var ackButton=Button("NewDefaultGenericDialogueAcknowledge");
   Check(Button("NewDefaultGenericDialogueClose").HasFocus(),"new dialogue starts on safe close, never automatic ACK");
   Check(Button("NewDefaultGenericDialoguePageShield").FocusMode==Control.FocusModeEnum.None,"page shield remains outside keyboard acknowledgement route");
   await KeyPress(Key.Tab);Check(ackButton.HasFocus()&&!ackButton.HasThemeStyleboxOverride("focus")&&sent.Count==count,"Tab focuses visible explicit confirmation without sending");
   await KeyPress(Key.Tab);await KeyPress(Key.Tab,true);Check(ackButton.HasFocus()&&sent.Count==count,"Shift Tab cycles back to explicit confirmation without sending");
   await KeyPress(Key.Enter);var ack=sent.Last();Check(ack.Operation==NewTalkFamilyOperation.Acknowledge&&ack.CompletionNonce==page.CompletionNonce&&Button("NewDefaultGenericDialogueAcknowledge").Disabled,"visible original confirm sends exact page nonce once");Button("NewDefaultGenericDialogueAcknowledge").EmitSignal(Godot.Button.SignalName.Pressed);Check(sent.Count==count+1,"disabled waiting dialogue callback cannot duplicate ACK");Check(Button("NewDefaultGenericDialogueClose").HasFocus(),"pending page confirmation returns keyboard focus to close");
   Check(Text().Contains("等待服务器确认本页")&&!Text().Contains("确认本页（不直接发奖）")&&Button("NewDefaultGenericDialogueAcknowledge").Disabled&&sent.Count==count+1,"actual pending ACK displays wait feedback without enabling or resending");
   Call("Receive",Commit(ack,"Ready",2,'d'));await Frames();Check(Text().Contains("Ready")&&(!Button("NewSourceTaskAction").IsVisibleInTree()||Text().Contains("重新核验"))&&sent.Count==count+1,"last-page durable ACK only shows Ready or explicit reinspection, no automatic Submit or reward");
   Check(!Text().Contains("等待服务器确认本页")&&sent.Count==count+1,"confirmed Ready retires pending feedback without automatic task action");
   Call("Activate",1204u,verifier);Call("Receive",Capability(sent.Last(),"Ready","Submit",2,'d'));await Frames();await Click(Button("NewSourceTaskAction"));var submit=sent.Last();Call("Receive",Commit(submit,"Completed",3,'e',70));await Frames();Check(Text().Contains("同根任务累计已得：70")&&Text().Contains("同根当前可用：70"),"Submit receipt displays earned and available separately without local grant");
   Fresh(pub);Call("Activate",1204u,pub);Call("Receive",Capability(sent.Last(),"NotAccepted","Accept"));await Frames();await Click(Button("NewSourceTaskAction"));count=sent.Count;await Click(Button("NewSourceTaskClose"));Call("Activate",1204u,pub);await Frames();Check(sent.Count==count&&notice.Contains("未确认"),"Close and NPC reopen cannot unlock uncertain Execute");Check(actualOwner.OutcomeUnknown&&actualOwner.Current is null&&Nodes(view).OfType<SourcePrefabView>().Count()==0&&notice.Contains("未确认"),"real unknown outcome retains status and closes TaskForm; no fabricated unknown button");
   Fresh(pub);asset=ProjectSettings.GlobalizePath("res://assets/ui/source/LegacyTaskForm.json");backup=System.IO.File.ReadAllBytes(asset);System.IO.File.Delete(asset);Call("Activate",1204u,pub);await Frames();Check(notice.Contains("资源不可用")&&Nodes(view).OfType<SourcePrefabView>().Count()==0,"local missing original TaskForm closes presentation and reports resource failure without killing owner view");System.IO.File.WriteAllBytes(asset,backup);backup=[];Call("Activate",1204u,pub);Call("Receive",Capability(sent.Last(),"NotAccepted","Accept"));await Frames();Check(!Button("NewSourceTaskAction").Disabled,"restored original resource can reopen and accept newly admitted capability");
   Fresh(pub);Call("Activate",1204u,pub);var bad=Capability(sent.Last(),"NotAccepted","Accept");asset=ProjectSettings.GlobalizePath("res://assets/ui/source/LegacyTaskForm.json");backup=System.IO.File.ReadAllBytes(asset);System.IO.File.Delete(asset);bool rejected=false;try{Call("Receive",bad with{Scope=bad.Scope! with{CharacterId="foreign-owner"}});}catch(InvalidDataException){rejected=true;}Check(rejected,"invalid protocol owner plus missing art still throws, never becomes local resource notice");System.IO.File.WriteAllBytes(asset,backup);backup=[];
   Fresh(verifier);Call("Activate",1204u,verifier);Call("Receive",Capability(sent.Last(),"Active","Talk",1,'c'));await Frames();await Click(Button("NewSourceTaskAction"));talking=sent.Last();asset=ProjectSettings.GlobalizePath("res://assets/ui/source/LegacyDialogueForm.json");backup=System.IO.File.ReadAllBytes(asset);System.IO.File.Delete(asset);count=sent.Count;Call("Receive",new NewTalkFamilyReply(1,NewConfiguredTalkFamily.Mode,binding.Identity,1204,talking.RequestId,"Page","ok",talking.Scope,new(1204,"Active",0,0,0,1,2,""),Page:page));await Frames();Check(notice.Contains("资源不可用")&&sent.Skip(count).All(r=>r.Operation==NewTalkFamilyOperation.Cancel)&&Nodes(view).OfType<SourcePrefabView>().Count()==0,"missing original DialogueForm sends no page ACK or Submit and clears only presentation");System.IO.File.WriteAllBytes(asset,backup);backup=[];
   Fresh(pub);Call("Activate",1204u,pub);var expiring=Capability(sent.Last(),"NotAccepted","Accept");Call("Receive",expiring with{Capability=expiring.Capability! with{RemainingMilliseconds=1000}});await Frames();count=sent.Count;
   await ToSignal(GetTree().CreateTimer(1.2),SceneTreeTimer.SignalName.Timeout);await Frames();
   Check(sent.Count==count&&Text().Contains("许可已过期")&&Text().Contains("重新核验")&&!Button("NewSourceTaskAction").Disabled,"unused expired action stays visible as explicit reinspection without sending");
   await Click(Button("NewSourceTaskAction"));Check(sent.Count==count+1&&sent.Last().Operation==NewTalkFamilyOperation.Inspect&&sent.Last().Scope.RootRevision==-1,"original retry control sends only a fresh inspection after expiry");
   Call("Receive",Capability(sent.Last(),"NotAccepted","Accept",5,'e'));await Frames();Check(!Button("NewSourceTaskAction").Disabled&&Text().Contains("接取"),"fresh server capability replaces expired read prompt without stale UI latch");
   await Click(Button("NewSourceTaskAction"));Check(sent.Last().Operation==NewTalkFamilyOperation.Execute&&sent.Last().Scope.RootRevision==5,"actual recovered action uses newly inspected root");
   await DeferredWriteCases();
   await PlayerNameCases();
   Call("Invalidate",false);view.QueueFree();await Frames();GD.Print($"PASS TOTAL {checks} ORDINARY_DIALOGUE_PLAYER_NAME; synthetic admitted source replies, not TCP/Main");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
  finally{if(asset.Length>0&&backup.Length>0)System.IO.File.WriteAllBytes(asset,backup);}
 }
 async Task PlayerNameCases()
 {
  var verifier=Actor(definition.Verifier);var originalPage=definition.Pages[0];
  Check(originalPage.Text.Contains("PlayerName")&&originalPage.Text.Length==33,"actual1204 source page has literal PlayerName before rendering");
  async Task<NewTalkFamilyRequest> Page(string? name)
  {
   playerDisplayName=name;Fresh(verifier);Call("Activate",1204u,verifier);Call("Receive",Capability(sent.Last(),"Active","Talk",1,'c'));await Frames();await Click(Button("NewSourceTaskAction"));var request=sent.Last();
   var page=new NewTalkFamilyPage(1204,new string('d',32),originalPage.ConditionIndex,originalPage.GroupId,originalPage.DialogueId,0,definition.Pages.Length,originalPage.Text,originalPage.TextSha256,Hex('e'),10000);
   Call("Receive",new NewTalkFamilyReply(1,NewConfiguredTalkFamily.Mode,binding.Identity,1204,request.RequestId,"Page","ok",request.Scope,new(1204,"Active",0,0,0,1,2,""),Page:page));await Frames();return request;
  }
  RichTextLabel Body()=>Nodes(view).OfType<RichTextLabel>().Single(x=>x.Name=="NewDefaultGenericDialogueText");
  await Page("叶青");var body=Body();Check(body.GetParsedText().Contains("叶青：师傅")&&!body.GetParsedText().Contains("PlayerName"),"actual current coordinator display renders admitted character name");
  Check(body.GetMeta("unity_source_text").AsString().Contains(originalPage.Text)&&originalPage.TextSha256==definition.Pages[0].TextSha256,"name substitution leaves raw source text and page hash unchanged");
  Check(sent.Count(r=>r.Operation==NewTalkFamilyOperation.Acknowledge)==0,"rendered role name does not automatically ACK");
  await Click(Button("NewDefaultGenericDialogueAcknowledge"));var ack=sent.Last();Check(ack.Operation==NewTalkFamilyOperation.Acknowledge&&ack.CompletionNonce==Hex('e')&&ack.Scope.CharacterId==characterId,"physical ACK retains original nonce and CharacterId, not display name");
  Check(Body().GetParsedText().Contains("叶青：师傅")&&Text().Contains("等待服务器确认本页"),"pending ACK retains safe name while actual request waits");Call("Receive",Commit(ack,"Ready",2,'d'));await Frames();
  foreach(var name in new string?[]{null,"","   ","坏\n名字",new string('长',65)})
  {await Page(name);Check(Body().GetParsedText().Contains("PlayerName：师傅")&&sent.All(r=>r.Operation!=NewTalkFamilyOperation.Acknowledge),"missing/invalid display metadata preserves source placeholder and sends no ACK: "+(name?.Length.ToString()??"null"));}
  await Page("[b]青[/b]");Check(Body().GetParsedText().Contains("[b]青[/b]：师傅")&&Body().Text.Contains("[lb]b]"),"display name is literal escaped text, not injected BBCode");
  foreach(var name in new[]{"[ff0000]叶[-]","青\"林","PlayerName甲"})
  {await Page(name);Check(Body().GetParsedText().Contains(name+"：师傅")&&sent.All(r=>r.Operation!=NewTalkFamilyOperation.Acknowledge),"literal display substitution is nonrecursive and never ACKs: "+name);}
  var oldConfirm=Button("NewDefaultGenericDialogueAcknowledge").GetSignalConnectionList(Godot.Button.SignalName.Pressed).Last()["callable"].AsCallable();int count=sent.Count;
  transport=new();Context(verifier);await Frames();Check(!Nodes(view).OfType<RichTextLabel>().Any(x=>x.Name=="NewDefaultGenericDialogueText"),"actual owner transport retirement removes stale displayed name and page");oldConfirm.Call();Check(sent.Count==count,"retired named-page callback cannot send ACK");
  characterId="new-native-owner";await Page("新角色");Check(Body().GetParsedText().Contains("新角色：师傅")&&!Body().GetParsedText().Contains("[b]青[/b]"),"new bound owner sees only its current display name");
  Check(sent.All(r=>r.Scope.CharacterId==characterId),"all new-owner requests keep authenticated CharacterId independently of displayed name");
  var alternate=binding.Definitions.Single(d=>d.QuestId==1207);var alternateActor=Actor(alternate.Verifier);actors[alternateActor.Entity.EntityId]=alternateActor;playerDisplayName="第二角色";Fresh(alternateActor);Call("Activate",1207u,alternateActor);var inspect=sent.Last();
  var capability=new NewTalkFamilyReply(1,NewConfiguredTalkFamily.Mode,binding.Identity,1207,inspect.RequestId,"Capability","ok",inspect.Scope with{RootRevision=1,RootSha256=Hex('c')},new(1207,"Active",0,0,0,1,2,""),new(1207,"Talk",Hex('b'),10000));Call("Receive",capability);await Frames();await Click(Button("NewSourceTaskAction"));var talking=sent.Last();var alternateSource=alternate.Pages[0];
  var alternatePage=new NewTalkFamilyPage(1207,new string('d',32),alternateSource.ConditionIndex,alternateSource.GroupId,alternateSource.DialogueId,0,alternate.Pages.Length,alternateSource.Text,alternateSource.TextSha256,Hex('e'),10000);
  Call("Receive",new NewTalkFamilyReply(1,NewConfiguredTalkFamily.Mode,binding.Identity,1207,talking.RequestId,"Page","ok",talking.Scope,new(1207,"Active",0,0,0,1,2,""),Page:alternatePage));await Frames();
  Check(alternateSource.Text.Contains("PlayerName")&&Body().GetParsedText().Contains("第二角色：师傅")&&Body().GetMeta("unity_source_text").AsString().Contains(alternateSource.Text),"actual1207 source page uses current display metadata without changing source text");
  Check(sent.All(r=>r.QuestId==1207&&r.Operation!=NewTalkFamilyOperation.Acknowledge),"1207 name rendering remains its own admitted quest and does not ACK");
  playerDisplayName=null;characterId="native-owner";
 }
 async Task DeferredWriteCases()
 {
  var pub=Actor(definition.Publisher);var verifier=Actor(definition.Verifier);
  Jianxia2.Client.Business.NewDefaultGenericClientCoordinator Owner()=>(Jianxia2.Client.Business.NewDefaultGenericClientCoordinator)view.GetType().GetField("coordinator",Flags)!.GetValue(view)!;
  var held=new Dictionary<long,TaskCompletionSource<bool>>();NewTalkFamilyOperation delayed=NewTalkFamilyOperation.Execute;
  deferredSend=request=>{if(request.Operation!=delayed)return Task.CompletedTask;var completion=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);held.Add(request.RequestId,completion);return completion.Task;};
  async Task Drain(long id,bool fail)
  {
   if(fail)held[id].SetException(new IOException("fixture deferred write failure"));else held[id].SetResult(true);
   // The actual View.Send continuation is resumed by Godot's synchronization context.
   // The fixture does not reproduce that await/catch or call SendFailed directly.
   for(int i=0;i<4;i++)await Frames();
  }
  async Task<NewTalkFamilyRequest> StartAccept()
  {
   Fresh(pub);Call("Activate",1204u,pub);Call("Receive",Capability(sent.Last(),"NotAccepted","Accept"));await Frames();await Click(Button("NewSourceTaskAction"));return sent.Last();
  }
  var request=await StartAccept();
  Check(held.ContainsKey(request.RequestId)&&!held[request.RequestId].Task.IsCompleted&&Owner().Current is{Waiting:true},"actual View.Send is suspended on injected transport task after real Execute");
  await Drain(request.RequestId,true);
  Check(Owner().OutcomeUnknown&&Owner().Current is null&&notice.Contains("发送结果未确认"),"actual View.Send catch handles deferred IOException and locks current mutation");
  int count=sent.Count;Call("Activate",1204u,pub);Check(sent.Count==count&&Owner().OutcomeUnknown,"deferred current send failure cannot automatically retry through reopen");

  request=await StartAccept();count=sent.Count;await Click(Button("NewSourceTaskClose"));
  Check(Owner().OutcomeUnknown&&Owner().Current is null&&sent.Count==count,"physical close while write awaits retires presentation without cancellation or duplicate send");
  await Drain(request.RequestId,true);Context(verifier);Call("Activate",1204u,verifier);await Frames();
  Check(Owner().OutcomeUnknown&&Owner().Current is null&&sent.Count==count,"late failed write after Close cannot clear uncertainty by switching NPC");

  var old=await StartAccept();var sameCoordinator=Owner();await Click(Button("NewSourceTaskClose"));var newer=await StartAccept();
  Check(ReferenceEquals(sameCoordinator,Owner())&&newer.RequestId>old.RequestId&&Owner().Current is{Waiting:true},"new admitted fixture transport bind preserves coordinator and monotonic request IDs");
  await Drain(old.RequestId,true);
  Check(!Owner().OutcomeUnknown&&Owner().Current is{Waiting:true}&&sent.Last()==newer,"old awaited failure targets current coordinator but cannot retire its newer request");
  await Drain(newer.RequestId,false);
  Check(!Owner().OutcomeUnknown&&Owner().Current is{Waiting:true},"transport task completion alone does not manufacture durable task confirmation");
  Call("Receive",Commit(newer,"Active",1,'c'));await Frames();
  Check(!Owner().OutcomeUnknown&&Owner().Current is{Waiting:false},"matching fixture persistence reply alone settles new admitted mutation");
  var confirmed=Owner().Current;count=sent.Count;Call("Receive",Commit(old,"Active",1,'c'));await Frames();
  Check(ReferenceEquals(confirmed,Owner().Current)&&sent.Count==count,"late old-scope receipt cannot replace the new confirmed display");

  request=await StartAccept();count=sent.Count;Context(verifier);Call("Activate",1204u,verifier);await Frames();
  Check(Owner().OutcomeUnknown&&Owner().Current is null&&sent.Count==count,"switching NPC during awaited Execute invokes real Close(false) and blocks new Inspect");
  await Drain(request.RequestId,false);Call("Receive",Commit(request,"Active",1,'c'));await Frames();
  Check(Owner().OutcomeUnknown&&Owner().Current is null&&sent.Count==count,"late successful write and receipt after NPC switch do not reopen or silently settle retired mutation");

  delayed=NewTalkFamilyOperation.Acknowledge;Fresh(verifier);Call("Activate",1204u,verifier);Call("Receive",Capability(sent.Last(),"Active","Talk",1,'c'));await Frames();await Click(Button("NewSourceTaskAction"));var talking=sent.Last();var p=definition.Pages[0];
  var page=new NewTalkFamilyPage(1204,new string('d',32),p.ConditionIndex,p.GroupId,p.DialogueId,0,definition.Pages.Length,p.Text,p.TextSha256,Hex('e'),10000);
  Call("Receive",new NewTalkFamilyReply(1,NewConfiguredTalkFamily.Mode,binding.Identity,1204,talking.RequestId,"Page","ok",talking.Scope,new(1204,"Active",0,0,0,1,2,""),Page:page));await Frames();await Click(Button("NewDefaultGenericDialogueAcknowledge"));request=sent.Last();
  Check(request.Operation==NewTalkFamilyOperation.Acknowledge&&held.ContainsKey(request.RequestId)&&Owner().Dialogue is{Waiting:true},"real physical page ACK also suspends actual View.Send on deferred task");
  count=sent.Count;await Click(Button("NewDefaultGenericDialogueClose"));await Drain(request.RequestId,true);Call("Activate",1204u,verifier);await Frames();
  Check(Owner().OutcomeUnknown&&Owner().Current is null&&Owner().Dialogue is null&&sent.Count==count,"late ACK failure after physical dialogue Close stays locked without duplicate ACK or task action");
  Check(held.Values.All(t=>t.Task.IsCompleted),"all injected transport tasks reach a terminal outcome before fixture exit");deferredSend=null;
 }
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 Button Button(string name)=>Nodes(view).OfType<Button>().Single(b=>b.Name==name);
 string Text()=>string.Join("\n",Nodes(view).Where(n=>n is Control c&&c.IsVisibleInTree()).Select(n=>n is Label l?l.Text:n is RichTextLabel r?r.GetParsedText():""));
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task KeyPress(Key key,bool shift=false){GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,ShiftPressed=shift,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,ShiftPressed=shift,Pressed=false},true);await Frames();}
 async Task Click(Button b){var p=b.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
}
