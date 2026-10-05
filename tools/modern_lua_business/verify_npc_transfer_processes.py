#!/usr/bin/env python3
"""Explicit travel fixture, source-issued choices, and independent process reload."""
import argparse,json,os,pathlib,subprocess
p=argparse.ArgumentParser();p.add_argument('--dotnet',required=True);p.add_argument('--library',type=pathlib.Path,required=True);p.add_argument('--maps',type=pathlib.Path,required=True);p.add_argument('--output',type=pathlib.Path,required=True);a=p.parse_args()
root=pathlib.Path(__file__).resolve().parents[2];out=a.output.resolve()
if out.exists():raise SystemExit('fresh transfer output required')
out.mkdir(parents=True);env={**os.environ,'LD_LIBRARY_PATH':str(a.library.resolve())};cli=root/'tools/modern_lua_business/bin/Release/net8.0/Jianxia2.BusinessScripts.Cli.dll';data=root/'server-business/ModernLua/data/npc-learning';save=out/'save';pak=a.maps.resolve();transcript=[]
def once(*args):
    r=subprocess.run([a.dotnet,str(cli),*[str(x) for x in args]],env=env,capture_output=True,text=True,check=True);v=json.loads(r.stdout);transcript.append(v);return v
def start():return subprocess.Popen([a.dotnet,str(cli),'npc-session-transfer',str(data),str(save),str(pak),'901','3'],env=env,text=True,stdin=subprocess.PIPE,stdout=subprocess.PIPE,stderr=subprocess.PIPE)
def cmd(proc,value):
    proc.stdin.write(json.dumps(value,ensure_ascii=False)+'\n');proc.stdin.flush();line=proc.stdout.readline()
    if not line:raise RuntimeError(proc.stderr.read())
    reply=json.loads(line);transcript.append(dict(request=value,response=reply));return reply
def choose(proc,view,label):
    token=next(x['Token'] for x in view['options'] if x['label']==label);request=dict(op='choose',session=view['Session'],revision=view['Revision'],option=token);return cmd(proc,request),request
initial=once('npc-init-transfer',data,save,pak,901,3,90,79,79,1,'no-party','owned-npc-only')
assert sum(w['PresentRegions'] for w in initial['resources'])==861
proc=start()
try:
    opened=cmd(proc,dict(op='open'));assert next(o for o in opened['dialogue']['options'] if o['label']=='送我去桑耕地图')['Available']
    choices,_=choose(proc,opened['dialogue'],'送我去桑耕地图');confirm,_=choose(proc,choices['dialogue'],'前往岚岳村(高级)');done,old=choose(proc,confirm['dialogue'],'我要去');assert done['ok']
    snapshot=cmd(proc,dict(op='snapshot'));state=snapshot['state'];actor=state['Actors']['901'];assert (actor['Map'],actor['X'],actor['Y'])==(723,1700,3448)
    assert actor['Travel']==dict(FightState=0,PartyId=None,InteractionDomain='owned-npc-only') and state['Parties']=={}
    assert next(w for w in snapshot['worlds'] if w['Map']==723)['Actors']==[901]
    assert next(w for w in snapshot['worlds'] if w['Map']==100)['Actors']==[]
    assert [e['Kind'] for e in state['Events']][-4:]==['interaction-cleared','party-left','fight-state','world-changed']
    assert not cmd(proc,old)['ok'];cmd(proc,dict(op='quit'));assert proc.wait(timeout=10)==0
finally:
    if proc.poll() is None:proc.kill();proc.wait()
reloaded=once('npc-inspect-transfer',data,save,pak);assert reloaded['state']==state and reloaded['worlds']==snapshot['worlds']
proc=start()
try:
    assert not cmd(proc,old)['ok'];assert not cmd(proc,dict(op='open'))['ok']
    assert cmd(proc,dict(op='snapshot'))['state']==state;cmd(proc,dict(op='quit'));assert proc.wait(timeout=10)==0
finally:
    if proc.poll() is None:proc.kill();proc.wait()
result=dict(processes=4,passed=True,explicitTravelSeedIsNewFixture=True,sourceDestination=[723,1700,3448],reopenedExactly=True,worldMembershipRebuilt=True,oldChoiceRejected=True,originalClientConnected=False,transcript=transcript)
(out/'report.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');print(json.dumps({k:v for k,v in result.items() if k!='transcript'},ensure_ascii=False))
