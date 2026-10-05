#!/usr/bin/env python3
"""Explicit NEW economic seed, issued dialogue capabilities, and real restart."""
import argparse,json,os,pathlib,subprocess
p=argparse.ArgumentParser();p.add_argument('--dotnet',required=True);p.add_argument('--library',type=pathlib.Path,required=True);p.add_argument('--output',type=pathlib.Path,required=True);a=p.parse_args()
root=pathlib.Path(__file__).resolve().parents[2];out=a.output.resolve()
if out.exists():raise SystemExit('fresh economy process output required')
out.mkdir(parents=True);env={**os.environ,'LD_LIBRARY_PATH':str(a.library.resolve())};cli=root/'tools/modern_lua_business/bin/Release/net8.0/Jianxia2.BusinessScripts.Cli.dll';data=root/'server-business/ModernLua/data/npc-learning';save=out/'save';transcript=[]
def once(*args):
    r=subprocess.run([a.dotnet,str(cli),*[str(x) for x in args]],env=env,capture_output=True,text=True,check=True);v=json.loads(r.stdout);transcript.append(v);return v
def start():return subprocess.Popen([a.dotnet,str(cli),'npc-session',str(data),str(save),'901','3'],env=env,text=True,stdin=subprocess.PIPE,stdout=subprocess.PIPE,stderr=subprocess.PIPE)
def cmd(proc,value):
    proc.stdin.write(json.dumps(value,ensure_ascii=False)+'\n');proc.stdin.flush();line=proc.stdout.readline()
    if not line:raise RuntimeError(proc.stderr.read())
    reply=json.loads(line);transcript.append(dict(request=value,response=reply));return reply
def choose(proc,view,label):
    token=next(x['Token'] for x in view['options'] if x['label']==label);request=dict(op='choose',session=view['Session'],revision=view['Revision'],option=token);return cmd(proc,request),request
once('npc-init-economy',data,save,901,3,90,79,79,10_400_000,0,'[10001,10002]')
proc=start()
try:
    opened=cmd(proc,dict(op='open'));assert sum(not o['Available'] for o in opened['dialogue']['options'])==1
    confirm,_=choose(proc,opened['dialogue'],'进阶大师级桑耕技能');done,_=choose(proc,confirm['dialogue'],'同意');assert done['ok']
    upgraded=cmd(proc,dict(op='snapshot'))['state']['Actors']['901'];assert upgraded['Skills']['3']['Level']==79 and upgraded['Skills']['3']['Maximum']==99 and upgraded['Economy']['Cash']==400_000
    opened=cmd(proc,dict(op='open'));confirm,_=choose(proc,opened['dialogue'],'遗忘桑耕技能');done,old=choose(proc,confirm['dialogue'],'是，我心意已决。');assert done['ok']
    state=cmd(proc,dict(op='snapshot'))['state'];actor=state['Actors']['901'];assert actor['Skills']=={} and actor['Economy']==dict(Cash=0,ForgetTask1941=1,Skill3Recipes=[])
    assert [e['Kind'] for e in state['Events']]==['Say','Say','cash','skill-maximum','Msg2Player','sound','actor-sfx','Say','Say','cash','skill-forgotten','task1941','Msg2Player']
    assert not cmd(proc,old)['ok'];cmd(proc,dict(op='quit'));assert proc.wait(timeout=10)==0
finally:
    if proc.poll() is None:proc.kill();proc.wait()
assert once('npc-inspect',data,save)['state']==state
proc=start()
try:
    assert not cmd(proc,old)['ok'];opened=cmd(proc,dict(op='open'));confirm,_=choose(proc,opened['dialogue'],'学习桑耕技能');done,_=choose(proc,confirm['dialogue'],'是的，我要学');assert done['ok']
    actor=cmd(proc,dict(op='snapshot'))['state']['Actors']['901'];assert actor['Skills']['3']['Level']==1 and actor['Skills']['3']['Maximum']==79 and actor['Economy']['Cash']==0 and actor['Economy']['ForgetTask1941']==1
    cmd(proc,dict(op='quit'));assert proc.wait(timeout=10)==0
finally:
    if proc.poll() is None:proc.kill();proc.wait()
result=dict(processes=4,passed=True,explicitSeedIsNewFixture=True,upgradeThenForgetExactDebit=10_400_000,forgottenRecipes=[10001,10002],reopenedExactly=True,oldChoiceRejected=True,relearnDoesNotResetForgetCounter=True,transcript=transcript)
(out/'report.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');print(json.dumps({k:v for k,v in result.items() if k!='transcript'},ensure_ascii=False))
