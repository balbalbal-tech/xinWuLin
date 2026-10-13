#!/usr/bin/env python3
"""Run the original frozen source-only reviewers after strict lossless materialization.
No SDK, C# execution, GS execution/emulation, or expected-fixture regeneration.
"""
from pathlib import Path
import argparse,hashlib,json,os,subprocess,sys
from fixture_transport import materialize_tree
P=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--out',type=Path,required=True);a=ap.parse_args();O=a.out.resolve();O.mkdir(parents=True,exist_ok=True)
D=materialize_tree(P,O/'transport-docs');F=D/'oracle-root/gs-checker-composition-oracle-20261013'
for row in json.loads((D/'SOURCE_ARCHIVE.json').read_text())['files']:
 p=D/'oracle-root'/row['path'];assert p.stat().st_size==row['bytes'] and hashlib.sha256(p.read_bytes()).hexdigest()==row['sha256'],('original source archive identity',p)
results=[];env=dict(os.environ,PYTHONDONTWRITEBYTECODE='1')
for script in ['verify_oracle.py','verify_components.py','verify_relation_projection.py']:
 cp=subprocess.run([sys.executable,str(F/script)],env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT);(O/(script+'.log')).write_text(cp.stdout);assert cp.returncode==0,(script,cp.stdout);results.append({'script':script,'sha256':hashlib.sha256((F/script).read_bytes()).hexdigest(),'exitCode':cp.returncode,'output':cp.stdout});print(script,'PASS',flush=True)
(O/'RESULT.json').write_text(json.dumps({'result':'PASS','entrySha256':hashlib.sha256(Path(__file__).read_bytes()).hexdigest(),'sourceArchiveSha256':hashlib.sha256((D/'SOURCE_ARCHIVE.json').read_bytes()).hexdigest(),'sdkUsed':False,'originalGsExecutedOrEmulated':False,'verifiers':results},indent=2)+'\n')
