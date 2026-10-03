def render_plan(proof):
    d=proof
    actions={0x5a9081:'CapturePreReset',0x5a8fb2:'ConstructCharacter',0x5a8fd6:'ConstructAttribute',0x5a8fe8:'ConstructEf8',0x5a8ffa:'Construct1058',0x5a900c:'Construct1228',0x5a901e:'Construct1240',0x5a9030:'Construct1388',0x5a9042:'ConstructQueue',0x5a9054:'Construct14d8',0x5a9066:'Construct1928',0x5a99a6:'ResetSameAttribute',0x5a99f0:'ClearQueue',0x5a9b25:'GuardEf8Null',0x5a9b8e:'Guard14d8Fresh',0x5a9ece:'Guard1228Fresh',0x5a9f18:'Reset1058',0x591c4f:'GuardEf8Empty'}
    captures={0x5a8fb2:(0,0x1c0),0x5a8fd6:(0x1c0,0xd38),0x5a8fe8:(0xef8,0x160),0x5a8ffa:(0x1058,0xbd),0x5a900c:(0x1228,0x18),0x5a901e:(0x1240,0xa2),0x5a9030:(0x1388,0xbd),0x5a9042:(0x144c,0x7a),0x5a9054:(0x14d8,0x328),0x5a9066:(0x1928,0xa0)}
    rows=[]
    for e in d['events']:
     if e['kind']=='call' and e['site'] in actions:rows.append(f'        new(0x{e["site"]:x}, Recovered_NpcPlanAction.{actions[e["site"]]}),')
     if e['kind']=='return' and e['site'] in captures:
      o,n=captures[e['site']];rows.append(f'        new(0x{e["site"]:x}, Recovered_NpcPlanAction.CaptureHistory, 0x{o:x}, {n}, "", 0),')
     if e['kind']=='write':
      v=e['value'];tag='scalar';value=v
      if isinstance(v,(tuple,list)):tag,value=v
      if isinstance(value,str):raise ValueError(v)
      lit=f'0x{value:x}UL' if value>=0 else f'unchecked((ulong)({value}L))'
      rows.append(f'        new(0x{e["site"]:x}, 0x{e["offset"]:x}, {e["width"]}, "{tag}", {lit}),')
      if e['site']==0x5aa043:rows.append('        new(0x5aa05b, Recovered_NpcPlanAction.GuardRootNull),')
    return '''// Generated from pinned GS static local transfer proof; no original instructions are executed.
// EF8 header rows at source site 58af20 are explicitly dependency final facts, not invented store PCs.
namespace Jianxia2.Server.GS.Actors;
internal enum Recovered_NpcPlanAction { Store, '''+', '.join(dict.fromkeys(actions.values()))+''', GuardRootNull, CaptureHistory }
internal readonly record struct Recovered_NpcPlanStep(int SourceSite, Recovered_NpcPlanAction Action, int Offset, int Width, string Tag, ulong Value)
{
    internal Recovered_NpcPlanStep(int site, int offset, int width, string tag, ulong value) : this(site, Recovered_NpcPlanAction.Store, offset, width, tag, value) { }
    internal Recovered_NpcPlanStep(int site, Recovered_NpcPlanAction action) : this(site, action, 0, 0, "", 0) { }
}
internal static class Recovered_NpcInitializationPlan
{
    internal static readonly Recovered_NpcPlanStep[] Steps = [
'''+ '\n'.join(rows)+'''
    ];
}
'''
