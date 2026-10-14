#!/usr/bin/env python3
"""Extract verbatim production reconciliation methods for engine-boundary tests.
Does not execute Godot or replace whole-client compile validation.
"""
import argparse,hashlib,json
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('source',type=Path);p.add_argument('output',type=Path);a=p.parse_args();s=a.source.read_text()
parts=[]
for name,next_name in [('ReconcileMobileActors','EnsureMobileActor'),('EnsureMobileActor','MobileActorCurrent'),('MobileActorCurrent','LoadMobileActor')]:
 start=s.index('    private ',s.index('    private void '+name) if name!='MobileActorCurrent' else s.index('    private bool '+name))
 end=s.index('    private ',start+12)
 parts.append(s[start:end])
# The failure body is copied verbatim; only a method wrapper replaces the
# unavailable engine asset loader. This covers its actual exception decision.
load=s.index('    private async Task LoadMobileActor')
catch=s.index('catch (Exception error)',load)
brace=s.index('{',catch);depth=1;end=brace+1
while depth:
 if s[end]=='{':depth+=1
 elif s[end]=='}':depth-=1
 end+=1
parts.append('    private void HandleActorFailureForTest(MobileBootstrapViewBinding binding, ObjGuid guid, MobileActorLoad pending, Exception error) {\n'+s[brace+1:end-1]+'\n}\n')
a.output.write_text('using Jianxia2.MobileWorldProtocol;\nusing Jianxia2.Client.Networking.MobileBootstrap;\nnamespace Jianxia2.Client.Business;\ninternal partial class AdventureView\n{\n'+''.join(parts)+'}\n')
print(json.dumps({'source':str(a.source),'source_sha256':hashlib.sha256(a.source.read_bytes()).hexdigest(),'generated':str(a.output),'generated_sha256':hashlib.sha256(a.output.read_bytes()).hexdigest(),'methods':['ReconcileMobileActors','EnsureMobileActor','MobileActorCurrent','LoadMobileActor.catch(Exception)'],'scope':'verbatim source-slice with engine boundary doubles, not renderer execution'}))
