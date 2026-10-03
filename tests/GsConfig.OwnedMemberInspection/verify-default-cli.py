#!/usr/bin/env python3
"""Execute both current and copied baseline CLI for default/old modes, compare exact output."""
import json,os,pathlib,subprocess,sys
current,baseline,out=map(pathlib.Path,sys.argv[1:]);base=['--package-config',os.environ['GS_PACKAGE_INI']]
for name,env in [('settings_s.pak','GS_SETTINGS_PAK'),('maps_s.pak','GS_MAPS_PAK')]:base+=['--pak',('\\data\\'+name).encode().hex(),os.environ[env]]
root=out/'baseline-NEW-root.bin';root.write_bytes(b'root\0');prefix=out/'baseline-NEW-prefix.bin';prefix.write_bytes(bytes(256))
layout=['--region-layout','--layout-root-observation',str(root),'--layout-prefix-observation',str(prefix)]
selection=['--map-id','100','--server-count','1','--effective-server-indices','1'];cases=[]
for name,args in [('missing-input',[]),('configuration',base),('all-old-options',[*base,*selection,'--gs-point','46320','88048','--npc-definitions','--script-startup']),('all-old-including-layout',[*base,*selection,*layout,'--gs-point','46320','88048','--npc-definitions','--script-startup'])]:
 results=[subprocess.run([os.environ['DOTNET'],str(p),*args],capture_output=True,text=True,timeout=90) for p in [current,baseline]]
 assert results[0].returncode==results[1].returncode,(name,'returncode')
 assert results[0].stdout==results[1].stdout,(name,'stdout')
 assert results[0].stderr==results[1].stderr,(name,'stderr')
 cases.append({'case':name,'exit':results[0].returncode,'exactStdoutEqual':True,'exactStderrEqual':True})
(out/'default-cli-compatibility.json').write_text(json.dumps({'passed':True,'checks':len(cases),'cases':cases},indent=2)+'\n')
print('GS_OWNED_MEMBER_DEFAULT_COMPATIBILITY PASS checks='+str(len(cases)))
