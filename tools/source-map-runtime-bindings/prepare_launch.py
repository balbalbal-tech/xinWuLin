"""Create a NEW schema-2 launch reference; never replace the original configuration."""
from pathlib import Path
import argparse,hashlib,json

def unique(pairs):
 result={};seen=set()
 for key,value in pairs:
  if key.casefold() in seen:raise ValueError('duplicate JSON property: '+key)
  seen.add(key.casefold());result[key]=value
 return result

parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('--original',required=True,type=Path)
parser.add_argument('--binding',required=True,type=Path)
parser.add_argument('--definition-inputs',required=True,type=Path)
parser.add_argument('--output',required=True,type=Path)
args=parser.parse_args();package=Path(__file__).resolve().parent
original=json.loads(args.original.read_text(),object_pairs_hook=unique)
if original.get('version')!=1 or original.get('profile')!='NEW-GS105-source-display-v1':raise ValueError('expected original source launch v1')
if 'launchSchemaVersion' in original or 'runtimeMapBinding' in original:raise ValueError('expected unmigrated original configuration')
requirements=json.loads((package/'INPUT-REQUIREMENTS.json').read_text())
for row in requirements['definitionWitnesses']:
 data=(args.definition_inputs/row['path']).read_bytes()
 if len(data)!=row['bytes'] or hashlib.sha256(data).hexdigest()!=row['sha256']:raise ValueError('definition witness mismatch: '+row['path'])
config=args.binding.resolve();digest=hashlib.sha256(config.read_bytes()).hexdigest()
expected=next(row['afterSha256'] for row in json.loads((package/'REPOSITORY-REQUIREMENTS.json').read_text())['productionChanges'] if row['path']=='config/new-source-runtime-map-bindings-v1.json')
if digest!=expected:raise ValueError('binding bytes differ from reviewed configuration')
result={**original,'launchSchemaVersion':2,'runtimeMapBinding':{'configurationPath':str(config),'configurationSha256':digest,'definitionInputsRoot':str(args.definition_inputs.resolve())}}
with args.output.open('x',encoding='utf-8') as output:json.dump(result,output,ensure_ascii=False,indent=2);output.write('\n')
print('Created schema 2; all original source launch fields preserved. Actual startup validation is still required.')
