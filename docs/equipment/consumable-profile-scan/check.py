#!/usr/bin/env python3
import importlib.util,json,pathlib,sys,tempfile
sys.dont_write_bytecode=True
here=pathlib.Path(__file__).resolve().parent
s=importlib.util.spec_from_file_location('scan',here/'scan.py');scan=importlib.util.module_from_spec(s);s.loader.exec_module(scan)
if len(sys.argv)!=5:raise SystemExit('check.py GS_ROOT SOURCE_MANIFEST LEGACY_JSON ACTIVE_SELECTION_JSON')
args=sys.argv[1:];result=scan.build(*args);expected=(here/'candidates.json').read_bytes()
assert (json.dumps(result,ensure_ascii=False,indent=2)+'\n').encode()==expected
assert result['sourceRowCount']==480 and result['strictShapePassingCount']==5 and result['newCandidateCount']==1 and result['excludedCount']==475
assert len(result['alreadyCovered'])==4 and not result['candidatesTruncated'] and not result['exceedsDeploymentLimit']
assert not result['canGrant'] and not result['canBuy'] and not result['productionParserExecuted']
assert {tuple(x['tuple']) for x in result['alreadyCovered']}=={(1,0,32),(1,0,42),(1,0,45),(1,0,48)}
entry=result['candidates'][0];assert (entry['genre'],entry['detail'],entry['particular'])==(1,0,422)
assert entry['sourceCells'][0]=='观音莲' and entry['physicalLine']==474 and entry['staticMechanics']['hpPercent']==66
assert entry['staticMechanics']['sourceEffectId']==199 # shared source effect with existing 续命丹, not per-item cooldown
assert len({x['physicalLine'] for x in result['excluded']}|{x['physicalLine'] for x in result['alreadyCovered']}|{x['physicalLine'] for x in result['candidates']})==480
for column,value,reason in [(23,'\\script\\anything.lua','script_not_empty'),(15,'1','duration_not_empty'),(7,'state_life_per_per8f','effect_unsupported'),(8,'101','percent_domain'),(6,'10001','numeric_domain')]:
 cells=entry['sourceCells'][:];cells[column]=value;reasons,_=scan.analyze(cells);assert reason in reasons
with tempfile.TemporaryDirectory(prefix='consumable-static-check-') as tmp:
 target=pathlib.Path(tmp)/'result.json';scan.publish(target,b'original')
 try:scan.publish(target,b'replacement')
 except FileExistsError:pass
 else:raise AssertionError('overwrite not refused')
 assert target.read_bytes()==b'original'
 changed=pathlib.Path(tmp)/'selection.json';changed.write_bytes(pathlib.Path(args[3]).read_bytes()+b' ')
 try:scan.build(*args[:3],changed)
 except ValueError as e:assert str(e)=='input pin mismatch'
 else:raise AssertionError('modified selection accepted')
print('PASS static full480 coverage, 5 shape matches, 1 new candidate, negative conditions/pins and atomic no-overwrite; no production C# execution')
