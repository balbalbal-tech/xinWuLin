"""Exact source extraction only. No C# compiler, managed load or execution guard."""
from pathlib import Path
import argparse,hashlib,json
P=Path(__file__).resolve().parent;B=P.parents[1]
C=M=B
def sha(b):return hashlib.sha256(b).hexdigest()
def make():
    spans=[]
    def span(root,path,start,end):
        p=root/path;raw=p.read_bytes();a=raw.index(start.encode());z=raw.index(end.encode(),a)
        selected=raw[a:z]
        spans.append(dict(source=str(p.relative_to(B)),source_bytes=len(raw),source_sha256=sha(raw),start_byte=a,end_byte=z,first_line=raw[:a].count(b'\n')+1,last_line=raw[:z].count(b'\n'),bytes=len(selected),sha256=sha(selected)))
        return selected.decode()
    def wrap(namespace,owner,parts,usings=''):
        return usings+'namespace '+namespace+';\n'+owner+'\n{\n'+''.join(parts)+'}\n'
    bootstrap='client/Networking/MobileBootstrap/MobileBootstrapClient.CombatPractice.cs'
    core='client/Networking/MobileBootstrap/MobileBootstrapClient.cs'
    boot=[span(M,bootstrap,'    public bool CanUseCombatDaxumi=>','    public bool EnableCombatWeituo'),
        span(M,bootstrap,'    public bool CanUseCombatWeituo=>','    public bool EnableCombatWenshu'),
        span(M,bootstrap,'    public bool CanUseCombatWenshu=>','    private readonly Queue'),
        span(M,bootstrap,'    public bool CanUseCombatPractice=>','    private bool IsCombatPracticeTarget'),
        span(M,bootstrap,'    private bool SubmitCombatPractice','    private Versioned PrepareCombatPracticeAuthentication'),
        span(M,bootstrap,'    private void ReceiveCombatPracticeControl','    private void AdmitMissileImpacts'),
        span(M,bootstrap,'    private void ValidateCombatLesson','    public bool CanCastCombatPractice'),
        span(M,core,'    private T ReadControl<T>','    private void HandleControl')]
    boottext=wrap('Jianxia2.Client.Networking.MobileBootstrap','public sealed partial class MobileBootstrapClient',boot,'using Jianxia2.Shared;\nusing LegacyPacket=Jianxia2.Shared.Packet;\nusing Jianxia2.MobileWorldProtocol;\n')
    main=span(C,'client/Business/BusinessMain.MobileCombat.cs','    private bool MobileCombatOwnerCurrent','    private void ProcessMobileCombat()')+span(C,'client/Business/BusinessMain.MobileCombat.cs','    private void ProcessMobileCombat()','    private void CastMobileCombat')
    main+=span(M,'client/Business/BusinessMain.MobileCombatTarget.cs','    private sealed record MobileCombatSelection','    private readonly SourceClickGesture')
    main+=span(M,'client/Business/BusinessMain.MobileCombatTarget.cs','    private static bool MobileCombatPracticeTarget','    private void CancelMobileCombatGesture')
    main+=span(M,'client/Business/BusinessMain.MobileNpcInput.cs','    private sealed record MobileNpcSelection','    private MobileNpcSelection')
    main+=span(M,'client/Business/BusinessMain.MobileNpcApproach.cs','    private static double MobileNpcDistance','    private static Vector3f MobileNpcApproachEndpoint')
    maintext=wrap('Jianxia2.Client.Business','public partial class BusinessMain',[main],'using Jianxia2.Shared;\nusing Jianxia2.Client.Networking.MobileBootstrap;\nusing Jianxia2.MobileWorldProtocol;\nusing Jianxia2.Client.Networking.OrdinaryObjects;\n')
    lesson=span(C,'client/UI/GameUi.MobileCombatLesson.cs','    internal bool MobileCombatLessonOpen','\n}')
    lessontext=wrap('Jianxia2.Client.UI','public partial class GameUi',[lesson],'using Godot;\nusing Jianxia2.Client.Networking.MobileBootstrap;\n')
    hudpath='client/UI/GameUi.MobileCombatHud.cs';feedback='client/UI/GameUi.MobileCombatShortcutFeedback.cs';skill='client/UI/GameUi.MobileCombatSkills.cs'
    hud=span(M,hudpath,'    internal void ObserveMobileCombatShortcutSession','    private void FitMobileCombatHud')
    hud+=span(M,feedback,'    private string MobileCombatSkillsStatusText','    internal bool HandleMobileCombatShortcut')
    hud+=span(M,skill,'    internal bool MobileCombatSkillsOpen','    private void BindMobileCombatSkillScrollCancellation')
    hudtext=wrap('Jianxia2.Client.UI','public partial class GameUi',[hud],'using Godot;\nusing Jianxia2.Client.Business;\nusing Jianxia2.Client.Networking.MobileBootstrap;\n')
    values=span(M,bootstrap,'public enum MobileCombatPracticeLoadState','public sealed partial class MobileBootstrapClient')
    values+=span(M,core,'public enum MobileBootstrapPhase','\n')+'\n'
    values+=span(M,'client/Networking/MobileBootstrap/MobileBootstrapClient.CombatCooldown.cs','public readonly record struct MobileCombatCooldownSnapshot','\n')+'\n'
    values='using Jianxia2.Shared;\nusing Jianxia2.MobileWorldProtocol;\nusing Jianxia2.Client.Networking.OrdinaryObjects;\nnamespace Jianxia2.Client.Networking.MobileBootstrap;\n'+values
    asset='namespace Jianxia2.Client.Networking.OrdinaryObjects;\n'+span(B,'client/Networking/OrdinaryObjects/New_OrdinaryRenderProjection.cs','public enum OrdinaryAssetContract','\n')+'\n'
    retirement='namespace Jianxia2.Client.Networking.MobileBootstrap;\npublic sealed partial class MobileBootstrapClient\n{\n'+span(M,bootstrap,'    private void RetireCombatPractice()','\n}')+'\n}\n'
    for path in ('client/Business/BusinessMain.MobileCombatLesson.cs','client/Business/MobileCombatLessonReopenFeedback.cs','client/Business/MobileCombatShortcutBook.cs','client/Networking/MobileBootstrap/MobileEquipmentCombatLaunchOptions.cs'):
        raw=(B/path).read_bytes()
        spans.append(dict(source=path,whole_file=True,source_bytes=len(raw),source_sha256=sha(raw)))
    return {'Retirement.Excerpt.cs':retirement,'Asset.Excerpt.cs':asset,'Bootstrap.Excerpts.cs':boottext,'Main.Excerpts.cs':maintext,'LessonUi.Excerpts.cs':lessontext,'HudUi.Excerpts.cs':hudtext,'Values.Excerpts.cs':values},spans
def main():
    parser=argparse.ArgumentParser();parser.add_argument('--write-new',action='store_true');a=parser.parse_args()
    files,rows=make();files['SOURCE-SPANS.json']=json.dumps(rows,indent=2)+'\n'
    for name,text in files.items():
        p=P/name;encoded=text.encode()
        if a.write_new:
            with p.open('xb') as f:f.write(encoded)
        elif p.read_bytes()!=encoded:raise ValueError('excerpt_regeneration_mismatch:'+name)
    print(json.dumps(dict(source_only=True,exact_spans=sum(not r.get("whole_file",False) for r in rows),output_files=len(files),source_harness_prepared=True,whole_files=4,compilation_verified=False,SDK_executed=False)))
if __name__=='__main__':main()
