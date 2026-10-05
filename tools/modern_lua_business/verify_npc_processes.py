#!/usr/bin/env python3
"""Real CLI session, issued choices and fresh-process persistence verification."""
import argparse, json, os, pathlib, subprocess

p=argparse.ArgumentParser();p.add_argument('--dotnet',required=True);p.add_argument('--library',type=pathlib.Path,required=True);p.add_argument('--output',type=pathlib.Path,required=True);a=p.parse_args()
root=pathlib.Path(__file__).resolve().parents[2];out=a.output.resolve()
if out.exists():raise SystemExit('fresh NPC process output required')
out.mkdir(parents=True);env={**os.environ,'LD_LIBRARY_PATH':str(a.library.resolve())};cli=root/'tools/modern_lua_business/bin/Release/net8.0/Jianxia2.BusinessScripts.Cli.dll'
data=root/'server-business/ModernLua/data/npc-learning';save=out/'save';transcript=[]
def once(*args):
    r=subprocess.run([a.dotnet,str(cli),*[str(x) for x in args]],env=env,capture_output=True,text=True,check=True)
    value=json.loads(r.stdout);transcript.append(value);return value
def start():return subprocess.Popen([a.dotnet,str(cli),'npc-session',str(data),str(save),'701','8'],env=env,text=True,stdin=subprocess.PIPE,stdout=subprocess.PIPE,stderr=subprocess.PIPE)
def command(proc,body):
    proc.stdin.write(json.dumps(body,ensure_ascii=False)+'\n');proc.stdin.flush();line=proc.stdout.readline()
    if not line:raise RuntimeError('NPC session ended: '+proc.stderr.read())
    value=json.loads(line);transcript.append(dict(request=body,response=value));return value
def choose(proc,view,label):
    option=next(x for x in view['options'] if x['label']==label)
    body=dict(op='choose',session=view['Session'],revision=view['Revision'],option=option['Token'])
    return command(proc,body),body
once('npc-init',data,save,701,8,20)
process=start()
try:
    opened=command(process,{'op':'open'});assert opened['ok'];confirm,_=choose(process,opened['dialogue'],'学习桑耕技能');assert confirm['ok']
    done,old_choice=choose(process,confirm['dialogue'],'是的，我要学');assert done['ok'] and done['dialogue'] is None
    snapshot=command(process,{'op':'snapshot'})['state'];assert snapshot['Actors']['701']['Skills']['3']==dict(Id=3,Level=1,Maximum=79,LearningFlag=0)
    assert [e['Kind'] for e in snapshot['Events']]==['Say','Say','skill-learned','Talk','Msg2Player']
    command(process,{'op':'quit'});assert process.wait(timeout=10)==0
finally:
    if process.poll() is None:process.kill();process.wait()
reloaded=once('npc-inspect',data,save)['state'];assert reloaded==snapshot
process=start()
try:
    rejected=command(process,old_choice);assert not rejected['ok'] and 'invalid_dialogue' in rejected['error']
    opened=command(process,{'op':'open'});assert opened['ok'] and len(opened['dialogue']['options'])==6
    assert sum(not x['Available'] for x in opened['dialogue']['options'])==3
    exited,_=choose(process,opened['dialogue'],'离开');assert exited['ok']
    command(process,{'op':'quit'});assert process.wait(timeout=10)==0
finally:
    if process.poll() is None:process.kill();process.wait()
report=dict(processes=4,passed=True,sourceBoundNpc='100:1607:2970:李丰收',stateReopenedExactly=True,oldCapabilityRejectedAfterRestart=True,transcript=transcript)
(out/'report.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
print(json.dumps({k:v for k,v in report.items() if k!='transcript'},ensure_ascii=False))
