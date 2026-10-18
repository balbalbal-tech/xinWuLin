from pathlib import Path
import sys, hashlib, json
root=Path(sys.argv[1]).resolve(); target=Path(sys.argv[2]); source=root/'client/Business/AdventureView.RemoteCombatPreview.cs'
text=source.read_text(); marker='case MobileRemoteCombatEventKind.Stop:'
assert text.count(marker)==1
start=text.index(marker)+len(marker); end=text.index('break;',start)
body=text[start:end]
assert '_remoteCombatActionOpen = false;' in body and 'ClearRemoteCombatHeading' in body
prefix="""#nullable enable
using Jianxia2.Client.SkillVisual;
internal sealed record StopReceipt(uint DisplaySkillId,long CastId,bool IsCanceled);
internal sealed class HeadingDouble
{
    public long ClearedCast;
    public void ClearRemoteCombatHeading(long cast)=>ClearedCast=cast;
}
internal sealed class ActualStopConsumer
{
    private readonly RemoteCombatUnityVisuals _remoteCombatVisual;
    private bool _remoteCombatActionOpen=true;
    private readonly HeadingDouble remotePlayers=new();
    private string RemoteCombatVisualDiagnostic="";
    internal ActualStopConsumer(RemoteCombatUnityVisuals visual)=>_remoteCombatVisual=visual;
    internal bool ActionOpen=>_remoteCombatActionOpen;
    internal long ClearedCast=>remotePlayers.ClearedCast;
    internal string Diagnostic=>RemoteCombatVisualDiagnostic;
    internal void Stop(StopReceipt receipt)
    {
"""
target.parent.mkdir(parents=True,exist_ok=True);target.write_text(prefix+body+'\n    }\n}\n')
receipt={'source':str(source),'source_sha256':hashlib.sha256(source.read_bytes()).hexdigest(),'branch_sha256':hashlib.sha256(body.encode()).hexdigest(),'generated_sha256':hashlib.sha256(target.read_bytes()).hexdigest()}
target.with_suffix('.inputs.json').write_text(json.dumps(receipt,indent=2)+'\n'); print('EXTRACTED_STOP '+json.dumps(receipt))
