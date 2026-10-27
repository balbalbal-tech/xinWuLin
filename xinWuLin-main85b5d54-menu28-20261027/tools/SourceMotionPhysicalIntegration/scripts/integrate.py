from pathlib import Path
import xml.etree.ElementTree as E,shutil
W=Path.cwd();T=W/'new-world-source-motion-host-r2-20261026';D=T/'build/client'
p=D/'Business/New_ConfiguredWorldLaunchOptions.cs';s=p.read_text();s=s.replace('bool GuideEnabled=false)','bool GuideEnabled=false,bool SourceMotionEnabled=false)');s=s.replace('    public static bool Requested','    public const string SourceMotionOption="--configured-world-source-motion";\n    public const string SourceMotionMode="new-server-receipt-source-v1";\n    public static bool Requested');s=s.replace('{NewConfiguredGuide1203Protocol.ModeOption,','{SourceMotionOption,NewConfiguredGuide1203Protocol.ModeOption,');s=s.replace('        return new(config,','        bool sourceMotion=values.ContainsKey(SourceMotionOption);\n        if(sourceMotion&&(!combat||Required(SourceMotionOption)!=SourceMotionMode))throw new InvalidDataException("source_motion_explicit_combat_mode_required");\n        return new(config,');s=s.replace('policy,combat,registry,guide);','policy,combat,registry,guide,sourceMotion);');p.write_text(s)
p=D/'Business/New_ConfiguredWorldMain.cs';s=p.read_text();old='var avatar=new ActorView();candidate.AddChild(avatar);avatar.Initialize(1,"新侠客",TrainingAssets.Model,Colors.White);avatar.UpdateState';new='var avatar=new ActorView();candidate.AddChild(avatar);if(options.SourceMotionEnabled)avatar.InitializeNewWorldMotionHero(1,"新侠客",Colors.White);else avatar.Initialize(1,"新侠客",TrainingAssets.Model,Colors.White);avatar.UpdateState';assert s.count(old)==1;s=s.replace(old,new)
s=s.replace('        _=connection.SendAsync(NewConfiguredCombatProtocol.Attack,request);','        ObserveSourceMotionIssued(request);\n        _=connection.SendAsync(NewConfiguredCombatProtocol.Attack,request);')
s=s.replace('        if(combatClient.AcceptHealth(value,context))presentation.ApplyNewCombatSnapshot(context.MapEpoch,combatClient.Published.Values.ToArray());','        if(combatClient.AcceptHealth(value,context))\n        {\n            var completeRows=combatClient.Published.Values.ToArray();\n            presentation.ApplyNewCombatSnapshot(context.MapEpoch,completeRows);\n            ObserveSourceMotionHealth(completeRows); // Presentation only AFTER full upstream admission + HP application.\n        }')
s=s.replace('        if(combatClient.AcceptResult(value,context))status.Text="NEW战斗服务器："+value.Code+"；不从结果包推算HP或任务击杀";','        if(combatClient.AcceptResult(value,context))\n        {ObserveSourceMotionResult(value);status.Text="NEW战斗服务器："+value.Code+"；不从结果包推算HP或任务击杀";}')
s=s.replace('    private void CloseNpc(){CloseReadOnlyNpc();','    private void CloseNpc(){CancelSourceMotion();CloseReadOnlyNpc();')
s=s.replace('        CloseNpc();combatClient.Reset();','        ClearSourceMotion();CloseNpc();combatClient.Reset();')
s=s.replace('    public override void _ExitTree(){guide1203?.Invalidate();','    public override void _ExitTree(){ClearSourceMotion();guide1203?.Invalidate();')
s=s.replace('            status.Text=(options.CombatEnabled?','            status.Text=(options.SourceMotionEnabled?"NEW来源动作候选；原空手/部分无赖骨骼，回执后同播非原战斗时序 · ":"")+(options.CombatEnabled?')
p.write_text(s)
# Rebuild only this candidate project metadata; no relative links leave the physical project.
p=D/'Client.csproj';tree=E.parse(p);root=tree.getroot()
for g in root.findall('ItemGroup'):
 for n in list(g):
  if n.tag=='Compile':g.remove(n)
for n in root.findall('.//CompilerGeneratedFilesOutputPath'):n.text=str(T/'build/client-generated')
for n in root.findall('.//WriteLinesToFile'):n.set('File',str(T/'build'/Path(n.get('File')).name))
g=E.SubElement(root,'ItemGroup')
for f in sorted(D.rglob('*.cs')):
 if any(x in ('.godot','obj','bin') for x in f.relative_to(D).parts):continue
 E.SubElement(g,'Compile',Include=f.relative_to(D).as_posix())
E.indent(tree);tree.write(p,encoding='utf-8',xml_declaration=True)
